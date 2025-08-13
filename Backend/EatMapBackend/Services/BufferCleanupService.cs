using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace EatMapBackend.Services
{
    public class BufferCleanupService : BackgroundService
    {
        private readonly ILogger<BufferCleanupService> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _bufferDirectory;
        private readonly TimeSpan _cleanupInterval;
        private readonly TimeSpan _fileRetentionPeriod;
        private readonly bool _isEnabled;

        public BufferCleanupService(ILogger<BufferCleanupService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
            
            // 從配置檔案讀取設定
            _isEnabled = _configuration.GetValue<bool>("BufferCleanup:Enabled", true);
            var cleanupIntervalHours = _configuration.GetValue<int>("BufferCleanup:CleanupIntervalHours", 6);
            var fileRetentionDays = _configuration.GetValue<int>("BufferCleanup:FileRetentionDays", 2);
            var bufferDirName = _configuration.GetValue<string>("BufferCleanup:BufferDirectory", "temp_buffers");
            
            _bufferDirectory = Path.Combine(Directory.GetCurrentDirectory(), bufferDirName);
            _cleanupInterval = TimeSpan.FromHours(cleanupIntervalHours);
            _fileRetentionPeriod = TimeSpan.FromDays(fileRetentionDays);
            
            _logger.LogInformation("Buffer cleanup service initialized - Enabled: {Enabled}, Interval: {Interval}h, Retention: {Retention}d", 
                _isEnabled, cleanupIntervalHours, fileRetentionDays);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_isEnabled)
            {
                _logger.LogInformation("Buffer cleanup service is disabled");
                return;
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanupBufferFiles();
                    await Task.Delay(_cleanupInterval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    // 正常關閉，不需要記錄錯誤
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred during buffer cleanup");
                    // 發生錯誤時等待較短時間後重試
                    await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
                }
            }
        }

        private async Task CleanupBufferFiles()
        {
            if (!Directory.Exists(_bufferDirectory))
            {
                return;
            }

            var cutoffTime = DateTime.Now - _fileRetentionPeriod;
            var bufferFiles = Directory.GetFiles(_bufferDirectory, "buffer*.json");
            var deletedCount = 0;

            foreach (var file in bufferFiles)
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.LastWriteTime < cutoffTime)
                    {
                        File.Delete(file);
                        deletedCount++;
                        _logger.LogInformation("Deleted old buffer file: {FileName}", fileInfo.Name);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to delete buffer file: {FileName}", Path.GetFileName(file));
                }
            }

            if (deletedCount > 0)
            {
                _logger.LogInformation("Buffer cleanup completed. Deleted {Count} old files", deletedCount);
            }

            await Task.CompletedTask;
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Buffer cleanup service is stopping");
            await base.StopAsync(stoppingToken);
        }
    }
}