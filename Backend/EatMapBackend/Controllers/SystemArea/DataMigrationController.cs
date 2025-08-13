using EatMapBackend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 需要授權才能執行資料遷移
    public class DataMigrationController : ControllerBase
    {
        private readonly IDataMigrationService _dataMigrationService;
        private readonly ILogger<DataMigrationController> _logger;

        public DataMigrationController(
            IDataMigrationService dataMigrationService,
            ILogger<DataMigrationController> logger)
        {
            _dataMigrationService = dataMigrationService;
            _logger = logger;
        }

        /// <summary>
        /// 取得待遷移的預約記錄數量
        /// </summary>
        [HttpGet("pending-count")]
        public async Task<IActionResult> GetPendingMigrationCount()
        {
            try
            {
                var count = await _dataMigrationService.GetPendingMigrationCount();
                return Ok(new { pendingCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得待遷移記錄數量時發生錯誤");
                return StatusCode(500, new { error = "取得待遷移記錄數量失敗" });
            }
        }

        /// <summary>
        /// 執行預約日期時間欄位資料遷移
        /// </summary>
        [HttpPost("migrate-reservation-datetime")]
        public async Task<IActionResult> MigrateReservationDateTime()
        {
            try
            {
                _logger.LogInformation("開始執行預約日期時間資料遷移");
                
                var result = await _dataMigrationService.MigrateReservationDateTimeFields();
                
                if (result.Success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = result.Message,
                        processedCount = result.ProcessedCount,
                        successCount = result.SuccessCount,
                        errorCount = result.ErrorCount,
                        completedAt = result.CompletedAt,
                        errors = result.Errors
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = result.Message,
                        processedCount = result.ProcessedCount,
                        successCount = result.SuccessCount,
                        errorCount = result.ErrorCount,
                        completedAt = result.CompletedAt,
                        errors = result.Errors
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "執行資料遷移時發生錯誤");
                return StatusCode(500, new { error = "資料遷移執行失敗", details = ex.Message });
            }
        }

        /// <summary>
        /// 驗證資料遷移結果
        /// </summary>
        [HttpGet("validate-migration")]
        public async Task<IActionResult> ValidateMigration()
        {
            try
            {
                var result = await _dataMigrationService.ValidateMigration();
                
                return Ok(new
                {
                    isValid = result.IsValid,
                    summary = result.Summary,
                    totalRecords = result.TotalRecords,
                    migratedRecords = result.MigratedRecords,
                    unmigratedRecords = result.UnmigratedRecords,
                    inconsistentRecords = result.InconsistentRecords,
                    validationErrors = result.ValidationErrors
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "驗證資料遷移時發生錯誤");
                return StatusCode(500, new { error = "資料遷移驗證失敗", details = ex.Message });
            }
        }

        /// <summary>
        /// 取得資料遷移狀態摘要
        /// </summary>
        [HttpGet("status")]
        public async Task<IActionResult> GetMigrationStatus()
        {
            try
            {
                var pendingCount = await _dataMigrationService.GetPendingMigrationCount();
                var validation = await _dataMigrationService.ValidateMigration();
                
                return Ok(new
                {
                    pendingMigrationCount = pendingCount,
                    migrationComplete = pendingCount == 0,
                    validationSummary = validation.Summary,
                    isDataConsistent = validation.IsValid,
                    lastChecked = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "取得遷移狀態時發生錯誤");
                return StatusCode(500, new { error = "取得遷移狀態失敗", details = ex.Message });
            }
        }
    }
}