# 餐廳管理員 API 規格文件

這份文件旨在為前端開發者提供關於 EatMap 後端餐廳管理員相關 API 的詳細規格，包括 API 端點、請求/回應格式、權限要求以及 JWT Claim 的約定。

## 1. API 概覽

### 1.1 餐廳申請與審核 API

| 功能             | 路由                               | HTTP 方法 | 權限需求                               | 說明                                     |
| :--------------- | :--------------------------------- | :-------- | :------------------------------------- | :--------------------------------------- |
| 提交申請         | `/api/Restaurants/apply`           | `POST`    | `Authorize` (已登入會員)               | 會員提交成為餐廳經理的申請。             |
| 獲取申請列表     | `/api/Restaurants/applications`    | `GET`     | `Authorize(Roles = "admin,SystemAdmin")` | 系統管理員查看所有或特定狀態的申請。     |
| 審核申請         | `/api/Restaurants/applications/{id}/review` | `PUT`     | `Authorize(Roles = "admin,SystemAdmin")` | 系統管理員批准或拒絕餐廳經理申請。       |

### 1.2 餐廳管理 API

| 功能             | 路由                               | HTTP 方法 | 權限需求                               | 說明                                     |
| :--------------- | :--------------------------------- | :-------- | :------------------------------------- | :--------------------------------------- |
| 獲取我的餐廳     | `/api/Restaurants/MyRestaurants`   | `GET`     | `Authorize(Roles = "restaurantowner")` | 餐廳擁有者獲取自己管理的餐廳資訊。       |
| 切換餐廳可見性   | `/api/Restaurants/{id}/visibility` | `PUT`     | `Authorize(Roles = "admin,SystemAdmin,RestaurantOwner")` | 餐廳擁有者或管理員切換餐廳的上架/下架狀態。 |
| 手動賦予角色     | `/api/AdminMember/assign-role`     | `POST`    | `Authorize(Roles = "admin,SystemAdmin")` | 系統管理員手動為會員賦予角色。           |

## 2. 詳細 API 定義

### 2.1 POST /api/Restaurants/apply (會員提交餐廳經理申請)

*   **功能描述**：已登入的會員可以提交成為餐廳經理的申請。
*   **請求方法**：`POST`
*   **授權**：需要有效的 JWT Bearer Token (已登入會員)。
*   **Request Body**：
    ```json
    {
      "restaurantName": "我的餐廳名稱",
      "address": "餐廳地址",
      "phone": "0912345678"
    }
    ```
    *   `restaurantName` (string, **必填**): 申請的餐廳名稱。
    *   `address` (string, **必填**): 餐廳地址。
    *   `phone` (string, **必填**): 餐廳聯絡電話 (會進行格式驗證，允許特殊符號如空格、連字號 '-'、括號 '()'，長度 6-20 位)。
*   **成功回應 (Status Code: 201 Created)**：
    ```json
    {
      "applicationId": 1,
      "memberId": 101,
      "restaurantName": "我的餐廳名稱",
      "address": "餐廳地址",
      "phone": "0912345678",
      "normalizedPhone": "0912345678",
      "status": "Pending",
      "submittedAt": "2025-07-13T10:00:00Z",
      "reviewedBy": null,
      "reviewedAt": null
    }
    ```
*   **錯誤回應**：
    *   `400 Bad Request`: 請求資料無效 (例如 `phone` 格式不正確)。
        *   範例訊息: `"電話號碼格式無效，請輸入 6-20 位有效電話號碼，允許特殊符號如空格、連字號 '-'、括號 '()'。"`
    *   `401 Unauthorized`: 未提供有效的 JWT Token 或 Token 無效。
    *   `409 Conflict`: 該會員已有待處理的申請。
        *   範例訊息: `"您已有待處理的餐廳經理申請，請勿重複提交。"`
    *   `500 Internal Server Error`: 伺服器內部錯誤。

### 2.2 GET /api/Restaurants/applications (管理員獲取餐廳經理申請列表)

*   **功能描述**：系統管理員可以查看所有或特定狀態的餐廳經理申請。
*   **請求方法**：`GET`
*   **授權**：需要有效的 JWT Bearer Token，且使用者角色必須為 `admin` 或 `SystemAdmin`。
*   **Query Parameters**：
    *   `status` (string, **可選**): 用於篩選申請狀態。可選值包括 `"Pending"` (待處理), `"Approved"` (已批准), `"Rejected"` (已拒絕)。如果未提供，則返回所有狀態的申請。
*   **成功回應 (Status Code: 200 OK)**：
    ```json
    [
      {
        "applicationId": 1,
        "memberId": 101,
        "restaurantName": "我的餐廳名稱",
        "address": "餐廳地址",
        "phone": "0912345678",
        "normalizedPhone": "0912345678",
        "status": "Pending",
        "submittedAt": "2025-07-13T10:00:00Z",
        "reviewedBy": null,
        "reviewedAt": null,
        "member": {
          "memberId": 101,
          "nickname": "申請會員",
          "email": "member@example.com"
          // ... 其他會員資訊
        }
      },
      // ... 更多申請
    ]
    ```
*   **錯誤回應**：
    *   `401 Unauthorized`: 未提供有效的 JWT Token 或 Token 無效。
    *   `403 Forbidden`: 使用者沒有 `admin` 或 `SystemAdmin` 角色權限。
    *   `500 Internal Server Error`: 伺服器內部錯誤。

### 2.3 PUT /api/Restaurants/applications/{id}/review (管理員審核餐廳經理申請)

*   **功能描述**：系統管理員對待處理的餐廳經理申請進行批准或拒絕。
*   **請求方法**：`PUT`
*   **授權**：需要有效的 JWT Bearer Token，且使用者角色必須為 `admin` 或 `SystemAdmin`。
*   **Path Parameters**：
    *   `id` (int, **必填**): 待審核的申請 ID。
*   **Request Body**：
    *   **批准 (Approved)**：
        ```json
        {
          "status": "Approved"
        }
        ```
    *   **拒絕 (Rejected)**：
        ```json
        {
          "status": "Rejected",
          "rejectReason": "資料不完整或不符合要求"
        }
        ```
    *   `status` (string, **必填**): 審核結果，必須是 `"Approved"` 或 `"Rejected"`。
    *   `rejectReason` (string, **可選**): 如果 `status` 為 `"Rejected"`，則此欄位用於說明拒絕原因。
*   **成功回應 (Status Code: 200 OK)**：
    ```json
    {
      "success": true,
      "message": "審核成功。",
      "statusCode": 200
    }
    ```
*   **錯誤回應**：
    *   `400 Bad Request`: 請求資料無效 (例如 `status` 值不正確)，或申請狀態不是 `"Pending"`。
        *   範例訊息: `"只有待處理的申請才能被審核。"`
    *   `401 Unauthorized`: 未提供有效的 JWT Token 或 Token 無效。
    *   `403 Forbidden`: 使用者沒有 `admin` 或 `SystemAdmin` 角色權限。
    *   `404 Not Found`: 申請 ID 不存在。
        *   範例訊息: `"申請不存在。"`
    *   `500 Internal Server Error`: 伺服器內部錯誤。

### 2.4 GET /api/Restaurants/MyRestaurants (餐廳管理員獲取自己的餐廳資訊)

*   **功能描述**：餐廳擁有者獲取自己管理的餐廳資訊。
*   **請求方法**：`GET`
*   **授權**：需要有效的 JWT Bearer Token，且使用者角色必須為 `restaurantowner`。
*   **成功回應 (Status Code: 200 OK)**：
    ```json
    [
      {
        "restaurantId": 1,
        "name": "我的餐廳名稱",
        "address": "餐廳地址",
        "phone": "0912345678",
        "openingHours": "Mon-Fri: 09:00-18:00",
        "averageCost": "$$",
        "star": 4.5,
        "commentCount": 120,
        "categories": ["中式", "火鍋"],
        "imageUrl": "https://example.com/restaurant1.jpg",
        "description": "這是一間很棒的餐廳。",
        "menuItems": [
          {
            "menuItemId": 101,
            "name": "招牌菜",
            "price": "250"
          }
        ],
        "comments": [
          {
            "commentId": 201,
            "userName": "某某會員",
            "avatar": "https://example.com/avatar.jpg",
            "star": 5,
            "title": "超好吃！",
            "content": "食物很美味，服務也很好。",
            "date": "2025-07-13 10:30",
            "good": 10
          }
        ],
        "nearbyRestaurants": []
      }
    ]
    ```
*   **錯誤回應**：
    *   `401 Unauthorized`: 未提供有效的 JWT Token 或 Token 無效。
    *   `403 Forbidden`: 使用者沒有 `restaurantowner` 角色權限。
    *   `404 Not Found`: 該會員沒有管理任何餐廳。
        *   範例訊息: `"You do not manage any restaurants."`
    *   `500 Internal Server Error`: 伺服器內部錯誤。

### 2.5 PUT /api/Restaurants/{id}/visibility (餐廳管理員更新餐廳可見性)

*   **功能描述**：餐廳擁有者或管理員切換餐廳的上架/下架狀態。
*   **請求方法**：`PUT`
*   **授權**：需要有效的 JWT Bearer Token，且使用者角色必須為 `admin`、`SystemAdmin` 或 `RestaurantOwner`。
*   **Path Parameters**：
    *   `id` (int, **必填**): 餐廳 ID。
*   **Query Parameters**：
    *   `isVisible` (boolean, **必填**): `true` 為上架，`false` 為下架。
*   **成功回應 (Status Code: 200 OK)**：
    ```json
    {
      "success": true,
      "message": "餐廳 [餐廳名稱] 已成功上架。",
      "statusCode": 200
    }
    ```
    或
    ```json
    {
      "success": true,
      "message": "餐廳 [餐廳名稱] 已成功下架。",
      "statusCode": 200
    }
    ```
*   **錯誤回應**：
    *   `401 Unauthorized`: 未提供有效的 JWT Token 或 Token 無效。
    *   `403 Forbidden`: 使用者沒有權限修改此餐廳的可見性 (非該餐廳擁有者且非管理員)。
        *   範例訊息: `"您沒有權限修改此餐廳的可見性。"`
    *   `404 Not Found`: 餐廳 ID 不存在。
        *   範例訊息: `"餐廳不存在。"`
    *   `500 Internal Server Error`: 伺服器內部錯誤。

### 2.6 POST /api/AdminMember/assign-role (系統管理員手動賦予會員角色)

*   **功能描述**：系統管理員可以手動為任何會員分配角色，包括將普通會員直接賦予 `RestaurantOwner` 角色（如果沒有經過申請流程）。
*   **請求方法**：`POST`
*   **授權**：需要有效的 JWT Bearer Token，且使用者角色必須為 `admin` 或 `SystemAdmin`。
*   **Request Body**：
    ```json
    {
      "memberId": 101,
      "roleId": 3,
      "effectiveDate": "2025-07-13T00:00:00Z",
      "expireDate": null,
      "status": "Active",
      "note": "手動賦予餐廳擁有者角色"
    }
    ```
    *   `memberId` (int, **必填**): 目標會員的 ID。
    *   `roleId` (int, **必填**): 要賦予的角色 ID。
        *   **重要提示**：前端需要知道 `RestaurantOwner` 角色的 `RoleId`。這通常可以通過另一個 API (例如 `GET /api/Role` 或在前端配置中) 獲取。
    *   `effectiveDate` (string, **可選**, ISO 8601 UTC): 角色生效日期。
    *   `expireDate` (string, **可選**, ISO 8601 UTC): 角色失效日期。
    *   `status` (string, **可選**): 角色狀態，預設為 `"Active"`。
    *   `note` (string, **可選**): 備註。
*   **成功回應 (Status Code: 200 OK)**：
    ```json
    {
      "success": true,
      "message": "已成功賦予會員 [會員暱稱] ([會員ID]) 角色 [角色名稱]",
      "data": {
        "memberId": 101,
        "roleId": 3,
        "effectiveDate": "2025-07-13T00:00:00Z",
        "expireDate": null,
        "status": "Active",
        "note": "手動賦予餐廳擁有者角色"
      }
    }
    ```
*   **錯誤回應**：
    *   `404 Not Found`: `memberId` 或 `roleId` 不存在。
        *   範例訊息: `"會員不存在"` 或 `"角色不存在"`。
    *   `409 Conflict`: 會員已擁有此角色。
        *   範例訊息: `"會員已擁有此角色"`。
    *   `401 Unauthorized`: 未提供有效的 JWT Token 或 Token 無效。
    *   `403 Forbidden`: 使用者沒有 `admin` 或 `SystemAdmin` 角色權限。

## 3. JWT Claim 約定

JWT (JSON Web Token) 中會包含以下重要的 Claim，前端可以解析這些 Claim 來獲取使用者權限和相關資訊：

### 3.1 roles Claim

*   **類型**：`array of string`
*   **說明**：表示使用者擁有的角色列表。例如，如果使用者是系統管理員，則可能包含 `["admin", "SystemAdmin"]`；如果是餐廳擁有者，則可能包含 `["member", "restaurantowner"]`。
*   **範例**：`"roles": ["member", "restaurantowner"]`

### 3.2 restaurantId Claim

*   **類型**：`int` 或 `array of int`
*   **說明**：如果使用者是餐廳擁有者或員工，此 Claim 會包含其管理的餐廳 ID。對於擁有單一餐廳的擁有者，可能是一個單一的 `int` 值；對於管理多個餐廳的擁有者，可能是一個 `array of int`。前端可以根據此 Claim 來判斷使用者是否有權限操作特定餐廳。
*   **範例**：`"restaurantId": 1` 或 `"restaurantId": [1, 5]`

### 3.3 staffRole Claim

*   **類型**：`string` 或 `array of string`
*   **說明**：如果使用者是餐廳員工，此 Claim 會包含其在餐廳中的職位角色 (例如 `"Owner"`, `"Manager"`, `"Staff"`)。這與 `roles` Claim 中的 `restaurantowner` 不同，`staffRole` 更細化了使用者在特定餐廳內的職責。
*   **範例**：`"staffRole": "Owner"`

## 4. 核准後「刷新 Token」流程

當會員的餐廳經理申請被系統管理員批准後，該會員的權限會發生變化 (新增 `restaurantowner` 角色)。為了讓前端能夠立即反映這些新的權限，需要執行 Token 刷新流程。

```mermaid
graph TD
    A[會員登入並獲取舊 Token] --> B{系統管理員批准申請}
    B -- 批准 --> C[後端更新會員角色 (新增 restaurantowner)]
    C --> D[後端發送通知給會員 (可選，例如 WebSocket)]
    D --> E[前端收到通知 (或會員下次操作時發現權限不足)]
    E --> F[前端發起 Token 刷新請求 (例如，重新登入或使用 Refresh Token)]
    F --> G[後端根據更新後的角色生成新 Token]
    G --> H[前端獲取新 Token]
    H --> I[前端使用新 Token 訪問餐廳管理員相關 API]
```

**說明**：

1.  會員最初登入時，其 JWT Token 不包含 `restaurantowner` 角色。
2.  系統管理員批准會員的餐廳經理申請。後端會更新該會員在資料庫中的角色，將 `RestaurantOwner` 角色賦予給該會員，並在 `RestaurantStaff` 表中建立對應的記錄。
3.  後端可以選擇性地向該會員發送通知 (例如通過 WebSocket 或 SignalR)，告知其申請已獲批准。
4.  前端收到通知後，或者在會員嘗試訪問餐廳管理員相關功能時發現權限不足時，應觸發 Token 刷新機制。
5.  Token 刷新機制通常涉及重新發送登入請求 (如果沒有 Refresh Token 機制)，或者使用 Refresh Token 來獲取新的 Access Token。新的 Access Token 將包含更新後的 `roles` Claim (即 `restaurantowner`)。
6.  前端使用新的 Token 訪問餐廳管理員後台的 API，即可正常操作。

## 5. WebSocket / SignalR 通知格式 (如有)

目前，後端在餐廳經理申請被審核時，會向相關會員和管理員發送內部通知 (儲存到 `Notifications` 表中)。如果未來需要實時通知前端，可以考慮使用 WebSocket 或 SignalR。屆時，通知的格式可能如下：

*   **事件類型**：`RestaurantApplicationReviewed`
*   **數據格式**：
    ```json
    {
      "notificationType": "RestaurantApplyResult",
      "title": "餐廳經理申請結果",
      "content": "您的餐廳經理申請已獲批准！餐廳名稱：[餐廳名稱]，聯絡電話：[聯絡電話]。",
      "applicationId": 123,
      "status": "Approved" // 或 "Rejected"
    }
    ```
    或
    ```json
    {
      "notificationType": "NewRestaurantApplication",
      "title": "新的餐廳經理申請",
      "content": "會員 [會員ID] 提交了新的餐廳經理申請：[餐廳名稱] (電話: [電話號碼])。",
      "applicationId": 456
    }
    ```

**注意**：這部分目前僅為概念性說明，實際的 WebSocket/SignalR 實現和通知格式會根據後續需求進行開發和定義。
