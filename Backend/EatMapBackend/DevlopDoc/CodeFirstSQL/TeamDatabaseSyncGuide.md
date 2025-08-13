# 團隊資料庫同步指南

為了確保您的本地開發資料庫與團隊的最新 Schema 和數據保持一致，請遵循以下步驟：

## 步驟 1：獲取最新的資料庫 Schema 和 Migration 歷史

1.  **獲取 `FullSchemaScript.sql` 檔案：**
    *   從專案的 `EatMapBackend/DevlopDoc/` 目錄中獲取 `FullSchemaScript.sql` 檔案。這個檔案包含了所有資料表的建立、修改以及索引等，並且是冪等 (idempotent) 的，可以重複執行。

2.  **執行 SQL 腳本：**
    *   **重要：** 如果您本地已經有 `EatMapBackend` 專案使用的資料庫，並且您不介意丟失其中的數據，**強烈建議您先將其刪除**，以確保從一個乾淨的狀態開始。
    *   使用 SQL Server Management Studio (SSMS) 或其他 SQL Server 客戶端工具，連接到您的本地 SQL Server 實例。
    *   打開 `FullSchemaScript.sql` 檔案。
    *   選擇或創建一個新的資料庫 (例如 `EatMapV2`)，然後對該資料庫執行此腳本。
    *   這個腳本會自動創建所有資料表、設定關聯，並填充 `__EFMigrationsHistory` 表，確保您的資料庫 Schema 和 Migration 歷史與團隊最新版本同步。

## 步驟 2：獲取現有開發數據 (如果需要)

`FullSchemaScript.sql` 只包含資料庫結構，不包含實際數據。如果您需要與組長開發資料庫中完全相同的數據，您需要向組長索取他開發資料庫的備份檔案。

*   **組長操作 (備份資料庫)：**
    1.  在 SQL Server Management Studio (SSMS) 中，連接到您的 SQL Server 實例。
    2.  右鍵點擊您的開發資料庫 (例如 `EatMapV2`)。
    3.  選擇 `Tasks` -> `Backup...`。
    4.  在備份設定中，選擇備份類型為 `Full`，並指定備份檔案的儲存路徑和名稱 (例如 `EatMapV2_Backup.bak`)。
    5.  點擊 `OK` 開始備份。
    6.  將生成的 `.bak` 檔案提供給組員。

*   **組員操作 (還原資料庫)：**
    1.  在 SQL Server Management Studio (SSMS) 中，連接到您的 SQL Server 實例。
    2.  右鍵點擊 `Databases`。
    3.  選擇 `Restore Database...`。
    4.  在 `Source` 區塊，選擇 `Device`，然後點擊 `...` 按鈕，選擇組長提供的 `.bak` 備份檔案。
    5.  在 `Destination` 區塊，確保 `Database` 名稱與您在步驟 1 中使用的資料庫名稱一致 (例如 `EatMapV2`)。
    6.  點擊 `OK` 開始還原。

## 步驟 3：未來資料庫 Schema 變更規範

從現在開始，所有資料庫 Schema 的變更都必須透過 **Code First Migration** 流程進行。

當您需要修改資料庫結構時，請遵循 `EatMapBackend/DevlopDoc/DatabaseMigrationGuide.md` 中描述的步驟：

1.  **修改 C# Model：** 在 `EatMapBackend/Models/` 目錄下修改或創建對應的 C# Model 檔案。
2.  **生成新的 Migration：** 在 `EatMapBackend/` 目錄下執行 `dotnet ef migrations add [MigrationName]`。
3.  **應用 Migration 到資料庫：** 在 `EatMapBackend/` 目錄下執行 `dotnet ef database update`。
4.  **提交程式碼：** 將您修改的 C# Model 檔案和新生成的 Migration 檔案提交到版本控制系統。
