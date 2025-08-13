# Middleware

本目錄用於歸檔 ASP.NET Core 中介軟體（Middleware），如全域例外處理、API 版本控制等。

## 分層原則
- 每個中介軟體單一職責、單檔維護
- 命名規則：以 Middleware 結尾

## 目錄結構
- Middleware/
  - GlobalExceptionMiddleware.cs
  - ApiVersionMiddleware.cs

## 用途說明
- 供 Program.cs 註冊於 ASP.NET Core 請求管線 