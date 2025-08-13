## Google 認證 API (GoogleAuthController)

### 44. Google 登入/註冊
*   **路徑:** `/api/auth/google`
*   **HTTP 方法:** `POST`
*   **授權:** `AllowAnonymous` (無需登入)
*   **功能描述:** 處理 Google 帳號登入或註冊。如果用戶已存在，則直接登入；如果是新用戶，則會建立一個臨時會員帳號，並引導完成手機驗證。
*   **請求 Body (`application/json`):**
    ```json
    {
      "code": "your_google_authorization_code" // 從 Google OAuth 流程獲取的授權碼
    }
    ```
*   **成功回應範例 (Status: 200 OK - 現有用戶，已驗證):**
    ```json
    {
      "success": true,
      "message": "Login successful.",
      "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." // JWT Token
      }
    }
    ```
*   **成功回應範例 (Status: 200 OK - 現有用戶，需要手機驗證):**
    ```json
    {
      "success": true,
      "message": "Google account linked, please verify phone number to complete registration.",
      "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." // JWT Token
      }
    }
    ```
*   **成功回應範例 (Status: 200 OK - 新用戶，需要手機驗證):**
    ```json
    {
      "success": true,
      "message": "Google account recognized, please provide a phone number to complete registration.",
      "data": {
        "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." // JWT Token
      }
    }
    ```
*   **錯誤回應範例 (Status: 400 Bad Request - 缺少授權碼):**
    ```json
    {
      "success": false,
      "message": "Authorization code is missing."
    }
    ```
*   **錯誤回應範例 (Status: 400 Bad Request - 無效的 Google Token):**
    ```json
    {
      "success": false,
      "message": "Invalid Google token."
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "success": false,
      "message": "An unexpected error occurred.",
      "error": "..."
    }
    ```