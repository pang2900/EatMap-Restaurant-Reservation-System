# Common

本目錄用於歸檔 API 共用元件、通用設定、路由、回應格式等。

## 分層原則
- 僅放與 API 架構、共用設定、回應格式等相關元件
- 命名規則：以 Api、Common、Config 結尾

## 目錄結構
- Common/
  - ApiResponse.cs
  - ApiDocumentationGenerator.cs
  - ApiVersionConfiguration.cs
  - ApiRouteMapping.cs

## 用途說明
- 供 Controllers、Services、Middleware 等共用 