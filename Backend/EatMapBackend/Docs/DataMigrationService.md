# 資料遷移服務 (DataMigrationService)

## 概述

`DataMigrationService` 是為了將現有的 `ReserveDate` 和 `ReserveTime` 資料複製到新的 `ReservationDate` 和 `ReservationTime` 欄位而建立的服務。這個服務提供了安全、可靠的資料遷移功能，包含完整的錯誤處理和驗證機制。

## 功能特色

- **批次處理**: 以批次方式處理大量資料，避免記憶體溢出
- **資料驗證**: 驗證原始資料的有效性，確保遷移品質
- **錯誤處理**: 完整的錯誤處理和記錄機制
- **進度追蹤**: 提供詳細的遷移進度和結果報告
- **資料完整性檢查**: 遷移後驗證資料的一致性和完整性

## API 端點

### 1. 取得待遷移記錄數量
```
GET /api/DataMigration/pending-count
```

**回應範例:**
```json
{
  "pendingCount": 150
}
```

### 2. 執行資料遷移
```
POST /api/DataMigration/migrate-reservation-datetime
```

**回應範例:**
```json
{
  "success": true,
  "message": "成功遷移 150 筆資料",
  "processedCount": 150,
  "successCount": 150,
  "errorCount": 0,
  "completedAt": "2024-01-15T10:30:00Z",
  "errors": []
}
```

### 3. 驗證遷移結果
```
GET /api/DataMigration/validate-migration
```

**回應範例:**
```json
{
  "isValid": true,
  "summary": "總記錄數：500，已遷移：500，未遷移：0，不一致：0",
  "totalRecords": 500,
  "migratedRecords": 500,
  "unmigratedRecords": 0,
  "inconsistentRecords": 0,
  "validationErrors": []
}
```

### 4. 取得遷移狀態摘要
```
GET /api/DataMigration/status
```

**回應範例:**
```json
{
  "pendingMigrationCount": 0,
  "migrationComplete": true,
  "validationSummary": "總記錄數：500，已遷移：500，未遷移：0，不一致：0",
  "isDataConsistent": true,
  "lastChecked": "2024-01-15T10:35:00Z"
}
```

## 使用方式

### 1. 透過 API 使用

```bash
# 1. 檢查待遷移記錄數量
curl -X GET "https://your-api-url/api/DataMigration/pending-count" \
     -H "Authorization: Bearer YOUR_JWT_TOKEN"

# 2. 執行資料遷移
curl -X POST "https://your-api-url/api/DataMigration/migrate-reservation-datetime" \
     -H "Authorization: Bearer YOUR_JWT_TOKEN"

# 3. 驗證遷移結果
curl -X GET "https://your-api-url/api/DataMigration/validate-migration" \
     -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

### 2. 透過程式碼使用

```csharp
// 注入服務
public class YourController : ControllerBase
{
    private readonly IDataMigrationService _migrationService;
    
    public YourController(IDataMigrationService migrationService)
    {
        _migrationService = migrationService;
    }
    
    public async Task<IActionResult> MigrateData()
    {
        // 檢查待遷移數量
        var pendingCount = await _migrationService.GetPendingMigrationCount();
        
        if (pendingCount > 0)
        {
            // 執行遷移
            var result = await _migrationService.MigrateReservationDateTimeFields();
            
            if (result.Success)
            {
                // 驗證結果
                var validation = await _migrationService.ValidateMigration();
                return Ok(validation);
            }
        }
        
        return Ok("沒有需要遷移的資料");
    }
}
```

## 遷移流程

### 建議的執行順序

1. **檢查待遷移數量**
   ```
   GET /api/DataMigration/pending-count
   ```

2. **執行資料遷移**
   ```
   POST /api/DataMigration/migrate-reservation-datetime
   ```

3. **驗證遷移結果**
   ```
   GET /api/DataMigration/validate-migration
   ```

4. **檢查最終狀態**
   ```
   GET /api/DataMigration/status
   ```

### 安全考量

- **授權要求**: 所有 API 端點都需要有效的 JWT Token
- **批次處理**: 服務會自動將大量資料分批處理，避免系統負載過高
- **事務處理**: 使用資料庫事務確保資料一致性
- **錯誤隔離**: 單筆資料錯誤不會影響整體遷移進程

## 錯誤處理

### 常見錯誤類型

1. **資料驗證錯誤**
   - 無效的日期或時間格式
   - 超出合理範圍的日期

2. **資料庫連接錯誤**
   - 連接逾時
   - 權限不足

3. **資料一致性錯誤**
   - 新舊欄位資料不一致
   - 遺失的必要欄位

### 錯誤回應格式

```json
{
  "success": false,
  "message": "遷移完成，成功 145 筆，失敗 5 筆",
  "processedCount": 150,
  "successCount": 145,
  "errorCount": 5,
  "errors": [
    "預約 ID 123 的原始日期時間資料無效",
    "遷移預約 ID 456 時發生錯誤：資料庫連接逾時"
  ]
}
```

## 效能考量

- **批次大小**: 預設每批處理 100 筆記錄
- **記憶體使用**: 採用串流處理，避免載入大量資料到記憶體
- **資料庫負載**: 使用適當的索引和查詢優化
- **日誌記錄**: 提供詳細的執行日誌，便於監控和除錯

## 監控和日誌

服務會記錄以下資訊：

- 遷移開始和結束時間
- 處理的記錄數量
- 成功和失敗的統計
- 詳細的錯誤訊息
- 效能指標

日誌等級：
- `Information`: 一般執行資訊
- `Warning`: 資料驗證警告
- `Error`: 遷移錯誤
- `Debug`: 詳細的除錯資訊

## 測試

### 單元測試

```bash
dotnet test --filter "DataMigrationServiceTests"
```

### 整合測試

可以使用 `DataMigrationIntegrationTest` 類別進行完整的整合測試：

```csharp
await DataMigrationIntegrationTest.TestDataMigrationService();
```

## 部署注意事項

1. **備份資料**: 執行遷移前務必備份資料庫
2. **測試環境**: 先在測試環境驗證遷移流程
3. **維護視窗**: 建議在低流量時段執行遷移
4. **回滾計畫**: 準備資料回滾方案以防萬一

## 常見問題

### Q: 遷移會影響現有功能嗎？
A: 不會。遷移只是複製資料到新欄位，不會修改或刪除現有資料。

### Q: 遷移失敗了怎麼辦？
A: 服務會記錄詳細的錯誤資訊，可以根據錯誤訊息修正問題後重新執行。

### Q: 可以重複執行遷移嗎？
A: 可以。服務會自動跳過已經遷移的資料。

### Q: 遷移需要多長時間？
A: 取決於資料量，通常每秒可以處理數百筆記錄。

## 聯絡資訊

如有問題或需要協助，請聯絡開發團隊。