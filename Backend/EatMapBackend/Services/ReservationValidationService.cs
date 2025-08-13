using System;
using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Services
{
    public class ReservationValidationService
    {
        public ValidationResult ValidateReservationDateTime(string date, string time)
        {
            var result = new ValidationResult();

            // 驗證日期格式
            if (string.IsNullOrWhiteSpace(date))
            {
                result.AddError("預約日期不能為空");
                return result;
            }

            if (!DateOnly.TryParse(date, out var parsedDate))
            {
                result.AddError("日期格式無效，請使用 YYYY-MM-DD 格式");
                return result;
            }

            // 驗證時間格式
            if (string.IsNullOrWhiteSpace(time))
            {
                result.AddError("預約時間不能為空");
                return result;
            }

            if (!TimeOnly.TryParse(time, out var parsedTime))
            {
                result.AddError("時間格式無效，請使用 HH:mm 格式");
                return result;
            }

            // 驗證日期不能是過去
            if (parsedDate < DateOnly.FromDateTime(DateTime.Today))
            {
                result.AddError("預約日期不能是過去的日期");
                return result;
            }

            // 驗證營業時間 (假設營業時間為 10:00-22:00)
            var openTime = new TimeOnly(10, 0);
            var closeTime = new TimeOnly(22, 0);
            
            if (parsedTime < openTime || parsedTime > closeTime)
            {
                result.AddError($"預約時間必須在營業時間內 ({openTime:HH:mm} - {closeTime:HH:mm})");
                return result;
            }

            // 驗證不能預約太遠的未來日期 (例如：3個月內)
            var maxFutureDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(3));
            if (parsedDate > maxFutureDate)
            {
                result.AddError("預約日期不能超過3個月");
                return result;
            }

            result.IsValid = true;
            result.ParsedDate = parsedDate;
            result.ParsedTime = parsedTime;

            return result;
        }

        public ValidationResult ValidatePartySize(int partySize)
        {
            var result = new ValidationResult();

            if (partySize < 1)
            {
                result.AddError("用餐人數必須至少為1人");
                return result;
            }

            if (partySize > 20)
            {
                result.AddError("用餐人數不能超過20人");
                return result;
            }

            result.IsValid = true;
            return result;
        }

        public ValidationResult ValidateContactPhone(string? phone)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(phone))
            {
                result.AddError("聯絡電話不能為空");
                return result;
            }

            // 簡單的台灣手機號碼格式驗證
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^09\d{8}$"))
            {
                result.AddError("請輸入有效的手機號碼格式 (09xxxxxxxx)");
                return result;
            }

            result.IsValid = true;
            return result;
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; } = false;
        public List<string> Errors { get; set; } = new List<string>();
        public DateOnly? ParsedDate { get; set; }
        public TimeOnly? ParsedTime { get; set; }

        public void AddError(string error)
        {
            Errors.Add(error);
            IsValid = false;
        }

        public string GetErrorMessage()
        {
            return string.Join("; ", Errors);
        }
    }
}