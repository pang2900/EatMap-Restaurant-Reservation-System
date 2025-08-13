using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EatMapBackend.Models;
using System.Net.Http;
using System.Text.Json;

namespace EatMapBackend.Services
{
    public class WeatherArchiveService
    {
        private readonly IDbContextFactory<EatMapV2Context> _contextFactory;
        private readonly ILogger<WeatherArchiveService> _logger;
        private readonly IConfiguration _configuration;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1); // 防重複執行
        private readonly HashSet<string> _processingDistricts = new HashSet<string>(); // 追蹤正在處理的地區

        public WeatherArchiveService(IDbContextFactory<EatMapV2Context> contextFactory, ILogger<WeatherArchiveService> logger, IConfiguration configuration)
        {
            _contextFactory = contextFactory;
            _logger = logger;
            _configuration = configuration;
        }

        /// <summary>
        /// 儲存或更新天氣資料嗎
        /// </summary>
        public async Task SaveOrUpdateWeatherHistory(WeatherHistory weather)
        {
            await _semaphore.WaitAsync();
            try
            {
                using var context = _contextFactory.CreateDbContext();
                
                // 確保只比較日期部分，忽略時間
                var weatherDate = weather.Date.Date;
                
                _logger.LogInformation($"檢查重複資料: 地區={weather.District}, 日期={weatherDate:yyyy/MM/dd}");
                
                var existing = await context.WeatherHistory
                    .Where(w => w.Date.Date == weatherDate && w.District == weather.District)
                    .FirstOrDefaultAsync();

                if (existing != null)
                {
                    _logger.LogInformation($"找到現有資料: WeatherId={existing.WeatherId}, 更新 {weather.District} {weatherDate:yyyy/MM/dd} 的天氣資料");
                    // 更新現有資料
                    existing.WeatherDescription = weather.WeatherDescription;
                    existing.WeatherTemperature = weather.WeatherTemperature;
                    //existing.UpdatedAt = DateTime.UtcNow; // 更新時間戳記
                }
                else
                {
                    _logger.LogInformation($"未找到現有資料，新增 {weather.District} {weatherDate:yyyy/MM/dd} 的天氣資料");
                    // 新增資料時，確保 Date 欄位只包含日期部分
                    weather.Date = weatherDate;
                    //weather.CreatedAt = DateTime.UtcNow;
                    //weather.UpdatedAt = DateTime.UtcNow;
                    context.WeatherHistory.Add(weather);
                }

                await context.SaveChangesAsync();
                _logger.LogInformation($"成功儲存 {weather.District} {weatherDate:yyyy/MM/dd} 的天氣資料");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"儲存天氣資料失敗: {weather.District} {weather.Date:yyyy/MM/dd}");
                throw;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <summary>
        /// 根據地區和日期查詢天氣資料
        /// </summary>
        public async Task<WeatherHistory> GetWeatherForDate(string district, DateTime date)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.WeatherHistory
                .Where(w => w.Date.Date == date.Date && w.District == district)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// 按需取得並儲存天氣資料
        /// </summary>
        public async Task<WeatherHistory> FetchAndSaveWeatherData(string district, DateTime date)
        {
            try
            {
                var apiKey = _configuration["CWA_API_KEY"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogError("CWA_API_KEY 未設定");
                    return null;
                }

                var weatherData = await FetchWeatherDataFromAPI(apiKey, district, date);
                if (weatherData != null)
                {
                    await SaveOrUpdateWeatherHistory(weatherData);
                    return weatherData;
                }
                else
                {
                    _logger.LogWarning($"無法取得 {district} {date:yyyy/MM/dd} 的天氣資料");
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"取得 {district} {date:yyyy/MM/dd} 天氣資料時發生錯誤");
                return null;
            }
        }

        /// <summary>
        /// 儲存未來3天的天氣資料
        /// </summary>
        public async Task SaveFutureWeatherData(string district)
        {
            // 檢查是否正在處理此地區
            lock (_processingDistricts)
            {
                if (_processingDistricts.Contains(district))
                {
                    _logger.LogWarning($"地區 {district} 正在處理中，跳過重複請求");
                    return;
                }
                _processingDistricts.Add(district);
            }

            try
            {
                var apiKey = _configuration["CWA_API_KEY"];
                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogError("CWA_API_KEY 未設定");
                    return;
                }

                _logger.LogInformation($"開始儲存 {district} 未來3天的天氣資料");
                
                // 先清理未來3天的舊資料，避免重複
                await CleanupFutureWeatherData(district);
                
                // 儲存今天和未來2天的資料（總共3天）
                for (int i = 0; i < 3; i++)
                {
                    var targetDate = DateTime.Today.AddDays(i);
                    _logger.LogInformation($"處理 {district} {targetDate:yyyy/MM/dd} 的天氣資料");
                    
                    var weatherData = await FetchWeatherDataFromAPI(apiKey, district, targetDate);
                    if (weatherData != null)
                    {
                        await SaveOrUpdateWeatherHistory(weatherData);
                        _logger.LogInformation($"成功儲存 {district} {targetDate:yyyy/MM/dd} 的天氣資料");
                    }
                    else
                    {
                        _logger.LogWarning($"無法取得 {district} {targetDate:yyyy/MM/dd} 的天氣資料");
                    }
                }
                
                _logger.LogInformation($"完成儲存 {district} 未來3天的天氣資料");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"儲存 {district} 未來天氣資料時發生錯誤");
            }
            finally
            {
                // 移除處理標記
                lock (_processingDistricts)
                {
                    _processingDistricts.Remove(district);
                }
            }
        }

        /// <summary>
        /// 從 CWB API 取得天氣資料
        /// </summary>
        private async Task<WeatherHistory> FetchWeatherDataFromAPI(string apiKey, string district, DateTime date)
        {
            try
            {
                var url = $"https://opendata.cwa.gov.tw/api/v1/rest/datastore/F-D0047-065?Authorization={apiKey}&LocationName={Uri.EscapeDataString(district)}&ElementName=天氣預報綜合描述";
                
                using var httpClient = new HttpClient();
                var response = await httpClient.GetAsync(url);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"CWB API 呼叫失敗: {response.StatusCode}");
                    return null;
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var jsonDoc = JsonDocument.Parse(jsonString);

                // 依照實際 JSON 結構解析
                if (jsonDoc.RootElement.TryGetProperty("records", out var records))
                {
                    if (records.TryGetProperty("Locations", out var locations))
                    {
                        foreach (var location in locations.EnumerateArray())
                        {
                            if (location.TryGetProperty("Location", out var locationArray))
                            {
                                foreach (var loc in locationArray.EnumerateArray())
                                {
                                    if (loc.TryGetProperty("WeatherElement", out var weatherElements))
                                    {
                                        foreach (var element in weatherElements.EnumerateArray())
                                        {
                                            if (element.TryGetProperty("ElementName", out var elementName))
                                            {
                                                var elementNameStr = elementName.GetString();
                                                
                                                if (elementNameStr == "天氣預報綜合描述")
                                                {
                                                    if (element.TryGetProperty("Time", out var timeArray))
                                                    {
                                                        foreach (var time in timeArray.EnumerateArray())
                                                        {
                                                            if (time.TryGetProperty("StartTime", out var startTime) &&
                                                                time.TryGetProperty("EndTime", out var endTime) &&
                                                                time.TryGetProperty("ElementValue", out var elementValues) &&
                                                                elementValues.GetArrayLength() > 0)
                                                            {
                                                                var startDateTime = DateTime.Parse(startTime.GetString());
                                                                var description = elementValues[0].GetProperty("WeatherDescription").GetString();

                                                                // 比對日期
                                                                if (startDateTime.Date == date.Date)
                                                                {
                                                                    var temperature = ExtractTemperature(description);
                                                                    return new WeatherHistory
                                                                    {
                                                                        Date = date.Date, // 使用傳入的 date 參數，確保一致性
                                                                        District = district,
                                                                        WeatherDescription = description,
                                                                        WeatherTemperature = temperature
                                                                    };
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                _logger.LogWarning($"無法取得 {district} {date:yyyy/MM/dd} 的天氣資料，API 回應為空或結構不符");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"取得 {district} {date:yyyy/MM/dd} 天氣資料時發生錯誤");
                return null;
            }
        }

        /// <summary>
        /// 提取溫度資訊
        /// </summary>
        private string ExtractTemperature(string description)
        {
            if (string.IsNullOrEmpty(description))
                return "";

            // 嘗試提取溫度資訊
            if (description.Contains("溫度攝氏"))
            {
                var startIndex = description.IndexOf("溫度攝氏") + 4;
                var endIndex = description.IndexOf("度", startIndex);
                if (endIndex > startIndex)
                {
                    return description.Substring(startIndex, endIndex - startIndex + 1);
                }
            }
            else if (description.Contains("攝氏"))
            {
                var startIndex = description.IndexOf("攝氏") + 2;
                var endIndex = description.IndexOf("度", startIndex);
                if (endIndex > startIndex)
                {
                    return description.Substring(startIndex, endIndex - startIndex + 1);
                }
            }

            return "";
        }

        /// <summary>
        /// 批量儲存天氣資料（用於定期更新）
        /// </summary>
        public async Task ArchiveWeatherData(List<WeatherHistory> weatherDataList)
        {
            foreach (var weather in weatherDataList)
            {
                await SaveOrUpdateWeatherHistory(weather);
            }
        }

        /// <summary>
        /// 清理過期的天氣資料（可選）
        /// </summary>
        public async Task CleanupOldWeatherData(int daysToKeep = 30)
        {
            using var context = _contextFactory.CreateDbContext();
            var cutoffDate = DateTime.Today.AddDays(-daysToKeep);
            var oldData = await context.WeatherHistory
                .Where(w => w.Date < cutoffDate)
                .ToListAsync();

            if (oldData.Any())
            {
                context.WeatherHistory.RemoveRange(oldData);
                await context.SaveChangesAsync();
                _logger.LogInformation($"清理了 {oldData.Count} 筆過期天氣資料");
            }
        }

        /// <summary>
        /// 清理即將寫入的3天日期範圍的舊天氣資料
        /// </summary>
        public async Task CleanupFutureWeatherData(string district)
        {
            try
            {
                using var context = _contextFactory.CreateDbContext();
                
                var startDate = DateTime.Today;
                var endDate = DateTime.Today.AddDays(2); // 只清理未來3天
                
                _logger.LogInformation($"清理 {district} 從 {startDate:yyyy/MM/dd} 到 {endDate:yyyy/MM/dd} 的天氣資料");
                
                var oldRecords = await context.WeatherHistory
                    .Where(w => w.District == district && 
                               w.Date.Date >= startDate &&
                               w.Date.Date <= endDate)
                    .ToListAsync();
                
                if (oldRecords.Any())
                {
                    context.WeatherHistory.RemoveRange(oldRecords);
                    await context.SaveChangesAsync();
                    _logger.LogInformation($"已清理 {oldRecords.Count} 筆 {district} 的天氣資料");
                }
                else
                {
                    _logger.LogInformation($"沒有找到 {district} 需要清理的天氣資料");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"清理 {district} 天氣資料時發生錯誤");
            }
        }
    }
} 