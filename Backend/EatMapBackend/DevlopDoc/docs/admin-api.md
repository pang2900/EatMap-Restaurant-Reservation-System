
### 46. 測試資料庫連線
*   **路徑:** `/api/Test/database-connection`
*   **HTTP 方法:** `GET`
*   **授權:** `AllowAnonymous`
*   **功能描述:** 測試後端應用程式與資料庫的連線狀態，並返回資料庫名稱和餐廳數量。
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "success": true,
      "message": "資料庫連線成功！",
      "restaurantCount": 10,
      "databaseName": "EatMapV2",
      "serverName": "localhost"
    }
    ```
*   **錯誤回應範例 (Status: 400 Bad Request - 無法連接到資料庫):**
    ```json
    {
      "success": false,
      "message": "無法連接到資料庫"
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "success": false,
      "message": "資料庫連線測試失敗",
      "error": "..."
    }
    ```

### 47. 獲取資料庫所有資料表
*   **路徑:** `/api/Test/tables`
*   **HTTP 方法:** `GET`
*   **授權:** `AllowAnonymous`
*   **功能描述:** 獲取資料庫中所有資料表的名稱列表。
*   **成功回應範例 (Status: 200 OK):**
    ```json
    {
      "success": true,
      "tables": [
        "Restaurants",
        "Members",
        "Reservations"
      ]
    }
    ```
*   **錯誤回應範例 (Status: 500 Internal Server Error):**
    ```json
    {
      "success": false,
      "message": "無法取得資料表清單",
      "error": "..."
    }
    ```
