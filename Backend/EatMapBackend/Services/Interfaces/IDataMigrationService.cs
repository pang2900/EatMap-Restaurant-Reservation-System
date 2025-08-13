using EatMapBackend.Models;

namespace EatMapBackend.Services.Interfaces
{
    public interface IDataMigrationService
    {
        /// <summary>
        /// 將現有的 ReserveDate 和 ReserveTime 資料複製到新的 ReservationDate 和 ReservationTime 欄位
        /// </summary>
        /// <returns>遷移結果，包含成功數量和錯誤訊息</returns>
        Task<DataMigrationResult> MigrateReservationDateTimeFields();

        /// <summary>
        /// 驗證資料遷移的正確性和完整性
        /// </summary>
        /// <returns>驗證結果</returns>
        Task<DataMigrationValidationResult> ValidateMigration();

        /// <summary>
        /// 取得需要遷移的預約記錄數量
        /// </summary>
        /// <returns>需要遷移的記錄數量</returns>
        Task<int> GetPendingMigrationCount();
    }

    public class DataMigrationResult
    {
        public bool Success { get; set; }
        public int ProcessedCount { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public string Message { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }
    }

    public class DataMigrationValidationResult
    {
        public bool IsValid { get; set; }
        public int TotalRecords { get; set; }
        public int MigratedRecords { get; set; }
        public int UnmigratedRecords { get; set; }
        public int InconsistentRecords { get; set; }
        public List<string> ValidationErrors { get; set; } = new List<string>();
        public string Summary { get; set; } = string.Empty;
    }
}