using EatMapBackend.Dtos.Payment;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace EatMapBackend.Controllers.Member {
    [Route("api/payment/webhook")]
    [ApiController]
    public class PaymentWebhookController : ControllerBase {
        private readonly EatMapV2Context _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentWebhookController> _logger;

        public PaymentWebhookController(
            EatMapV2Context context,
            IConfiguration configuration,
            ILogger<PaymentWebhookController> logger) {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// 處理綠界付款回調
        /// </summary>
        /// <param name="webhookData">綠界回調資料</param>
        /// <returns>處理結果</returns>
        [HttpPost("ecpay")]
        public async Task<IActionResult> HandleECPayWebhook([FromForm] ECPayWebhookDto webhookData) {
            _logger.LogInformation("🚀 收到綠界付款回調");

            var form = await Request.ReadFormAsync();
            foreach (var key in form.Keys) {
                _logger.LogInformation("🔍 傳入欄位: {Key} = '{Value}'", key, form[key]);
            }

            try {
                // 記錄原始資料
                _logger.LogInformation("📥 原始 Webhook 資料: {@WebhookData}", webhookData);

                // 1. 驗證 CheckMacValue
                var isValid = ValidateCheckMacValue(form);
                if (!isValid) {
                    _logger.LogWarning("❌ 綠界回調驗證失敗");
                    return BadRequest("驗證失敗");
                }

                _logger.LogInformation("✅ CheckMacValue 驗證通過");

                // 2. 查找對應的付款記錄
                var payment = await _context.Payments
                    .Include(p => p.Reservation)
                    .FirstOrDefaultAsync(p => p.TransactionId == webhookData.MerchantTradeNo);

                if (payment == null) {
                    _logger.LogWarning("⚠️ 找不到對應的付款記錄: {MerchantTradeNo}", webhookData.MerchantTradeNo);
                    return NotFound("找不到對應的付款記錄");
                }

                _logger.LogInformation("🔍 找到付款記錄: PaymentId={PaymentId}, ReservationId={ReservationId}",
                    payment.Id, payment.ReservationId);

                // 3. 開始資料庫交易
                using var transaction = await _context.Database.BeginTransactionAsync();
                try {
                    // 4. 更新付款狀態
                    if (int.TryParse(webhookData.RtnCode, out var rtnCode) && rtnCode == 1) // 付款成功
                    {
                        _logger.LogInformation("💰 付款成功處理中...");

                        payment.Status = PaymentStatus.Paid;
                        payment.UpdatedAt = DateTime.UtcNow;
                        payment.ECPayResponse = System.Text.Json.JsonSerializer.Serialize(webhookData);

                        // 5. 更新預約狀態
                        var reservation = payment.Reservation;
                        if (reservation != null) {
                            reservation.PaymentStatus = (int)PaymentStatus.Paid;
                            reservation.ReserveStatus = (int)ReservationStatus.Completed;
                            reservation.UpdatedDate = DateTime.UtcNow;
                            _logger.LogInformation("📋 已更新預約狀態為已確認: ReservationId={ReservationId}", reservation.ReservationId);
                        }

                        // 6. 儲存變更
                        await _context.SaveChangesAsync();

                        // 7. 提交交易
                        await transaction.CommitAsync();

                        // 8. 記錄成功資訊
                        _logger.LogInformation("🎉 付款處理完成: {@PaymentInfo}", new {
                            PaymentId = payment.Id,
                            ReservationId = payment.ReservationId,
                            TransactionId = payment.TransactionId,
                            Status = payment.Status.ToString(),
                            TradeNo = webhookData.TradeNo,
                            TradeAmt = webhookData.TradeAmt,
                            PaymentDate = webhookData.PaymentDate
                        });

                        return Ok("1|OK");
                    } else // 付款失敗
                      {
                        _logger.LogWarning("💸 付款失敗處理中: RtnCode={RtnCode}, RtnMsg={RtnMsg}",
                            webhookData.RtnCode, webhookData.RtnMsg);

                        payment.Status = PaymentStatus.Failed;
                        payment.UpdatedAt = DateTime.UtcNow;
                        payment.ECPayResponse = System.Text.Json.JsonSerializer.Serialize(webhookData);

                        // 預約狀態可以考慮設為付款失敗或保持原狀
                        var reservation = payment.Reservation;
                        if (reservation != null) {
                            // 可以設定為付款失敗狀態，或者保持原來的待付款狀態
                             reservation.PaymentStatus = (int)(int)PaymentStatus.Failed;
                            reservation.UpdatedDate = DateTime.UtcNow;
                        }

                        // 儲存變更
                        await _context.SaveChangesAsync();

                        // 提交交易
                        await transaction.CommitAsync();

                        _logger.LogWarning("⚠️ 付款失敗已記錄: TransactionId={TransactionId}", payment.TransactionId);
                        return Ok("1|OK");
                    }
                } catch (Exception ex) {
                    // 回滾交易
                    await transaction.RollbackAsync();
                    _logger.LogError(ex, "💥 處理付款回調時發生資料庫錯誤: MerchantTradeNo={MerchantTradeNo}", webhookData.MerchantTradeNo);
                    return StatusCode(500, "處理付款回調時發生錯誤");
                }
            } catch (Exception ex) {
                _logger.LogError(ex, "🚨 處理付款回調時發生未處理的錯誤: {@WebhookData}", webhookData);
                return StatusCode(500, "處理付款回調時發生未處理的錯誤");
            }
        }

        /// <summary>
        /// 驗證 CheckMacValue
        /// </summary>
        /// <param name="webhookData">綠界回調資料</param>
        /// <returns>是否有效</returns>
        private bool ValidateCheckMacValue(IFormCollection form) {
            try {
                // 綠界設定（建議從設定檔讀取）
                var hashKey = "pwFHCqoQZGmho4w6";
                var hashIV = "EkRm7iFT261dpevs";

                _logger.LogInformation("🔑 使用 HashKey: {HashKey}, HashIV: {HashIV}",
                    hashKey.Substring(0, 4) + "****", hashIV.Substring(0, 4) + "****");

                var excludedKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
                    "CheckMacValue",
                    //"CustomField1",
                    //"CustomField2",
                    //"CustomField3",
                    //"CustomField4",
                    //"StoreID"
                };

                // 建立參數字典
                var parameters = form
                    .Where(kvp => !excludedKeys.Contains(kvp.Key))
                    .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.FirstOrDefault() ?? "");

                var receivedMac = form["CheckMacValue"].ToString();

                // 詳細 debug 資訊
                _logger.LogInformation("🔍 參與驗證的參數總數: {Count}", parameters.Count);
                var sortedKeys = parameters.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();
                _logger.LogInformation("📋 參數清單 (按字母順序):");
                foreach (var key in sortedKeys) {
                    _logger.LogInformation("  {Key}: '{Value}'", key, parameters[key]);
                }

                // 產生 CheckMacValue
                var calculatedCheckMacValue = GenerateCheckMacValue(parameters, hashKey, hashIV);

                _logger.LogInformation("🔐 計算的 CheckMacValue: {Calculated}", calculatedCheckMacValue);

                // 比較 CheckMacValue (忽略大小寫)
                var isValid = string.Equals(calculatedCheckMacValue, receivedMac, StringComparison.OrdinalIgnoreCase);
                _logger.LogInformation("✅ 驗證結果: {IsValid}", isValid ? "通過" : "失敗");

                return isValid;
            } catch (Exception ex) {
                _logger.LogError(ex, "🚨 驗證 CheckMacValue 時發生錯誤");
                return false;
            }
        }

        /// <summary>
        /// 產生 CheckMacValue
        /// </summary>
        /// <param name="parameters">參數字典</param>
        /// <param name="hashKey">HashKey</param>
        /// <param name="hashIV">HashIV</param>
        /// <returns>CheckMacValue</returns>
        private string GenerateCheckMacValue(Dictionary<string, string> parameters, string hashKey, string hashIV) {
            try {
                // 1. 排除 CheckMacValue 並按字母順序排序
                var sortedParams = parameters
                    .Where(p => !string.Equals(p.Key, "CheckMacValue", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p.Key, StringComparer.Ordinal)
                    .ToList();

                _logger.LogInformation("🔤 排序後參數順序: {Keys}", string.Join(", ", sortedParams.Select(p => p.Key)));

                // 2. 建立查詢字串 (不進行 URL 編碼)
                var paramString = string.Join("&", sortedParams.Select(p => $"{p.Key}={p.Value}"));

                // 3. 組合完整字串
                var rawString = $"HashKey={hashKey}&{paramString}&HashIV={hashIV}";

                _logger.LogInformation("🔗 組合後字串: {RawString}", rawString);

                // 4. 進行符合綠界規範的 URL 編碼（空白轉 %20，不用 +）
                var encodedString = UrlEncodeECPay(rawString);

                _logger.LogInformation("🔗 URL編碼後字串: {EncodedString}", encodedString);

                // 6. 計算 SHA256
                using var sha256 = SHA256.Create();
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(encodedString));
                var result = BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();

                _logger.LogInformation("🔐 SHA256 計算結果: {Result}", result);

                return result;
            } catch (Exception ex) {
                _logger.LogError(ex, "🚨 產生 CheckMacValue 時發生錯誤");
                throw;
            }
        }
        private static string UrlEncodeECPay(string value) {
            return HttpUtility.UrlEncode(value, Encoding.UTF8)
                .ToLower();
        }
    }
}