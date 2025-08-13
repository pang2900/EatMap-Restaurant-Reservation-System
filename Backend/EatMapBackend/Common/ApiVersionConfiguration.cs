using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace EatMapBackend.Common
{
    /// <summary>
    /// API 版本控制配置
    /// API Version Control Configuration
    /// </summary>
    public static class ApiVersionConfiguration
    {
        /// <summary>
        /// 當前支援的 API 版本
        /// Currently supported API versions
        /// </summary>
        public static class SupportedVersions
        {
            public static readonly ApiVersion V1_0 = new(1, 0);
            public static readonly ApiVersion V2_0 = new(2, 0);
        }

        /// <summary>
        /// API 版本映射配置
        /// API version mapping configuration
        /// </summary>
        public static readonly Dictionary<string, ApiVersion> VersionMapping = new()
        {
            // 舊版 API (v1.0) - 使用代理模式的舊路徑
            { "/api/MemberAccount", SupportedVersions.V1_0 },
            
            // 新版 API (v2.0) - 新的結構化路徑
            { "/api/member/auth", SupportedVersions.V2_0 },
            { "/api/member/registration", SupportedVersions.V2_0 },
            { "/api/member/verification", SupportedVersions.V2_0 },
            { "/api/member/profile", SupportedVersions.V2_0 }
        };

        /// <summary>
        /// 版本棄用資訊
        /// Version deprecation information
        /// </summary>
        public static readonly Dictionary<ApiVersion, DeprecationInfo> DeprecationInfo = new()
        {
            {
                SupportedVersions.V1_0,
                new DeprecationInfo
                {
                    IsDeprecated = false, // 目前尚未棄用，但計劃在未來棄用
                    DeprecationDate = DateTime.Parse("2025-12-31"), // 計劃棄用日期
                    SunsetDate = DateTime.Parse("2026-06-30"), // 計劃停止支援日期
                    ReplacementVersion = SupportedVersions.V2_0,
                    Message = "請遷移到 v2.0 API，使用新的結構化路徑。v1.0 將在 2025 年底開始棄用。"
                }
            }
        };

        /// <summary>
        /// 根據路徑獲取 API 版本
        /// Get API version based on path
        /// </summary>
        /// <param name="path">API 路徑</param>
        /// <returns>對應的 API 版本</returns>
        public static ApiVersion GetVersionByPath(string path)
        {
            foreach (var mapping in VersionMapping)
            {
                if (path.StartsWith(mapping.Key, StringComparison.OrdinalIgnoreCase))
                {
                    return mapping.Value;
                }
            }
            
            // 預設返回 v1.0
            return SupportedVersions.V1_0;
        }

        /// <summary>
        /// 檢查版本是否已棄用
        /// Check if version is deprecated
        /// </summary>
        /// <param name="version">API 版本</param>
        /// <returns>是否已棄用</returns>
        public static bool IsVersionDeprecated(ApiVersion version)
        {
            if (DeprecationInfo.TryGetValue(version, out var info))
            {
                return info.IsDeprecated || DateTime.UtcNow >= info.DeprecationDate;
            }
            return false;
        }

        /// <summary>
        /// 獲取版本棄用資訊
        /// Get version deprecation information
        /// </summary>
        /// <param name="version">API 版本</param>
        /// <returns>棄用資訊</returns>
        public static DeprecationInfo? GetDeprecationInfo(ApiVersion version)
        {
            return DeprecationInfo.TryGetValue(version, out var info) ? info : null;
        }
    }

    /// <summary>
    /// 版本棄用資訊
    /// Version deprecation information
    /// </summary>
    public class DeprecationInfo
    {
        /// <summary>
        /// 是否已棄用
        /// Whether it's deprecated
        /// </summary>
        public bool IsDeprecated { get; set; }

        /// <summary>
        /// 棄用日期
        /// Deprecation date
        /// </summary>
        public DateTime DeprecationDate { get; set; }

        /// <summary>
        /// 停止支援日期
        /// Sunset date
        /// </summary>
        public DateTime SunsetDate { get; set; }

        /// <summary>
        /// 替代版本
        /// Replacement version
        /// </summary>
        public ApiVersion ReplacementVersion { get; set; } = null!;

        /// <summary>
        /// 棄用訊息
        /// Deprecation message
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}