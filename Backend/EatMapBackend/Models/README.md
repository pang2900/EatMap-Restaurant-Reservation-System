# Models

本目錄用於歸檔所有資料庫實體（Entity）、資料表對應類別、EF Core Model 及其 partial class 擴充。

## 分層原則
- 每個資料表/實體對應一個 C# 類別
- partial class 擴充統一放於 Models/Partial/
- 命名規則：以 Entity、Model 結尾

## 目錄結構
- Models/
  - Member.cs
  - Restaurant.cs
  - ...
  - Partial/
    - EatMapV2Context.Reservation.cs

## 用途說明
- 供 EF Core、API、Service 層資料存取與轉換使用
- partial class 用於自動產生主檔案以外的擴充（如業務邏輯、特殊方法） 