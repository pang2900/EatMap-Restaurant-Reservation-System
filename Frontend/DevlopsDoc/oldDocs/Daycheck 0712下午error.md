# 2025年7月12日下午錯誤報告

## 1. 問題描述

### 1.1 `/api/Restaurants/Categories` 返回 400 Bad Request

*   **錯誤訊息:** `Failed to load resource: the server responded with a status of 400 (Bad Request)`
*   **發生位置:** 前端 `src/components/PopularRestaurantComponent.vue` 在 `onMounted` 鉤子中呼叫 `/api/Restaurants/Categories` API 時發生。
*   **影響:** 導致前端無法正確獲取餐廳類別資料。

### 1.2 `TypeError: array is not iterable`

*   **錯誤訊息:** `Uncaught (in promise) TypeError: array is not iterable at shuffleArray (PopularRestaurantComponent.vue:45:22)`
*   **發生位置:** 前端 `src/components/PopularRestaurantComponent.vue` 中的 `shuffleArray` 函式。
*   **原因:** 由於 `/api/Restaurants/Categories` API 返回 400 錯誤，導致 `await Categories.json()` 返回的資料不是預期的陣列格式（例如可能是一個錯誤物件或空值），進而使得 `shuffleArray` 函式在嘗試遍歷非陣列資料時拋出此錯誤。這是第一個問題的連帶影響。

## 2. 問題分析

*   **根本原因:** 後端 `/api/Restaurants/Categories` API 返回 400 Bad Request。這通常表示前端發送的請求格式不符合後端預期，或者後端在處理該請求時遇到了資料驗證失敗等問題。
*   **前端處理不足:** 原始前端程式碼在呼叫 API 時缺乏足夠的錯誤處理機制，導致當 API 返回非 2xx 狀態碼時，程式碼無法優雅地處理，進而引發 `TypeError`。

## 3. 已採取的解決方案 (前端部分)

為了避免前端頁面崩潰，已對 `src/components/PopularRestaurantComponent.vue` 進行了修改，加入了錯誤處理邏輯：

*   使用 `try...catch` 區塊捕獲 API 呼叫可能發生的錯誤。
*   檢查 `fetch` 回應的 `response.ok` 屬性，如果為 `false`，則記錄錯誤訊息並將 `categories.value` 設為 `['全部']`，`restaurantsList.value` 設為空陣列，確保程式碼能夠繼續執行。

## 4. 待解決問題 (後端部分)

*   **後端團隊需要檢查 `/api/Restaurants/Categories` API 的實現。**
    *   確認該 API 是否有任何特定的請求參數或格式要求。
    *   檢查後端日誌，了解返回 400 Bad Request 的具體原因（例如資料驗證失敗、缺少必要資料等）。
    *   確保該 API 在沒有任何請求參數的情況下也能正常返回餐廳類別列表。

## 5. 建議

*   後端團隊應優先排查 `/api/Restaurants/Categories` 的 400 錯誤。
*   前端在未來開發中，應持續加強 API 呼叫的錯誤處理和資料驗證，提升應用程式的健壯性。
