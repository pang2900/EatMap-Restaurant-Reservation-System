using EatMapBackend.Dtos.Payment;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace EatMapBackend.Controllers.Member
{
    [Route("api/payment")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(EatMapV2Context context, IConfiguration configuration, ILogger<PaymentController> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// 建立付款訂單（綠界整合）
        /// </summary>
        /// <param name="paymentRequest">付款請求</param>
        /// <returns>付款回應包含付款URL</returns>
        [HttpPost("create-order")]
        //[Authorize(Roles = "Member")]
        public async Task<ActionResult<PaymentResponseDto>> CreatePaymentOrder([FromBody] PaymentRequestDto paymentRequest)
        {

            // 1. 從 token 獲取會員 ID
            var memberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out var memberId))
            {
                return Unauthorized(new { message = "無效的用戶令牌" });
            }
            _logger.LogInformation("User ID: {UserId}, Reservation ID: {ReservationId}", memberId, paymentRequest.ReservationId);

            try
            {
                // 2. 驗證預約是否存在且屬於該會員 (不追蹤)
                var reservation = await _context.Reservations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.ReservationId == paymentRequest.ReservationId && r.MemberId == memberId);

                if (reservation == null)
                {
                    return NotFound(new { message = "找不到指定的預約或您沒有權限存取" });
                }

                // 手動載入 Restaurant (為取得餐廳名稱，不追蹤)
                var restaurant = await _context.Restaurants
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.RestaurantId == reservation.RestaurantId);

                if (restaurant == null) {
                    return NotFound(new { message = "找不到預約所屬的餐廳" });
                }

                // 3. 檢查預約狀態
                if (reservation.ReserveStatus == (int)ReservationStatus.Cancelled) {
                    return BadRequest(new { message = "已取消的預約無法付款" });
                }

                // 4. 檢查是否已經有付款記錄
                var hasPaid = await _context.Payments
                .AnyAsync(p => p.ReservationId == paymentRequest.ReservationId
                            && p.Status == PaymentStatus.Paid);

                if (hasPaid) {
                    return BadRequest(new { message = "此預約已經完成付款" });
                }

                // 5. 計算訂金金額（10%）
                var depositAmount = Math.Round(paymentRequest.Amount * 0.1m, 2);
                if (depositAmount < 1)
                {
                    depositAmount = 1; // 最低訂金1元
                }

                // 6. 產生交易編號
                var transactionId = GenerateTransactionId();

                // 7. 建立一個乾淨的 Reservation 存根並附加，以避免觸發導覽屬性問題
                var reservationStub = new Models.Reservation { ReservationId = reservation.ReservationId };
                _context.Attach(reservationStub);

                // 8. 建立付款記錄，並直接關聯到 Reservation 存根
                var payment = new Payment
                {
                    Reservation = reservationStub, // 直接賦予導覽屬性
                    TransactionId = transactionId,
                    Amount = depositAmount,
                    Status = PaymentStatus.Pending,
                    Type = PaymentType.Deposit,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Payments.Add(payment);

                try {
                    await _context.SaveChangesAsync();
                } catch (Exception ex) {
                    return StatusCode(500, new {
                        message = "建立付款訂單時發生錯誤",
                        details = ex.InnerException?.Message ?? ex.Message
                    });
                }

                var redirectUrl = $"/api/payment/redirect/{payment.Id}";

                return Ok(new {
                    paymentId = payment.Id,
                    redirectUrl
                }); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "建立付款訂單時發生錯誤", details = ex.Message });
            }
        }

        /// <summary>
        /// 產生交易編號
        /// </summary>
        /// <returns>唯一的交易編號</returns>
        private string GenerateTransactionId()
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var random = new Random().Next(1000, 9999);
            return $"EM{timestamp}{random}";
        }

       

        /// <summary>
        /// 產生 CheckMacValue
        /// </summary>
        /// <param name="parameters">參數字典</param>
        /// <param name="hashKey">HashKey</param>
        /// <param name="hashIV">HashIV</param>
        /// <returns>CheckMacValue</returns>
        private string GenerateCheckMacValue(Dictionary<string, string> parameters, string hashKey, string hashIV)
        {
            // 1. 參數依照字母順序排序（忽略大小寫）
            var sortedParams = parameters
                .Where(p => p.Key != "CheckMacValue")
                .OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase)
                .ToList();

            // 2. 組合參數字串
            var paramString = string.Join("&", sortedParams.Select(p => $"{p.Key}={p.Value}"));

            // 3. 前後加上 HashKey 和 HashIV
            var rawString = $"HashKey={hashKey}&{paramString}&HashIV={hashIV}";

            // 4. URL Encode
            var encodedString = HttpUtility.UrlEncode(rawString).ToLower();

            // 5. SHA256 加密
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(encodedString));
                return BitConverter.ToString(hashBytes).Replace("-", "").ToUpper();
            }
        }

        /// <summary>
        /// 付款重定向頁面
        /// </summary>
        /// <param name="paymentId">付款ID</param>
        /// <returns>付款表單頁面</returns>
        [HttpGet("redirect/{paymentId}")]
        public async Task<IActionResult> PaymentRedirect(int paymentId, string returnBase)
        {
            try
            {
                var payment = await _context.Payments
                    .Include(p => p.Reservation)
                    .ThenInclude(r => r.Restaurant)
                    .FirstOrDefaultAsync(p => p.Id == paymentId);

                if (payment == null)
                {
                    return NotFound("找不到付款記錄");
                }

                //var paymentUrl = GenerateECPayUrl(payment, payment.Reservation);
                var formHtml = GenerateECPayForm(payment, returnBase);

                return Content(formHtml, "text/html");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"產生付款頁面時發生錯誤: {ex.Message}");
            }
        }

        /// <summary>
        /// 產生綠界付款表單HTML
        /// </summary>
        /// <param name="payment">付款記錄</param>
        /// <param name="reservation">預約記錄</param>
        /// <returns>完整的HTML頁面</returns>
        private string GenerateECPayForm(Payment payment, string returnBase)
        {
            // 綠界設定
            var merchantId = _configuration["ECPay:MerchantId"] ?? "3002607";
            var hashKey = _configuration["ECPay:HashKey"] ?? "pwFHCqoQZGmho4w6";
            var hashIV = _configuration["ECPay:HashIV"] ?? "EkRm7iFT261dpevs";
            var baseUrl = _configuration["ECPay:BaseUrl"] ?? "https://payment-stage.ecpay.com.tw/Cashier/AioCheckOut/V5";
            //var returnUrl = _configuration["ECPay:ReturnUrl"] ?? $"{Request.Scheme}://{Request.Host}/api/payment/webhook/ecpay";
            var returnUrl = $"{_configuration["Ngrok_Forwarding"]}/api/payment/webhook/ecpay";
            var clientBackUrl = _configuration["ECPay:ClientBackUrl"] ?? $"{returnBase}/member/reservations";

            // 建立付款參數
            var parameters = new Dictionary<string, string>
            {
                ["MerchantID"] = merchantId,
                ["MerchantTradeNo"] = payment.TransactionId,
                ["MerchantTradeDate"] = payment.CreatedAt.ToString("yyyy/MM/dd HH:mm:ss"),
                ["PaymentType"] = "aio",
                ["TotalAmount"] = ((int)payment.Amount).ToString(),
                ["TradeDesc"] = $"EatMap預約訂金-{payment.Reservation.Restaurant.Name}",
                ["ItemName"] = $"預約訂金#{payment.TransactionId}",
                ["ReturnURL"] = returnUrl,
                ["ClientBackURL"] = clientBackUrl,
                ["ChoosePayment"] = "ALL",
                ["EncryptType"] = "1"
            };

            // 產生 CheckMacValue
            var checkMacValue = GenerateCheckMacValue(parameters, hashKey, hashIV);
            parameters["CheckMacValue"] = checkMacValue;

            // 建立完整的HTML頁面
            var htmlBuilder = new StringBuilder();
            htmlBuilder.AppendLine("<!DOCTYPE html>");
            htmlBuilder.AppendLine("<html>");
            htmlBuilder.AppendLine("<head>");
            htmlBuilder.AppendLine("<meta charset='utf-8'>");
            htmlBuilder.AppendLine("<title>EatMap 付款處理中...</title>");
            htmlBuilder.AppendLine("<style>");
            htmlBuilder.AppendLine("body { font-family: Arial, sans-serif; text-align: center; padding: 50px; }");
            htmlBuilder.AppendLine(".loading { font-size: 18px; color: #666; }");
            htmlBuilder.AppendLine("</style>");
            htmlBuilder.AppendLine("</head>");
            htmlBuilder.AppendLine("<body>");
            htmlBuilder.AppendLine("<div class='loading'>正在跳轉至付款頁面，請稍候...</div>");
            htmlBuilder.AppendLine($"<form id='ecpayForm' method='post' action='{baseUrl}'>");
            
            foreach (var param in parameters)
            {
                htmlBuilder.AppendLine($"<input type='hidden' name='{param.Key}' value='{param.Value}' />");
            }
            
            htmlBuilder.AppendLine("</form>");
            htmlBuilder.AppendLine("<script>");
            htmlBuilder.AppendLine("setTimeout(function() { document.getElementById('ecpayForm').submit(); }, 1000);");
            htmlBuilder.AppendLine("</script>");
            htmlBuilder.AppendLine("</body>");
            htmlBuilder.AppendLine("</html>");
            
            return htmlBuilder.ToString();
        }
    }
}