using System.Text.RegularExpressions;

namespace EatMapBackend.Utilities
{
    public static class PhoneHelper
    {
        // 允許的電話號碼格式：數字、括號、空格、連字號，開頭可選 '+'
        // 總長度 6 到 20 個字元
        private static readonly Regex PhoneValidationRegex = new Regex(@"^[+]?[0-9()\s-]{6,20}$", RegexOptions.Compiled);

        // 用於正規化電話號碼，只保留數字
        private static readonly Regex DigitsOnlyRegex = new Regex(@"[^0-9]", RegexOptions.Compiled);

        /// <summary>
        /// 驗證電話號碼格式是否符合預期。
        /// </summary>
        /// <param name="phoneNumber">要驗證的電話號碼字串。</param>
        /// <returns>如果格式有效則為 true，否則為 false。</returns>
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return false;
            }
            return PhoneValidationRegex.IsMatch(phoneNumber);
        }

        /// <summary>
        /// 將電話號碼正規化，移除所有非數字字元。
        /// </summary>
        /// <param name="phoneNumber">要正規化的電話號碼字串。</param>
        /// <returns>只包含數字的電話號碼字串。</returns>
        public static string NormalizePhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return string.Empty;
            }
            return DigitsOnlyRegex.Replace(phoneNumber, string.Empty);
        }
    }
}
