using Microsoft.AspNetCore.Mvc;

namespace EatMapBackend.Common
{
    /// <summary>
    /// API 路由映射配置 - 定義舊路徑到新 Controller 的映射關係
    /// API Route Mapping Configuration - Defines mapping from legacy paths to new controllers
    /// </summary>
    public static class ApiRouteMapping
    {
        /// <summary>
        /// 舊版 API 路徑到新 Controller 的映射表
        /// Legacy API paths to new controller mapping table
        /// </summary>
        public static readonly Dictionary<string, (string Controller, string Action)> LegacyRoutes = new()
        {
            // 認證相關 API - Authentication APIs
            { "POST:/api/MemberAccount/login", ("MemberAuth", "Login") },
            { "POST:/api/MemberAccount/social-login", ("MemberAuth", "SocialLogin") },
            { "POST:/api/MemberAccount/forgot-password", ("MemberAuth", "ForgotPassword") },
            { "POST:/api/MemberAccount/reset-password", ("MemberAuth", "ResetPassword") },
            
            // 註冊相關 API - Registration APIs
            { "POST:/api/MemberAccount/register", ("MemberRegistration", "Register") },
            { "POST:/api/MemberAccount/quick-register", ("MemberRegistration", "QuickRegister") },
            { "POST:/api/MemberAccount/complete-social-registration", ("MemberRegistration", "CompleteSocialRegistration") },
            
            // 驗證相關 API - Verification APIs
            { "POST:/api/MemberAccount/verify-code", ("MemberVerification", "VerifyCode") },
            { "POST:/api/MemberAccount/verify-phone", ("MemberVerification", "VerifyPhone") },
            { "POST:/api/MemberAccount/send-verification-code", ("MemberVerification", "SendVerificationCode") },
            { "POST:/api/MemberAccount/send-phone-verification", ("MemberVerification", "SendPhoneVerification") },
            
            // 個人資料相關 API - Profile APIs
            { "GET:/api/MemberAccount/profile", ("MemberProfile", "GetProfile") },
            { "PUT:/api/MemberAccount/profile", ("MemberProfile", "UpdateProfile") },
            
            // 登出相關 API - Logout APIs
            { "POST:/api/MemberAccount/logout", ("MemberAuth", "Logout") },
            { "POST:/api/MemberAccount/logout-all", ("MemberAuth", "LogoutAll") }
        };

        /// <summary>
        /// 新版 API 路徑結構定義
        /// New API path structure definition
        /// </summary>
        public static readonly Dictionary<string, string> NewApiPaths = new()
        {
            // 認證相關 API - Authentication APIs
            { "MemberAuth.Login", "/api/member/auth/login" },
            { "MemberAuth.SocialLogin", "/api/member/auth/social-login" },
            { "MemberAuth.ForgotPassword", "/api/member/auth/forgot-password" },
            { "MemberAuth.ResetPassword", "/api/member/auth/reset-password" },
            
            // 註冊相關 API - Registration APIs
            { "MemberRegistration.Register", "/api/member/registration/register" },
            { "MemberRegistration.QuickRegister", "/api/member/registration/quick-register" },
            { "MemberRegistration.CompleteSocialRegistration", "/api/member/registration/complete-social-registration" },
            
            // 驗證相關 API - Verification APIs
            { "MemberVerification.VerifyCode", "/api/member/verification/verify-code" },
            { "MemberVerification.VerifyPhone", "/api/member/verification/verify-phone" },
            { "MemberVerification.SendVerificationCode", "/api/member/verification/send-verification-code" },
            { "MemberVerification.SendPhoneVerification", "/api/member/verification/send-phone-verification" },
            
            // 個人資料相關 API - Profile APIs
            { "MemberProfile.GetProfile", "/api/member/profile" },
            { "MemberProfile.UpdateProfile", "/api/member/profile" }
        };

        /// <summary>
        /// 根據 HTTP 方法和路徑獲取對應的新 Controller 和 Action
        /// Get corresponding new controller and action based on HTTP method and path
        /// </summary>
        /// <param name="httpMethod">HTTP 方法</param>
        /// <param name="path">API 路徑</param>
        /// <returns>Controller 和 Action 名稱，如果找不到則返回 null</returns>
        public static (string Controller, string Action)? GetNewControllerAction(string httpMethod, string path)
        {
            var key = $"{httpMethod.ToUpper()}:{path}";
            return LegacyRoutes.TryGetValue(key, out var mapping) ? mapping : null;
        }

        /// <summary>
        /// 根據 Controller 和 Action 獲取新的 API 路徑
        /// Get new API path based on controller and action
        /// </summary>
        /// <param name="controller">Controller 名稱</param>
        /// <param name="action">Action 名稱</param>
        /// <returns>新的 API 路徑，如果找不到則返回 null</returns>
        public static string? GetNewApiPath(string controller, string action)
        {
            var key = $"{controller}.{action}";
            return NewApiPaths.TryGetValue(key, out var path) ? path : null;
        }

        /// <summary>
        /// 獲取所有舊版 API 路徑列表
        /// Get all legacy API paths list
        /// </summary>
        /// <returns>舊版 API 路徑列表</returns>
        public static IEnumerable<string> GetAllLegacyPaths()
        {
            return LegacyRoutes.Keys.Select(key => key.Split(':')[1]);
        }

        /// <summary>
        /// 獲取所有新版 API 路徑列表
        /// Get all new API paths list
        /// </summary>
        /// <returns>新版 API 路徑列表</returns>
        public static IEnumerable<string> GetAllNewPaths()
        {
            return NewApiPaths.Values;
        }
    }
}