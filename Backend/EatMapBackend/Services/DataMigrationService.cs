using EatMapBackend.Models;
using EatMapBackend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Services
{
    public class DataMigrationService : IDataMigrationService
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<DataMigrationService> _logger;

        public DataMigrationService(EatMapV2Context context, ILogger<DataMigrationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<DataMigrationResult> MigrateReservationDateTimeFields()
        {
            var result = new DataMigrationResult
            {
                CompletedAt = DateTime.UtcNow
            };

            try
            {
                _logger.LogInformation("開始執行預約日期時間欄位資料遷移");

                // 查詢需要遷移的預約記錄（新欄位為空的記錄）
                var reservationsToMigrate = await _context.Reservations
                    .Where(r => r.ReservationDate == null || r.ReservationTime == null)
                    .ToListAsync();

                result.ProcessedCount = reservationsToMigrate.Count;
                _logger.LogInformation($"找到 {result.ProcessedCount} 筆需要遷移的預約記錄");

                if (result.ProcessedCount == 0)
                {
                    result.Success = true;
                    result.Message = "沒有需要遷移的資料";
                    _logger.LogInformation("資料遷移完成：沒有需要遷移的資料");
                    return result;
                }

                // 批次處理遷移
                const int batchSize = 100;
                var batches = reservationsToMigrate
                    .Select((reservation, index) => new { reservation, index })
                    .GroupBy(x => x.index / batchSize)
                    .Select(g => g.Select(x => x.reservation).ToList())
                    .ToList();

                foreach (var batch in batches)
                {
                    await ProcessBatch(batch, result);
                }

                // 儲存變更
                var savedChanges = await _context.SaveChangesAsync();
                _logger.LogInformation($"成功儲存 {savedChanges} 筆變更");

                result.Success = result.ErrorCount == 0;
                result.Message = result.Success 
                    ? $"成功遷移 {result.SuccessCount} 筆資料" 
                    : $"遷移完成，成功 {result.SuccessCount} 筆，失敗 {result.ErrorCount} 筆";

                _logger.LogInformation($"資料遷移完成：{result.Message}");
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"資料遷移過程中發生錯誤：{ex.Message}";
                result.Errors.Add(ex.Message);
                _logger.LogError(ex, "資料遷移過程中發生錯誤");
            }

            return result;
        }

        private async Task ProcessBatch(List<Reservation> batch, DataMigrationResult result)
        {
            foreach (var reservation in batch)
            {
                try
                {
                    // 驗證原始資料的有效性
                    if (!ValidateOriginalData(reservation))
                    {
                        var error = $"預約 ID {reservation.ReservationId} 的原始日期時間資料無效";
                        result.Errors.Add(error);
                        result.ErrorCount++;
                        _logger.LogWarning(error);
                        continue;
                    }

                    // 複製資料到新欄位
                    reservation.ReservationDate = reservation.ReserveDate;
                    reservation.ReservationTime = reservation.ReserveTime;

                    // 更新修改時間和修改者
                    reservation.UpdatedDate = DateTime.UtcNow;
                    reservation.LastModifiedBy = "DataMigrationService";

                    result.SuccessCount++;
                    _logger.LogDebug($"成功遷移預約 ID {reservation.ReservationId}");
                }
                catch (Exception ex)
                {
                    var error = $"遷移預約 ID {reservation.ReservationId} 時發生錯誤：{ex.Message}";
                    result.Errors.Add(error);
                    result.ErrorCount++;
                    _logger.LogError(ex, error);
                }
            }
        }

        private bool ValidateOriginalData(Reservation reservation)
        {
            try
            {
                // 檢查 ReserveDate 是否有效
                if (reservation.ReserveDate == default(DateOnly))
                {
                    return false;
                }

                // 檢查 ReserveTime 是否有效
                if (reservation.ReserveTime == default(TimeOnly))
                {
                    return false;
                }

                // 檢查日期是否合理（不能太早或太晚）
                var minDate = new DateOnly(2020, 1, 1);
                var maxDate = new DateOnly(2030, 12, 31);
                if (reservation.ReserveDate < minDate || reservation.ReserveDate > maxDate)
                {
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<DataMigrationValidationResult> ValidateMigration()
        {
            var result = new DataMigrationValidationResult();

            try
            {
                _logger.LogInformation("開始驗證資料遷移結果");

                // 統計總記錄數
                result.TotalRecords = await _context.Reservations.CountAsync();

                // 統計已遷移記錄數（新欄位不為空）
                result.MigratedRecords = await _context.Reservations
                    .CountAsync(r => r.ReservationDate != null && r.ReservationTime != null);

                // 統計未遷移記錄數
                result.UnmigratedRecords = await _context.Reservations
                    .CountAsync(r => r.ReservationDate == null || r.ReservationTime == null);

                // 檢查資料一致性
                var inconsistentRecords = await _context.Reservations
                    .Where(r => r.ReservationDate != null && r.ReservationTime != null)
                    .Where(r => r.ReservationDate != r.ReserveDate || r.ReservationTime != r.ReserveTime)
                    .ToListAsync();

                result.InconsistentRecords = inconsistentRecords.Count;

                // 記錄不一致的資料
                foreach (var record in inconsistentRecords)
                {
                    var error = $"預約 ID {record.ReservationId} 資料不一致：" +
                               $"原始日期 {record.ReserveDate} vs 新日期 {record.ReservationDate}，" +
                               $"原始時間 {record.ReserveTime} vs 新時間 {record.ReservationTime}";
                    result.ValidationErrors.Add(error);
                }

                // 檢查是否有無效的新欄位資料
                var invalidNewData = await _context.Reservations
                    .Where(r => r.ReservationDate != null && r.ReservationTime != null)
                    .Where(r => r.ReservationDate == default(DateOnly) || r.ReservationTime == default(TimeOnly))
                    .CountAsync();

                if (invalidNewData > 0)
                {
                    result.ValidationErrors.Add($"發現 {invalidNewData} 筆無效的新欄位資料");
                }

                // 判斷驗證結果
                result.IsValid = result.UnmigratedRecords == 0 && 
                                result.InconsistentRecords == 0 && 
                                invalidNewData == 0;

                // 生成摘要
                result.Summary = $"總記錄數：{result.TotalRecords}，" +
                               $"已遷移：{result.MigratedRecords}，" +
                               $"未遷移：{result.UnmigratedRecords}，" +
                               $"不一致：{result.InconsistentRecords}";

                _logger.LogInformation($"資料遷移驗證完成：{result.Summary}");
            }
            catch (Exception ex)
            {
                result.IsValid = false;
                result.ValidationErrors.Add($"驗證過程中發生錯誤：{ex.Message}");
                _logger.LogError(ex, "資料遷移驗證過程中發生錯誤");
            }

            return result;
        }

        public async Task<int> GetPendingMigrationCount()
        {
            try
            {
                var count = await _context.Reservations
                    .CountAsync(r => r.ReservationDate == null || r.ReservationTime == null);
                
                _logger.LogInformation($"待遷移的預約記錄數量：{count}");
                return count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得待遷移記錄數量時發生錯誤");
                return -1;
            }
        }
    }
}