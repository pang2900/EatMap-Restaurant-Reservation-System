using Microsoft.AspNetCore.Http;

namespace EatMapBackend.Services
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileUploadService> _logger;
        private readonly string _avatarPath;
        private readonly long _maxFileSize = 2 * 1024 * 1024; // 2MB
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly string[] _allowedMimeTypes = { "image/jpeg", "image/png" };

        public FileUploadService(IWebHostEnvironment environment, ILogger<FileUploadService> logger)
        {
            _environment = environment;
            _logger = logger;
            _avatarPath = Path.Combine(_environment.WebRootPath, "images", "avatars");
            
            // 確保目錄存在
            if (!Directory.Exists(_avatarPath))
            {
                Directory.CreateDirectory(_avatarPath);
            }
        }

        public async Task<string> UploadAvatarAsync(IFormFile file, int memberId)
        {
            try
            {
                if (!ValidateImageFile(file))
                {
                    throw new ArgumentException("檔案驗證失敗");
                }

                // 刪除舊的頭像檔案
                await DeleteOldAvatarAsync(memberId);

                // 生成新檔名 - 使用 GUID 確保唯一性
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueId = Guid.NewGuid().ToString("N")[..8]; // 取前8位作為短ID
                var timestamp = DateTime.Now.ToString("yyyyMMdd");
                var fileName = $"avatar_{memberId}_{timestamp}_{uniqueId}{extension}";
                var filePath = Path.Combine(_avatarPath, fileName);

                // 儲存檔案
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation($"頭像上傳成功: {fileName} for member {memberId}");
                return fileName;
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, $"頭像上傳失敗 for member {memberId}");
                throw;
            }
        }

        public async Task<bool> DeleteAvatarAsync(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                    return true;

                var filePath = Path.Combine(_avatarPath, fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation($"頭像檔案已刪除: {fileName}");
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"刪除頭像檔案失敗: {fileName}");
                return false;
            }
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folder)
        {
            try
            {
                if (!ValidateImageFile(file))
                {
                    throw new ArgumentException("檔案驗證失敗");
                }

                // 創建目標資料夾
                var targetPath = Path.Combine(_environment.WebRootPath, "images", folder);
                if (!Directory.Exists(targetPath))
                {
                    Directory.CreateDirectory(targetPath);
                }

                // 生成新檔名 - 使用 GUID 確保唯一性
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var uniqueId = Guid.NewGuid().ToString("N")[..8]; // 取前8位作為短ID
                var timestamp = DateTime.Now.ToString("yyyyMMdd");
                var fileName = $"{folder}_{timestamp}_{uniqueId}{extension}";
                var filePath = Path.Combine(targetPath, fileName);

                // 儲存檔案
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation($"圖片上傳成功: {fileName} to folder {folder}");
                return fileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"圖片上傳失敗 to folder {folder}");
                throw;
            }
        }

        public bool ValidateImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("檔案為空或不存在");
                return false;
            }

            // 檢查檔案大小
            if (file.Length > _maxFileSize)
            {
                _logger.LogWarning($"檔案大小超過限制: {file.Length} bytes");
                return false;
            }

            // 檢查副檔名
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"不支援的檔案格式: {extension}");
                return false;
            }

            // 檢查 MIME 類型
            if (!_allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                _logger.LogWarning($"不支援的 MIME 類型: {file.ContentType}");
                return false;
            }

            // 檢查檔案內容是否為有效圖片（簡化版本，主要依賴 MIME 類型）
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    // 檢查檔案頭部是否符合圖片格式
                    var buffer = new byte[8];
                    stream.Read(buffer, 0, 8);
                    
                    // JPEG 檔案頭: FF D8 FF
                    if (buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF)
                        return true;
                    
                    // PNG 檔案頭: 89 50 4E 47 0D 0A 1A 0A
                    if (buffer[0] == 0x89 && buffer[1] == 0x50 && buffer[2] == 0x4E && buffer[3] == 0x47)
                        return true;
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "檔案內容驗證失敗，不是有效的圖片檔案");
                return false;
            }
        }

        public string GetAvatarUrl(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return string.Empty;

            return $"/images/avatars/{fileName}";
        }

        private async Task DeleteOldAvatarAsync(int memberId)
        {
            try
            {
                var pattern = $"avatar_{memberId}_*";
                var directory = new DirectoryInfo(_avatarPath);
                var oldFiles = directory.GetFiles(pattern);

                foreach (var file in oldFiles)
                {
                    try
                    {
                        // 嘗試多次刪除檔案，處理檔案被佔用的情況
                        int retryCount = 0;
                        const int maxRetries = 3;
                        
                        while (retryCount < maxRetries)
                        {
                            try
                            {
                                file.Delete();
                                _logger.LogInformation($"已刪除舊頭像檔案: {file.Name}");
                                break;
                            }
                            catch (IOException) when (retryCount < maxRetries - 1)
                            {
                                retryCount++;
                                _logger.LogWarning($"檔案被佔用，等待後重試 ({retryCount}/{maxRetries}): {file.Name}");
                                await Task.Delay(100); // 等待 100ms
                            }
                        }
                    }
                    catch (Exception fileEx)
                    {
                        _logger.LogWarning(fileEx, $"無法刪除檔案 {file.Name}，將繼續處理其他檔案");
                        // 不要因為單個檔案刪除失敗而中斷整個流程
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"刪除舊頭像檔案失敗 for member {memberId}");
                // 不要拋出異常，讓上傳流程繼續
            }
        }
    }
}