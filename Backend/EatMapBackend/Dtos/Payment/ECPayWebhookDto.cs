using System;

namespace EatMapBackend.Dtos.Payment
{
    public class ECPayWebhookDto {
        public string MerchantID { get; set; } = string.Empty;
        public string MerchantTradeNo { get; set; } = string.Empty;
        public string? StoreID { get; set; }
        public string RtnCode { get; set; } = string.Empty;
        public string RtnMsg { get; set; } = string.Empty;
        public string TradeNo { get; set; } = string.Empty;
        public string TradeAmt { get; set; } = string.Empty;
        public string PaymentDate { get; set; } = string.Empty;
        public string PaymentType { get; set; } = string.Empty;
        public string? PaymentTypeChargeFee { get; set; }
        public string TradeDate { get; set; } = string.Empty;
        public string? SimulatePaid { get; set; }
        public string CheckMacValue { get; set; } = string.Empty;

        // 可能的額外參數（如果綠界有傳送自訂欄位）
        public string? CustomField1 { get; set; }
        public string? CustomField2 { get; set; }
        public string? CustomField3 { get; set; }
        public string? CustomField4 { get; set; }
    }
}