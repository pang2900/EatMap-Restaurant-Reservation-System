using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace EatMapBackend.Common
{
    /// <summary>
    /// API 文檔生成器 - 為新舊 API 路徑生成統一的文檔
    /// API Documentation Generator - Generates unified documentation for old and new API paths
    /// </summary>
    public class ApiDocumentationGenerator : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            // 添加 API 版本資訊
            swaggerDoc.Info.Version = "v1.0/v2.0";
            swaggerDoc.Info.Title = "EatMap Member API";
            swaggerDoc.Info.Description = GetApiDescription();
            
            // 添加版本相關的標頭參數
            AddVersionHeaders(swaggerDoc);
            
            // 添加路徑對照資訊
            AddPathMappingInfo(swaggerDoc);
        }

        private string GetApiDescription()
        {
            return @"
# EatMap 會員帳戶 API

本 API 提供兩個版本：

## v1.0 (舊版 - 維護模式)
- 路徑格式: `/api/MemberAccount/*`
- 狀態: 維護中，計劃於 2025-12-31 開始棄用
- 使用代理模式保持向後相容性

## v2.0 (新版 - 推薦使用)
- 路徑格式: `/api/member/{category}/*`
- 狀態: 當前推薦版本
- 結構化設計，更好的可維護性

## 路徑分類

### 認證相關 (Authentication)
- 基礎路徑: `/api/member/auth`
- 功能: 登入、社群登入、忘記密碼、重設密碼

### 註冊相關 (Registration)
- 基礎路徑: `/api/member/registration`
- 功能: 會員註冊、快速註冊、完成社群註冊

### 驗證相關 (Verification)
- 基礎路徑: `/api/member/verification`
- 功能: 驗證碼驗證、手機驗證、發送驗證碼

### 個人資料 (Profile)
- 基礎路徑: `/api/member/profile`
- 功能: 查詢和修改會員資料

## 版本控制

### 指定版本的方式
1. 查詢參數: `?version=2.0`
2. HTTP 標頭: `X-API-Version: 2.0`
3. URL 路徑: 自動根據路徑判斷版本

### 回應標頭
- `X-API-Version`: 當前使用的 API 版本
- `X-API-New-Path`: (僅 v1.0) 建議使用的新路徑
- `X-API-Deprecated`: (如適用) 是否為棄用版本
- `X-API-Deprecation-Date`: (如適用) 棄用日期
- `X-API-Sunset-Date`: (如適用) 停止支援日期

## 遷移指南

建議按以下順序遷移：
1. 新功能優先使用 v2.0 API
2. 逐步將現有功能遷移到 v2.0
3. 在棄用日期前完成所有遷移

詳細的遷移指南請參考: `/docs/API_路徑對照表.md`
";
        }

        private void AddVersionHeaders(OpenApiDocument swaggerDoc)
        {
            // 添加全域參數定義
            swaggerDoc.Components.Parameters.Add("ApiVersion", new OpenApiParameter
            {
                Name = "X-API-Version",
                In = ParameterLocation.Header,
                Description = "API 版本 (可選，預設為 1.0)",
                Required = false,
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Enum = new List<Microsoft.OpenApi.Any.IOpenApiAny>
                    {
                        new Microsoft.OpenApi.Any.OpenApiString("1.0"),
                        new Microsoft.OpenApi.Any.OpenApiString("2.0")
                    },
                    Default = new Microsoft.OpenApi.Any.OpenApiString("1.0")
                }
            });
        }

        private void AddPathMappingInfo(OpenApiDocument swaggerDoc)
        {
            // 為每個路徑添加對照資訊
            var pathsToUpdate = new Dictionary<string, OpenApiPathItem>();

            foreach (var path in swaggerDoc.Paths)
            {
                var pathItem = path.Value;
                var pathKey = path.Key;

                // 為舊版 API 路徑添加新路徑建議
                if (pathKey.StartsWith("/api/MemberAccount"))
                {
                    AddLegacyApiInfo(pathItem, pathKey);
                }
                // 為新版 API 路徑添加版本資訊
                else if (pathKey.StartsWith("/api/member"))
                {
                    AddNewApiInfo(pathItem, pathKey);
                }
            }
        }

        private void AddLegacyApiInfo(OpenApiPathItem pathItem, string pathKey)
        {
            var description = $@"
**⚠️ 舊版 API (v1.0)**

此 API 路徑為舊版格式，建議遷移到新版 API。

**對應的新版路徑:**
{GetNewPathForLegacy(pathKey)}

**版本資訊:**
- 當前版本: v1.0
- 狀態: 維護中
- 計劃棄用日期: 2025-12-31
- 停止支援日期: 2026-06-30

**回應標頭:**
- `X-API-Version: 1.0`
- `X-API-New-Path: {GetNewPathForLegacy(pathKey)}`
";

            foreach (var operation in pathItem.Operations)
            {
                if (operation.Value.Description != null)
                {
                    operation.Value.Description += description;
                }
                else
                {
                    operation.Value.Description = description;
                }

                // 添加棄用標記
                operation.Value.Deprecated = false; // 目前尚未棄用，但計劃棄用
                
                // 添加標籤
                operation.Value.Tags.Add(new OpenApiTag { Name = "Legacy API (v1.0)" });
            }
        }

        private void AddNewApiInfo(OpenApiPathItem pathItem, string pathKey)
        {
            var category = GetCategoryFromPath(pathKey);
            var description = $@"
**✅ 新版 API (v2.0)**

此 API 路徑為新版格式，推薦使用。

**分類:** {category}
**版本:** v2.0
**狀態:** 推薦使用

**回應標頭:**
- `X-API-Version: 2.0`
";

            foreach (var operation in pathItem.Operations)
            {
                if (operation.Value.Description != null)
                {
                    operation.Value.Description += description;
                }
                else
                {
                    operation.Value.Description = description;
                }

                // 添加標籤
                operation.Value.Tags.Add(new OpenApiTag { Name = $"New API (v2.0) - {category}" });
            }
        }

        private string GetNewPathForLegacy(string legacyPath)
        {
            // 簡化的路徑映射邏輯
            var mappings = new Dictionary<string, string>
            {
                { "/api/MemberAccount/login", "/api/member/auth/login" },
                { "/api/MemberAccount/social-login", "/api/member/auth/social-login" },
                { "/api/MemberAccount/forgot-password", "/api/member/auth/forgot-password" },
                { "/api/MemberAccount/reset-password", "/api/member/auth/reset-password" },
                { "/api/MemberAccount/register", "/api/member/registration/register" },
                { "/api/MemberAccount/quick-register", "/api/member/registration/quick-register" },
                { "/api/MemberAccount/complete-social-registration", "/api/member/registration/complete-social-registration" },
                { "/api/MemberAccount/verify-code", "/api/member/verification/verify-code" },
                { "/api/MemberAccount/verify-phone", "/api/member/verification/verify-phone" },
                { "/api/MemberAccount/send-verification-code", "/api/member/verification/send-verification-code" },
                { "/api/MemberAccount/send-phone-verification", "/api/member/verification/send-phone-verification" },
                { "/api/MemberAccount/profile", "/api/member/profile" },
                { "/api/MemberAccount/logout", "/api/member/auth/logout" },
                { "/api/MemberAccount/logout-all", "/api/member/auth/logout-all" }
            };

            return mappings.TryGetValue(legacyPath, out var newPath) ? newPath : "未知路徑";
        }

        private string GetCategoryFromPath(string path)
        {
            if (path.Contains("/auth/")) return "認證 (Authentication)";
            if (path.Contains("/registration/")) return "註冊 (Registration)";
            if (path.Contains("/verification/")) return "驗證 (Verification)";
            if (path.Contains("/profile")) return "個人資料 (Profile)";
            return "其他";
        }
    }

    /// <summary>
    /// Swagger 配置擴展方法
    /// Swagger Configuration Extension Methods
    /// </summary>
    public static class SwaggerConfigurationExtensions
    {
        /// <summary>
        /// 配置 API 文檔生成
        /// Configure API Documentation Generation
        /// </summary>
        /// <param name="services">服務集合</param>
        /// <returns>服務集合</returns>
        public static IServiceCollection AddApiDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1.0",
                    Title = "EatMap Member API (Legacy)",
                    Description = "舊版會員帳戶 API - 維護模式",
                    Contact = new OpenApiContact
                    {
                        Name = "EatMap 開發團隊",
                        Email = "dev-team@eatmap.com"
                    }
                });

                c.SwaggerDoc("v2", new OpenApiInfo
                {
                    Version = "v2.0",
                    Title = "EatMap Member API (New)",
                    Description = "新版會員帳戶 API - 推薦使用",
                    Contact = new OpenApiContact
                    {
                        Name = "EatMap 開發團隊",
                        Email = "dev-team@eatmap.com"
                    }
                });

                // 添加文檔過濾器
                c.DocumentFilter<ApiDocumentationGenerator>();

                // 添加 JWT 認證配置
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });

                // 包含 XML 註解
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }
            });

            return services;
        }
    }
}