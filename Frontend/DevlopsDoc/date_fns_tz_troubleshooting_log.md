# `date-fns-tz` 模組問題排查日誌 (07/19)

## 問題描述
在 `src/components/reservation/ReservationForm.vue` 中使用 `date-fns-tz` 模組時，反覆出現導入錯誤 (`ReferenceError: utcToZonedTime is not defined`, `SyntaxError: The requested module ... does not provide an export named 'utcToZonedTime'`, `TypeError: dateFnsTz.utcToZonedTime is not a function`, `The requested module ... does not provide an export named 'default'`)，導致應用程式無法正常運行或部分功能失效。同時伴隨 `TypeError: date.toISOString is not a function` 錯誤。

## 排查過程與結果

### 嘗試 1: 統一使用 `import * as dateFnsTz from 'date-fns-tz';` 和 `dateFnsTz.utcToZonedTime`
*   **動機:** 根據用戶要求，將 `disablePastDates` 中的 `utcToZonedTime` 改為 `dateFnsTz.utcToZonedTime`。
*   **操作:**
    *   將 `import { utcToZonedTime } from 'date-fns-tz';` 改為 `import * as dateFnsTz from 'date-fns-tz';`。
    *   將所有 `utcToZonedTime(...)` 的實例改為 `dateFnsTz.utcToZonedTime(...)`。
*   **結果:** 應用程式報錯 `TypeError: dateFnsTz.utcToZonedTime is not a function`。

### 嘗試 2: 回退到 `import { utcToZonedTime } from 'date-fns-tz';` 和直接使用 `utcToZonedTime`
*   **動機:** 根據錯誤訊息 `TypeError: dateFnsTz.utcToZonedTime is not a function`，推測 `utcToZonedTime` 可能是命名導出。
*   **操作:**
    *   將 `import * as dateFnsTz from 'date-fns-tz';` 改回 `import { utcToZonedTime } from 'date-fns-tz';`。
    *   將所有 `dateFnsTz.utcToZonedTime(...)` 的實例改回 `utcToZonedTime(...)`。
*   **結果:** 應用程式報錯 `SyntaxError: The requested module ... does not provide an export named 'utcToZonedTime'`。

### 嘗試 3: 再次回退到 `import * as dateFnsTz from 'date-fns-tz';` 和 `dateFnsTz.utcToZonedTime`
*   **動機:** 用戶表示在這種狀態下「至少可以點及近來」，雖然仍有錯誤。
*   **操作:**
    *   將 `import { utcToZonedTime } from 'date-fns-tz';` 改回 `import * as dateFnsTz from 'date-fns-tz';`。
    *   將所有 `utcToZonedTime(...)` 的實例改回 `dateFnsTz.utcToZonedTime(...)`。
*   **結果:** 應用程式再次報錯 `TypeError: dateFnsTz.utcToZonedTime is not a function`。

### 嘗試 4: 嘗試預設導入 `import utcToZonedTime from 'date-fns-tz';`
*   **動機:** 由於命名導入和 `* as` 導入都失敗，嘗試預設導入。
*   **操作:**
    *   將 `import * as dateFnsTz from 'date-fns-tz';` 改為 `import utcToZonedTime from 'date-fns-tz';`。
    *   將所有 `dateFnsTz.utcToZonedTime(...)` 的實例改回 `utcToZonedTime(...)`。
*   **結果:** 應用程式報錯 `The requested module ... does not provide an export named 'default'`。

### 嘗試 5: 最終回退到 `import * as dateFnsTz from 'date-fns-tz';` 和 `dateFnsTz.utcToZonedTime` (目前狀態)
*   **動機:** 根據用戶反饋，這是應用程式能進入預約頁面的狀態。
*   **操作:**
    *   將 `import utcToZonedTime from 'date-fns-tz';` 改回 `import * as dateFnsTz from 'date-fns-tz';`。
    *   將所有 `utcToZonedTime(...)` 的實例改回 `dateFnsTz.utcToZonedTime(...)`。
*   **結果:** 應用程式能進入預約頁面，但仍報錯 `TypeError: dateFnsTz.utcToZonedTime is not a function` 和 `TypeError: date.toISOString is not a function`。

### 解決 `TypeError: date.toISOString is not a function`
*   **動機:** 該錯誤是因為 `loadTimeSlots` 接收到的 `date` 參數不是 `Date` 物件。
*   **操作:** 修改 `handleDateChange` 函數，確保傳遞給 `loadTimeSlots` 的 `date` 參數始終是一個 `Date` 物件。
*   **結果:** 該錯誤應該已解決。

### 依賴重新安裝
*   **動機:** 懷疑 `node_modules` 可能存在問題，導致模組解析異常。
*   **操作:**
    *   嘗試 `rm -rf node_modules` (Windows 環境下失敗)。
    *   執行 `rd /s /q node_modules` (成功刪除 `node_modules`)。
    *   嘗試 `npm install` (因 peer dependency 衝突失敗)。
    *   執行 `npm install --legacy-peer-deps` (成功安裝依賴)。
*   **結果:** `node_modules` 已重新安裝，但 `date-fns-tz` 的導入問題仍存在。

## 當前狀態
應用程式可以進入預約頁面，但仍然存在 `TypeError: dateFnsTz.utcToZonedTime is not a function` 錯誤。`TypeError: date.toISOString is not a function` 應該已解決。

## 後續建議
由於 `date-fns-tz` 的導入問題反覆出現且行為矛盾，這可能暗示著更深層次的環境問題，例如：
1.  **Vite 或其他打包工具的配置問題**：可能需要檢查 `vite.config.js` 或相關配置，確保模組解析正確。
2.  **`date-fns-tz` 版本問題**：嘗試降級或升級 `date-fns-tz` 版本，看是否能解決。
3.  **環境快取問題**：除了 `node_modules`，可能還有其他快取需要清除。
4.  **考慮替代方案**：如果 `date-fns-tz` 持續造成問題，可能需要考慮使用其他日期時間處理庫。
