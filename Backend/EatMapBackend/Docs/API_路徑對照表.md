# API 路徑對照表 (API Path Mapping Guide)

## 概述 (Overview)

本文檔說明 EatMap 會員帳戶 API 的新舊路徑對應關係，以及如何從舊版 API (v1.0) 遷移到新版 API (v2.0)。

This document explains the mapping between old and new API paths for EatMap member account APIs, and how to migrate from legacy API (v1.0) to new API (v2.0).

## API 版本資訊 (API Version Information)

### 支援的版本 (Supported Versions)

| 版本 | 狀態 | 路徑格式 | 說明 |
|------|------|----------|------|
| v1.0 | 維護中 (Maintained) | `/api/MemberAccount/*` | 舊版 API，使用代理模式保持相容性 |
| v2.0 | 推薦使用 (Recommended) | `/api/member/{category}/*` | 新版 API，結構化設計 |

### 版本生命週期 (Version Lifecycle)

- **v1.0**: 計劃於 2025-12-31 開始棄用，2026-06-30 停止支援
- **v2.0**: 當前推薦版本，長期支援

## 完整路徑對照表 (Complete Path Mapping)

### 認證相關 API (Authentication APIs)

| 舊路徑 (v1.0) | 新路徑 (v2.0) | HTTP 方法 | 功能說明 |
|---------------|---------------|-----------|----------|
| `/api/MemberAccount/login` | `/api/member/auth/login` | POST | 會員登入 |
| `/api/MemberAccount/social-login` | `/api/member/auth/social-login` | POST | 社群登入 (Google) |
| `/api/MemberAccount/forgot-password` | `/api/member/auth/forgot-password` | POST | 忘記密碼 |
| `/api/MemberAccount/reset-password` | `/api/member/auth/reset-password` | POST | 重設密碼 |

### 註冊相關 API (Registration APIs)

| 舊路徑 (v1.0) | 新路徑 (v2.0) | HTTP 方法 | 功能說明 |
|---------------|---------------|-----------|----------|
| `/api/MemberAccount/register` | `/api/member/registration/register` | POST | 正式會員註冊 |
| `/api/MemberAccount/quick-register` | `/api/member/registration/quick-register` | POST | 手機快速註冊 |
| `/api/MemberAccount/complete-social-registration` | `/api/member/registration/complete-social-registration` | POST | 完成社群註冊 |

### 驗證相關 API (Verification APIs)

| 舊路徑 (v1.0) | 新路徑 (v2.0) | HTTP 方法 | 功能說明 |
|---------------|---------------|-----------|----------|
| `/api/MemberAccount/verify-code` | `/api/member/verification/verify-code` | POST | 驗證碼驗證 |
| `/api/MemberAccount/verify-phone` | `/api/member/verification/verify-phone` | POST | 手機號碼驗證 |
| `/api/MemberAccount/send-verification-code` | `/api/member/verification/send-verification-code` | POST | 發送驗證碼 |
| `/api/MemberAccount/send-phone-verification` | `/api/member/verification/send-phone-verification` | POST | 發送手機驗證碼 |

### 個人資料相關 API (Profile APIs)

| 舊路徑 (v1.0) | 新路徑 (v2.0) | HTTP 方法 | 功能說明 |
|---------------|---------------|-----------|----------|
| `/api/MemberAccount/profile` | `/api/member/profile` | GET | 查詢會員資料 |
| `/api/MemberAccount/profile` | `/api/member/profile` | PUT | 修改會員資料 |

## 遷移指南 (Migration Guide)

### 階段性遷移策略 (Phased Migration Strategy)

#### 階段 1: 準備階段 (Preparation Phase)
1. 了解新舊 API 路徑對應關係
2. 更新前端 API 呼叫配置
3. 建立測試環境驗證

#### 階段 2: 逐步遷移 (Gradual Migration)
1. 優先遷移新功能到 v2.0 API
2. 逐步將現有功能遷移到 v2.0 API
3. 保持 v1.0 API 作為備援

#### 階段 3: 完全遷移 (Complete Migration)
1. 所有功能使用 v2.0 API
2. 移除 v1.0 API 相關代碼
3. 更新文檔和測試

### 前端代碼修改範例 (Frontend Code Examples)

#### JavaScript/TypeScript 範例

**舊版 API 呼叫 (v1.0)**
```javascript
// 登入 API
const response = await fetch('/api/MemberAccount/login', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(loginData)
});

// 註冊 API
const response = await fetch('/api/MemberAccount/register', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(registerData)
});
```

**新版 API 呼叫 (v2.0)**
```javascript
// 登入 API
const response = await fetch('/api/member/auth/login', {
    method: 'POST',
    headers: { 
        'Content-Type': 'application/json',
        'X-API-Version': '2.0'  // 可選：明確指定版本
    },
    body: JSON.stringify(loginData)
});

// 註冊 API
const response = await fetch('/api/member/registration/register', {
    method: 'POST',
    headers: { 
        'Content-Type': 'application/json',
        'X-API-Version': '2.0'
    },
    body: JSON.stringify(registerData)
});
```

#### 配置檔案範例

**API 基礎 URL 配置**
```javascript
// config.js
const API_CONFIG = {
    // 舊版配置
    v1: {
        baseUrl: '/api/MemberAccount',
        endpoints: {
            login: '/login',
            register: '/register',
            profile: '/profile'
        }
    },
    // 新版配置
    v2: {
        baseUrl: '/api/member',
        endpoints: {
            auth: {
                login: '/auth/login',
                socialLogin: '/auth/social-login',
                forgotPassword: '/auth/forgot-password',
                resetPassword: '/auth/reset-password'
            },
            registration: {
                register: '/registration/register',
                quickRegister: '/registration/quick-register',
                completeSocialRegistration: '/registration/complete-social-registration'
            },
            verification: {
                verifyCode: '/verification/verify-code',
                verifyPhone: '/verification/verify-phone',
                sendVerificationCode: '/verification/send-verification-code',
                sendPhoneVerification: '/verification/send-phone-verification'
            },
            profile: {
                get: '/profile',
                update: '/profile'
            }
        }
    }
};
```

## API 回應格式 (API Response Format)

### 版本資訊標頭 (Version Information Headers)

所有 API 回應都會包含以下標頭：

```http
X-API-Version: 1.0
X-API-New-Path: /api/member/auth/login  # 僅 v1.0 API 包含
```

### 棄用警告標頭 (Deprecation Warning Headers)

當使用即將棄用的 API 時，回應會包含：

```http
X-API-Deprecated: true
X-API-Deprecation-Date: 2025-12-31
X-API-Sunset-Date: 2026-06-30
X-API-Replacement-Version: 2.0
X-API-Deprecation-Message: 請遷移到 v2.0 API，使用新的結構化路徑。v1.0 將在 2025 年底開始棄用。
```

## 測試驗證 (Testing and Validation)

### API 測試工具

#### 使用 curl 測試

**測試舊版 API**
```bash
curl -X POST "http://localhost:5000/api/MemberAccount/login" \
     -H "Content-Type: application/json" \
     -d '{"loginProvider":"email","providerKey":"test@example.com","password":"password123"}'
```

**測試新版 API**
```bash
curl -X POST "http://localhost:5000/api/member/auth/login" \
     -H "Content-Type: application/json" \
     -H "X-API-Version: 2.0" \
     -d '{"loginProvider":"email","providerKey":"test@example.com","password":"password123"}'
```

#### 使用 Postman 測試

1. 建立兩個環境：`v1.0-API` 和 `v2.0-API`
2. 設定不同的 `baseUrl` 變數
3. 建立對應的請求集合
4. 比較回應結果確保一致性

### 自動化測試腳本

```javascript
// api-compatibility-test.js
const testCases = [
    {
        name: 'Login API',
        v1Path: '/api/MemberAccount/login',
        v2Path: '/api/member/auth/login',
        method: 'POST',
        body: { loginProvider: 'email', providerKey: 'test@example.com', password: 'test123' }
    },
    // ... 其他測試案例
];

async function runCompatibilityTests() {
    for (const testCase of testCases) {
        const v1Response = await fetch(testCase.v1Path, {
            method: testCase.method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(testCase.body)
        });
        
        const v2Response = await fetch(testCase.v2Path, {
            method: testCase.method,
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(testCase.body)
        });
        
        // 比較回應結果
        console.log(`${testCase.name}: ${v1Response.status === v2Response.status ? 'PASS' : 'FAIL'}`);
    }
}
```

## 最佳實踐 (Best Practices)

### 1. 版本管理
- 在請求標頭中明確指定 API 版本
- 監控 API 使用情況，追蹤遷移進度
- 設定告警監控棄用 API 的使用量

### 2. 錯誤處理
- 保持新舊 API 的錯誤回應格式一致
- 提供清晰的錯誤訊息和錯誤碼
- 記錄 API 呼叫錯誤以便除錯

### 3. 效能考量
- 新版 API 採用更好的快取策略
- 減少不必要的資料傳輸
- 優化資料庫查詢效能

### 4. 安全性
- 保持相同的認證和授權機制
- 確保敏感資料的保護
- 定期進行安全性測試

## 常見問題 (FAQ)

### Q: 舊版 API 何時會停止支援？
A: 舊版 API (v1.0) 計劃於 2025-12-31 開始棄用，2026-06-30 完全停止支援。

### Q: 新舊 API 的回應格式是否相同？
A: 是的，為了保持向後相容性，新舊 API 的回應格式完全相同。

### Q: 如何知道我正在使用的是哪個版本的 API？
A: 檢查 HTTP 回應標頭中的 `X-API-Version` 欄位。

### Q: 是否可以同時使用新舊 API？
A: 可以，但建議盡快遷移到新版 API 以獲得更好的維護和支援。

### Q: 新版 API 有哪些優勢？
A: 新版 API 具有更清晰的結構、更好的可維護性、更完善的文檔，以及更好的效能。

## 聯絡資訊 (Contact Information)

如有任何問題或需要協助，請聯絡開發團隊：
- Email: dev-team@eatmap.com
- 內部 Slack: #api-migration
- 文檔更新日期: 2025-01-18