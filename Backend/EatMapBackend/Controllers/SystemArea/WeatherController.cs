using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using EatMapBackend.Services;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherController> _logger;
        private readonly WeatherArchiveService _weatherArchiveService;
        private static bool _isArchivingInProgress = false; // 防重複執行標記
        private static readonly object _archiveLock = new object(); // 同步鎖
        private static Task _currentArchiveTask = Task.CompletedTask; // 當前執行中的任務

        public WeatherController(IConfiguration configuration, ILogger<WeatherController> logger, WeatherArchiveService weatherArchiveService)
        {
            _configuration = configuration;
            _logger = logger;
            _weatherArchiveService = weatherArchiveService;
            _httpClient = new HttpClient();
        }

        /// <summary>
        /// 取得高雄市天氣預報（智能觸發寫入）
        /// </summary>
        /// <returns>高雄市天氣預報資料</returns>
        [HttpGet("kaohsiung")]
        public async Task<IActionResult> GetKaohsiungWeather()
        {
            try
            {
                _logger.LogInformation("開始處理天氣預報請求");
                
                var apiKey = _configuration["CWA_API_KEY"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    return BadRequest(new { success = false, message = "未設定中央氣象局 API 金鑰" });
                }

                // 檢查是否正在執行歸檔，並等待當前任務完成
                lock (_archiveLock)
                {
                    if (_isArchivingInProgress)
                    {
                        _logger.LogInformation("天氣資料歸檔正在進行中，跳過重複觸發");
                    }
                    else
                    {
                        _isArchivingInProgress = true;
                        _logger.LogInformation("開始智能觸發天氣資料歸檔");
                        
                        // 智能觸發：延遲寫入資料庫，避免影響前端回應速度
                        _currentArchiveTask = Task.Run(async () => {
                            try
                            {
                                await Task.Delay(5000); // 延遲5秒，確保主請求完全完成
                                _logger.LogInformation("開始延遲執行天氣資料歸檔");
                                await TriggerWeatherDataArchive();
                                _logger.LogInformation("延遲天氣資料歸檔完成");
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, "延遲天氣資料歸檔時發生錯誤");
                            }
                            finally
                            {
                                // 重置執行標記
                                lock (_archiveLock)
                                {
                                    _isArchivingInProgress = false;
                                    _currentArchiveTask = Task.CompletedTask;
                                }
                            }
                        });
                        _logger.LogInformation("智能觸發天氣資料歸檔已啟動（延遲5秒執行）");
                    }
                }

                var url = $"https://opendata.cwa.gov.tw/api/v1/rest/datastore/F-D0047-065?Authorization={apiKey}&LocationName=三民區,鼓山區,左營區,鳳山區,新興區,苓雅區,鹽埕區,前金區,前鎮區&ElementName=天氣預報綜合描述";
                
                var response = await _httpClient.GetAsync(url);
                
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var weatherData = JsonSerializer.Deserialize<object>(content);
                    
                    return Ok(new { 
                        success = true, 
                        data = weatherData,
                        location = "高雄市"
                    });
                }
                
                _logger.LogError($"中央氣象局 API 呼叫失敗: {response.StatusCode}");
                return BadRequest(new { 
                    success = false, 
                    message = "無法取得天氣資料",
                    statusCode = response.StatusCode
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得高雄市天氣預報時發生錯誤");
                return StatusCode(500, new { 
                    success = false, 
                    message = "伺服器內部錯誤",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// 智能觸發天氣資料歸檔
        /// </summary>
        private async Task TriggerWeatherDataArchive()
        {
            try
            {
                var districts = new[] { "三民區", "鼓山區", "左營區", "鳳山區", "新興區", "苓雅區", "鹽埕區", "前金區", "前鎮區" };

                foreach (var district in districts)
                {
                    // 每次呼叫都儲存未來3天的天氣資料
                    _logger.LogInformation($"儲存 {district} 未來3天的天氣資料");
                    await _weatherArchiveService.SaveFutureWeatherData(district);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "智能觸發天氣資料歸檔時發生錯誤");
                // 不拋出異常，避免影響主要功能
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _httpClient?.Dispose();
            }
        }
    }
} 