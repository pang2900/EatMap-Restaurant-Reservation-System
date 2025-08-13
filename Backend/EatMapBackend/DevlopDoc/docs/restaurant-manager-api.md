### 2. 獲取餐廳的預約列表
*   **路徑:** `/api/restaurant/reservations`
*   **HTTP 方法:** `GET`
*   **授權:** 需要 JWT Bearer Token (角色: `RestaurantManager`)
*   **功能描述:** 獲取餐廳的預約列表，可根據日期範圍和狀態進行篩選，並支援分頁。
*   **查詢參數:**
    *   `startDate` (DateTime, 選填): 開始日期，格式 `YYYY-MM-DD`。
    *   `endDate` (DateTime, 選填): 結束日期，格式 `YYYY-MM-DD`。
    *   `status` (int, 選填): 預約狀態 (例如：0: Pending, 1: Confirmed, 2: Cancelled, 3: Completed)。
    *   `page` (int, 選填): 頁碼，預設 `1`。
    *   `pageSize` (int, 選填): 每頁大小，預設 `20`。
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "reservations": [
        {
          "id": 1,
          "memberId": 101,
          "memberName": "王小明",
          "memberPhone": "0912345678",
          "reservationTime": "2025-07-26T18:00:00",
          "partySize": 4,
          "status": 0, // Pending
          "specialRequests": "靠窗",
          "createdAt": "2025-07-20T10:00:00Z",
          "updatedAt": "2025-07-20T10:00:00Z",
          "cancelReason": null,
          "cancelledAt": null,
          "hasPayment": true
        }
      ],
      "pagination": {
        "totalCount": 1,
        "pageSize": 20,
        "currentPage": 1,
        "totalPages": 1
      }
    }
    ```
*   **錯誤回應範例 (Status: 401 Unauthorized - 無效令牌):**
    ```json
    {
      "message": "無效的用戶令牌"
    }
    ```
*   **錯誤回應範例 (Status: 403 Forbidden - 無權限):**
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
      "title": "Forbidden",
      "status": 403,
      "traceId": "..."
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "message": "獲取預約列表時發生錯誤",
      "details": "..."
    }
    ```

### 3. 獲取特定預約的詳細資訊
*   **路徑:** `/api/restaurant/reservations/{id}`
*   **HTTP 方法:** `GET`
*   **授權:** 需要 JWT Bearer Token (角色: `RestaurantManager`)
*   **功能描述:** 獲取指定預約 ID 的詳細資訊。只有該餐廳的管理者才能查詢。
*   **路徑參數:**
    *   `id` (int, 必填): 預約的唯一識別碼。
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "id": 1,
      "memberId": 101,
      "memberName": "王小明",
      "memberPhone": "0912345678",
      "reservationTime": "2025-07-26T18:00:00",
      "partySize": 4,
      "status": 0, // Pending
      "specialRequests": "靠窗",
      "createdAt": "2025-07-20T10:00:00Z",
      "updatedAt": "2025-07-20T10:00:00Z",
      "cancelReason": null,
      "cancelledAt": null,
      "payments": [
        {
          "id": 1,
          "transactionId": "EM123456789",
          "amount": 100.00,
          "status": 1, // Paid
          "type": 0, // Deposit
          "createdAt": "2025-07-20T09:00:00Z",
          "updatedAt": "2025-07-20T09:05:00Z"
        }
      ],
      "notifications": [
        {
          "id": 1,
          "message": "您的預約已確認",
          "type": "ReservationConfirmed",
          "status": "Sent",
          "createdAt": "2025-07-20T10:01:00Z",
          "sentAt": "2025-07-20T10:01:05Z"
        }
      ]
    }
    ```
*   **錯誤回應範例 (Status: 401 Unauthorized - 無效令牌):**
    ```json
    {
      "message": "無效的用戶令牌"
    }
    ```
*   **錯誤回應範例 (Status: 403 Forbidden - 無權限):**
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
      "title": "Forbidden",
      "status": 403,
      "traceId": "..."
    }
    ```
*   **錯誤回應範例 (Status: 404 Not Found - 找不到預約):**
    ```json
    {
      "message": "找不到指定的預約"
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "message": "獲取預約詳情時發生錯誤",
      "details": "..."
    }
    ```

### 4. 獲取餐廳特定日期的預約統計
*   **路徑:** `/api/restaurant/reservations/stats/daily`
*   **HTTP 方法:** `GET`
*   **授權:** 需要 JWT Bearer Token (角色: `RestaurantManager`)
*   **功能描述:** 獲取指定餐廳在特定日期下的預約統計資訊，例如總預約數、總人數、已確認預約數等。
*   **查詢參數:**
    *   `date` (DateTime, 必填): 查詢的日期，格式 `YYYY-MM-DD`。
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "totalReservations": 10,
      "totalGuests": 40,
      "pendingReservations": 2,
      "confirmedReservations": 8,
      "cancelledReservations": 0,
      "completedReservations": 0
    }
    ```
*   **錯誤回應範例 (Status: 401 Unauthorized - 無效令牌):**
    ```json
    {
      "message": "無效的用戶令牌"
    }
    ```
*   **錯誤回應範例 (Status: 403 Forbidden - 無權限):**
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
      "title": "Forbidden",
      "status": 403,
      "traceId": "..."
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "message": "獲取預約統計時發生錯誤",
      "details": "..."
    }
    ```

### 5. 更新預約狀態
*   **路徑:** `/api/restaurant/reservations/{id}/status`
*   **HTTP 方法:** `PATCH`
*   **授權:** 需要 JWT Bearer Token (角色: `RestaurantManager`)
*   **功能描述:** 更新指定預約的狀態，例如從「待確認」更新為「已確認」或「已取消」。
*   **路徑參數:**
    *   `id` (int, 必填): 預約的唯一識別碼。
*   **請求 Body (`application/json`):**
    ```json
    {
      "status": 1, // 新的預約狀態 (例如：0: Pending, 1: Confirmed, 2: Cancelled, 3: Completed)
      "cancelReason": "顧客要求取消" // 取消原因 (僅當狀態為取消時需要)
    }
    ```
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "success": true,
      "message": "預約狀態已更新為 Confirmed",
      "reservation": {
        "id": 1,
        "status": 1,
        "updatedAt": "2025-07-20T11:00:00Z"
      }
    }
    ```
*   **錯誤回應範例 (Status: 401 Unauthorized - 無效令牌):**
    ```json
    {
      "message": "無效的用戶令牌"
    }
    ```
*   **錯誤回應範例 (Status: 403 Forbidden - 無權限):**
    ```json
    {
      "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
      "title": "Forbidden",
      "status": 403,
      "traceId": "..."
    }
    ```
*   **錯誤回應範例 (Status: 404 Not Found - 找不到預約):**
    ```json
    {
      "message": "找不到指定的預約"
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "message": "更新預約狀態時發生錯誤",
      "details": "..."
    }
    ```