# Services

本目錄用於歸檔所有業務邏輯服務、應用服務、背景服務等。

## 分層原則
- 每個服務應有對應介面，介面放於 Services/Interfaces/
- 命名規則：介面以 I 開頭，實作以 Service 結尾
- 服務應專注單一職責，可重用

## 目錄結構
- Services/
  - Interfaces/
    - ITokenService.cs
    - ...
  - MemberActionLogService.cs
  - BufferCleanupService.cs
  - ...

## 用途說明
- 供 Controllers、API、其他服務調用
- 依賴注入（DI）註冊於 Program.cs 