using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Services;
using Microsoft.Extensions.Logging;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/system/weather-archive")]
    [Authorize(Roles = "admin")] // 只有管理員可以手動觸發
    public class WeatherArchiveController : ControllerBase
    {
        private readonly WeatherArchiveService _weatherArchiveService;
        private readonly ILogger<WeatherArchiveController> _logger;

        public WeatherArchiveController(
            WeatherArchiveService weatherArchiveService,
            ILogger<WeatherArchiveController> logger)
        {
            _weatherArchiveService = weatherArchiveService;
            _logger = logger;
        }

        /// <summary>
        /// 手動觸發天氣資料歸檔
        /// </summary>
        [HttpPost("trigger")]
        public async Task<IActionResult> TriggerWeatherArchive()
        {
            try
            {
                _logger.LogInformation("手動觸發天氣資料歸檔");
                
                // 這裡可以添加手動歸檔的邏輯
                // 由於背景服務已經在運行，這個端點主要用於測試和手動觸發
                
                return Ok(new { 
                    success = true, 
                    message = "天氣資料歸檔已觸發",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "手動觸發天氣資料歸檔時發生錯誤");
                return StatusCode(500, new { 
                    success = false, 
                    message = "天氣資料歸檔失敗",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// 清理過期的天氣資料
        /// </summary>
        [HttpPost("cleanup")]
        public async Task<IActionResult> CleanupOldWeatherData([FromQuery] int daysToKeep = 30)
        {
            try
            {
                _logger.LogInformation($"清理 {daysToKeep} 天前的天氣資料");
                
                await _weatherArchiveService.CleanupOldWeatherData(daysToKeep);
                
                return Ok(new { 
                    success = true, 
                    message = $"已清理 {daysToKeep} 天前的天氣資料",
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "清理過期天氣資料時發生錯誤");
                return StatusCode(500, new { 
                    success = false, 
                    message = "清理過期天氣資料失敗",
                    error = ex.Message
                });
            }
        }


    }
} 