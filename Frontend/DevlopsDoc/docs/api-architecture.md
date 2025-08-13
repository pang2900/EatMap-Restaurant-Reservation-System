# API Architecture (API 架構)

本文件概述了 EatMap 後端 API 的整體架構設計原則、通用規範以及各模組的高層次概覽。

## 1. 設計原則

EatMap 後端 API 遵循 RESTful 設計原則，旨在提供清晰、一致且易於理解的介面。

*   **資源導向 (Resource-Oriented):** API 設計圍繞資源 (如 `Restaurants`, `Members`, `Reservations`) 進行，每個資源都有唯一的 URI。
*   **無狀態 (Stateless):** 每個請求都包含處理該請求所需的所有資訊，伺服器不會儲存客戶端的會話狀態。
*   **統一介面 (Uniform Interface):** 使用標準的 HTTP 方法 (GET, POST, PUT, DELETE, PATCH) 來執行對資源的操作。
*   **可分層系統 (Layered System):** 系統由多個層次組成，每個層次只與其直接相鄰的層次互動，提高了可擴展性和可維護性。

## 2. API 版本控制

目前 API 版本控制主要透過路徑前綴實現。

*   **`/api`:** 作為主要 API 的基礎路徑。
*   **`/api/v2`:** 曾用於特定模組的第二版 API (例如 `api/customer/restaurants`)，但目前已統一調整為 `/api`，以簡化路徑結構。未來若有大規模不相容的變更，可考慮重新引入版本號。

## 3. 通用回應結構

所有 API 回應均採用統一的 JSON 格式，以提供一致的結果處理體驗。

```json
{
  "success": true, // 布林值，表示請求是否成功
  "message": "操作結果訊息", // 字串，提供操作的簡要說明
  "data": {},      // 實際回傳的資料，成功時為物件或陣列，失敗時可能為 null
  "errors": null   // 錯誤訊息，僅在失敗時可能存在，通常為陣列或物件
}
```

*   **成功回應 (HTTP Status 200 OK, 201 Created, 204 No Content 等):**
    *   `success` 為 `true`。
    *   `message` 提供成功訊息。
    *   `data` 包含請求的實際結果。
*   **錯誤回應 (HTTP Status 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found, 409 Conflict, 500 Internal Server Error 等):**
    *   `success` 為 `false`。
    *   `message` 提供錯誤的簡要說明。
    *   `data` 通常為 `null` 或包含額外的錯誤細節。
    *   `errors` 可能包含更詳細的驗證錯誤列表。

## 4. 身份驗證與授權

EatMap API 採用 JWT (JSON Web Token) Bearer Token 進行身份驗證和授權。

*   **身份驗證 (Authentication):**
    *   用戶登入成功後，後端會生成一個 JWT Token 並返回給客戶端。
    *   客戶端在後續的每個受保護請求中，需在 HTTP `Authorization` Header 中包含此 Token：`Authorization: Bearer <Your_JWT_Token>`。
*   **授權 (Authorization):**
    *   API 端點透過 `[Authorize]` 屬性進行保護。
    *   `[Authorize(Roles = "RoleName")]` 用於限制只有特定角色的用戶才能存取該端點。
    *   `[AllowAnonymous]` 允許未經身份驗證的請求存取。
    *   **角色定義:**
        *   `Customer` (顧客): 匿名用戶，或僅註冊但未完成驗證的臨時會員。
        *   `Member` (會員): 已完成註冊和驗證的普通會員。
        *   `RestaurantOwner` (餐廳擁有者): 擁有並管理特定餐廳的用戶。
        *   `RestaurantStaff` (餐廳員工): 餐廳擁有者授權的員工。
        *   `Admin` (管理員): 後台管理員，擁有部分管理權限。
        *   `SystemAdmin` (系統管理員): 最高權限的管理員，擁有所有管理權限。

## 5. 模組概覽

後端 API 根據功能劃分為不同的控制器模組：

*   **Customer (顧客相關):**
    *   `CustomerRestaurantController`: 提供餐廳列表、詳細資訊、分類和可用時段查詢。
    *   `CustomerCommentsController`: 提供餐廳評論查詢。
    *   `MapTilerController`: 提供 MapTiler API 金鑰。
*   **Member (會員相關):**
    *   `UnifiedReservationController`: 處理統一預約流程，包括建立預約、查詢會員預約、預約詳情和取消預約。
    *   `MemberAuthController`: 處理會員登入、社群登入、忘記密碼和重設密碼。
    *   `MemberRegistrationController`: 處理會員註冊、快速註冊和社群註冊完成。
    *   `MemberVerificationController`: 處理手機/Email 驗證碼的發送和驗證。
    *   `MemberCenterController`: 提供會員個人資料查詢和修改、會員預約和評論列表查詢。
    *   `PaymentController`: 處理綠界金流的付款訂單建立和重定向。
    *   `PaymentWebhookController`: 接收綠界金流的回調通知。
    *   `PointController`: 提供會員積分歷史查詢和積分兌換。
    *   `GoogleAuthController`: 處理 Google 登入/註冊的 OAuth 流程。
*   **Restaurant Manager (餐廳業者相關):**
    *   `RestaurantManagerReservationController`: 提供餐廳管理者查詢餐廳可用時段。
    *   `RestaurantReservationController`: 提供餐廳管理者查詢和管理餐廳預約、獲取預約統計、更新預約狀態。
    *   `RestaurantApplicationController`: 提供會員提交餐廳經理申請。
*   **Admin (管理員相關):**
    *   `AdminCommentsController`: 提供管理員查詢和刪除評論。
    *   `AdminMemberController`: 提供管理員賦予角色、管理會員申訴、管理黑名單、查詢會員列表。
    *   `AdminNotificationController`: 提供管理員發送推播通知。
    *   `AdminPointController`: 提供管理員手動調整會員積分、查詢積分排名。
    *   `AdminReservationController`: 提供管理員查詢和管理所有預約、獲取系統預約統計、更新預約狀態。
    *   `AdminRestaurantApplicationController`: 提供管理員審核餐廳經理申請。
    *   `AdminRestaurantController`: 提供管理員查詢、新增、更新、刪除餐廳和切換餐廳可見性。
    *   `AdminRoleController`: 提供管理員創建、更新、刪除角色和分配/移除會員角色。
    *   `DataMigrationController`: 提供資料遷移相關的 API。
    *   `ErrorTestController`: 提供測試不同錯誤類型和成功回應的端點。
    *   `RoleController`: 提供查詢所有角色和會員角色的 API。

## 6. 安全考量

*   **HTTPS:** 所有 API 請求都應透過 HTTPS 進行，以確保資料傳輸的安全性。
*   **輸入驗證:** 所有接收到的輸入都會進行嚴格的驗證，以防止惡意輸入和常見的 Web 漏洞。
*   **錯誤處理:** 統一的錯誤回應格式，提供清晰的錯誤訊息，但不暴露敏感的內部實現細節。
*   **日誌記錄:** 關鍵操作和錯誤都會被記錄，以便於監控、調試和安全審計。
