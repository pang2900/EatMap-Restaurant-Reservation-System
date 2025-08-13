# EatMapBackend 文件歸檔規則（已完成調整）

## 目標
統一專案內部技術文件歸檔，提升維護效率，避免重複與遺漏。

---

## 文件分類原則

### 1. API 文件
- 說明 API 架構、路徑、流程、測試、各模組 API（如 admin、member、customer、restaurant-manager 等）。
- 統一歸檔於 `Docs/` 目錄。
- 範例：
  - API_路徑結構實作總結.md
  - API_路徑對照表.md
  - API_測試指南.http
  - admin-api.md、member-api.md、customer-api.md、restaurant-manager-api.md

### 2. 功能說明文件
- 說明各模組（會員、餐廳、評論、預約等）功能、設計理念、流程、需求。
- 歸檔於 `Docs/Features/` 子目錄。
- 範例：
  - 產品功能敘述.md
  - 會員功能design.md
  - 餐廳功能說明文件.txt
  - 評論說明文件.txt

### 3. CodeFirst/資料庫文件
- 關於資料庫 schema、migration、同步、SQL 範例等。
- 歸檔於 `Docs/Database/` 子目錄。
- 範例：
  - DatabaseMigrationGuide.md
  - TeamDatabaseSyncGuide.md
  - 各種 *.sql 檔案

### 4. 歷史/舊文件
- 歸檔於 `Docs/Archive/` 子目錄，僅供查閱。

---

## 目錄結構（調整後）

```
Docs/
├── README.md                           # 本文件
├── API_路徑結構實作總結.md
├── API_路徑對照表.md
├── API_測試指南.http
├── admin-api.md
├── member-api.md
├── customer-api.md
├── restaurant-manager-api.md
├── api-architecture.md
├── api-process-flow.md
├── Features/                           # 功能說明文件
│   ├── README.md
│   ├── 產品功能敘述.md
│   ├── 會員功能design.md
│   ├── 餐廳功能說明文件.txt
│   └── 評論說明文件.txt
├── Database/                           # 資料庫/CodeFirst 文件
│   ├── README.md
│   ├── DatabaseMigrationGuide.md
│   ├── TeamDatabaseSyncGuide.md
│   ├── EatMap0723OnlyData.sql
│   ├── EatMap0718OnlyData.sql
│   └── FullSchemaScript_20250718.sql
└── Archive/                            # 歷史/舊文件
    ├── README.md
    ├── Day0718.txt
    ├── EatMap0715onlyData.sql
    ├── EatMapV2_0712_OnlyData.sql
    ├── goolge3.txt
    ├── 後端檢查報告0708.md
    ├── EatMap0703.sql
    ├── EatMap0703.txt
    └── FullSchemaScript.sql
```

---

## 調整完成項目

### ✅ API 文件統一歸檔
- 將 DevlopDoc/docs/ 下的 API 文件移動至 Docs/
- 包含：admin-api.md、member-api.md、customer-api.md、restaurant-manager-api.md、api-architecture.md、api-process-flow.md

### ✅ 功能說明文件歸檔
- 建立 Docs/Features/ 目錄
- 歸檔：產品功能敘述.md、會員功能design.md、餐廳功能說明文件.txt、評論說明文件.txt

### ✅ CodeFirst/資料庫文件歸檔
- 建立 Docs/Database/ 目錄
- 歸檔：DatabaseMigrationGuide.md、TeamDatabaseSyncGuide.md、相關 SQL 檔案

### ✅ 歷史/舊文件歸檔
- 建立 Docs/Archive/ 目錄
- 歸檔：DevlopDoc/OldDoc/ 下的所有歷史文件

---

## 注意事項

1. **DevlopDoc 目錄**：已整理完畢，主要文件已歸檔至 Docs/ 各子目錄
2. **原始架構**：未動到任何程式碼或專案結構，僅調整文件歸檔
3. **向後相容**：所有文件內容完整保留，僅重新分類歸檔
4. **維護原則**：後續新增文件請依此分類原則歸檔

---

> 本次調整已完成，DevlopDoc 目錄可考慮後續移除或標註 deprecated。 