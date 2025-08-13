### 6. 獲取 MapTiler API 金鑰
*   **路徑:** `/api/customer/maptiler/key`
*   **HTTP 方法:** `GET`
*   **授權:** `AllowAnonymous` (無需登入)
*   **功能描述:** 獲取用於 MapTiler 地圖服務的 API 金鑰。
*   **參數:** 無
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "success": true,
      "message": "成功取得 MapTiler API 金鑰",
      "data": {
        "apiKey": "your_maptiler_api_key"
      }
    }
    ```
*   **錯誤回應範例 (Status: 404 Not Found - API 金鑰未設定):**
    ```json
    {
      "success": false,
      "message": "API 金鑰未設定",
      "data": null,
      "errors": null
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "success": false,
      "message": "伺服器內部錯誤",
      "data": null,
      "errors": null
    }
    ```