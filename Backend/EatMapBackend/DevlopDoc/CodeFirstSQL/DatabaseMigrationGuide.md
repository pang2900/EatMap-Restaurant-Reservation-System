# 資料庫 Migration 規範

## 目的
本規範旨在統一團隊成員對資料庫 Schema 變更的管理方式，確保所有變更都透過 Entity Framework Core 的 Code First Migration 流程進行，避免直接修改資料庫，以維護資料庫版本控制的完整性與一致性。

## 核心原則
**所有資料庫 Schema 變更，都必須透過修改 C# Model 並生成新的 Migration 來完成。嚴禁直接修改資料庫。**

## 變更流程 (SOP)

當您需要對資料庫 Schema 進行任何變更時（例如：新增/修改/刪除資料表、欄位、索引等），請遵循以下步驟：

1.  **修改 C# Model：**
    *   在 `EatMapBackend/Models/` 目錄下找到或創建對應的 C# Model 檔案。
    *   根據您的需求，修改 Model 的屬性（例如：新增屬性代表新欄位、修改資料類型、添加資料註解等）。

2.  **生成新的 Migration：**
    *   開啟終端機或命令提示字元，導航到 `EatMapBackend/` 目錄下。
    *   執行以下命令來生成新的 Migration：
        ```bash
        dotnet ef migrations add [MigrationName]
        ```
        *   將 `[MigrationName]` 替換為一個有意義的名稱，例如 `AddUserEmailField` 或 `UpdateProductPriceType`。這個名稱應該能清楚描述本次 Migration 的目的。
    *   執行此命令後，EF Core 會自動偵測 Model 的變更，並在 `EatMapBackend/Migrations/` 目錄下生成兩個新的 C# 檔案，這些檔案包含了將 Model 變更應用到資料庫的邏輯。
    *   **請務必檢查生成的 Migration 檔案**，確認其內容符合您的預期。

3.  **應用 Migration 到資料庫：**
    *   在終端機或命令提示字元中，確保您仍在 `EatMapBackend/` 目錄下。
    *   執行以下命令將新的 Migration 應用到資料庫：
        ```bash
        dotnet ef database update
        ```
    *   此命令會將所有尚未應用到資料庫的 Migration 依序執行。

4.  **提交程式碼：**
    *   將您修改的 C# Model 檔案和新生成的 Migration 檔案提交到版本控制系統（Git）。

## 常見問題與注意事項

*   **為什麼不能直接修改資料庫？**
    *   直接修改資料庫會導致資料庫 Schema 與程式碼中的 Model 定義不同步，造成潛在的運行時錯誤。
    *   這也會使得團隊成員之間的資料庫版本不一致，難以協作和追蹤變更歷史。
    *   Migration 提供了資料庫版本控制的能力，可以輕鬆地回溯或前進到特定版本。

*   **如果我誤改了資料庫怎麼辦？**
    *   如果只是本地開發環境的資料庫，最簡單的方式是刪除本地資料庫，然後執行 `dotnet ef database update` 重新創建。
    *   如果是在共享環境或生產環境，請立即與團隊負責人溝通，切勿自行嘗試修復，以免造成資料丟失或更嚴重的問題。

*   **如何檢查是否有待處理的 Model 變更？**
    *   您可以執行 `dotnet ef migrations has-pending-model-changes` 命令來檢查。如果沒有輸出任何內容，表示 Model 與 Migration 是同步的。

*   **如何預覽 Migration 將會執行的 SQL 語句？**
    *   您可以執行 `dotnet ef migrations script` 命令來查看。

---