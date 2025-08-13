# 🍽️ EatMap 餐廳預約系統

一個功能完整的餐廳預約管理系統，包含前端、後端和資料庫設計。

## ✨ 專案特色

- 🏪 **多角色系統**：會員、餐廳管理者、系統管理員
- 📅 **智慧預約**：時段管理、桌位分配、自動確認
- 💳 **金流整合**：綠界支付、訂單管理
- 📱 **響應式設計**：支援桌面、平板、手機
- 🔐 **安全認證**：JWT、Google OAuth、手機驗證
- 📊 **數據分析**：營業報表、用戶行為分析
- 🤖 **AI 功能**：評論分析、內容安全檢查

## 🛠️ 技術架構

### 前端 (Frontend)
- **框架**：Vue 3 + Composition API
- **UI庫**：Element Plus
- **路由**：Vue Router 4
- **狀態管理**：Pinia
- **建置工具**：Vite
- **樣式**：SCSS + CSS Variables

### 後端 (Backend)
- **框架**：ASP.NET Core 7
- **資料庫**：SQL Server
- **ORM**：Entity Framework Core
- **認證**：JWT + Identity
- **API 文檔**：Swagger
- **日誌**：Serilog

### 資料庫
- **主要資料庫**：SQL Server
- **快取**：Memory Cache
- **搜尋**：Elasticsearch (可選)

## 🚀 快速開始

### 環境需求
- Node.js 18+
- .NET 7 SDK
- SQL Server 2019+

### 安裝步驟

1. **克隆專案**
```bash
git clone https://github.com/pang2900/EatMap-Restaurant-Reservation-System.git
cd EatMap-Restaurant-Reservation-System
```

2. **後端設定**
```bash
cd Backend/EatMapBackend
# 複製環境變數檔案
copy env.example .env
# 編輯 .env 檔案，填入實際的資料庫連線字串和 API 金鑰
dotnet restore
dotnet run
```

3. **前端設定**
```bash
cd Frontend
# 複製環境變數檔案
copy env.example .env.local
# 編輯 .env.local 檔案，填入 API 網址
npm install
npm run dev
```

## 📁 專案結構

```
EatMapTeamWork/
├── Backend/                 # 後端專案
│   ├── EatMapBackend/      # 主要後端程式
│   ├── docs/               # 後端文檔
│   └── .gitignore          # Git 忽略檔案
├── Frontend/               # 前端專案
│   ├── src/                # 原始碼
│   ├── public/             # 靜態資源
│   └── .gitignore          # Git 忽略檔案
├── .gitignore              # 主要 Git 忽略檔案
├── README.md               # 專案說明
└── SECURITY_SETUP.md       # 安全設定說明
```

## 🔐 安全設定

詳細的安全設定說明請參考 [SECURITY_SETUP.md](./SECURITY_SETUP.md)

## 📱 功能展示

### 會員功能
- 餐廳搜尋與瀏覽
- 線上預約訂位
- 評論與評分
- 個人資料管理

### 餐廳管理
- 預約管理
- 桌位配置
- 營業時間設定
- 數據分析報表

### 系統管理
- 用戶管理
- 餐廳審核
- 系統監控
- 數據統計

## 🤝 貢獻指南

1. Fork 專案
2. 建立功能分支 (`git checkout -b feature/AmazingFeature`)
3. 提交變更 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 開啟 Pull Request

## 📄 授權條款

本專案採用 MIT 授權條款 - 詳見 [LICENSE](LICENSE) 檔案

## 📞 聯絡資訊

- 專案連結：[https://github.com/pang2900/EatMap-Restaurant-Reservation-System](https://github.com/pang2900/EatMap-Restaurant-Reservation-System)
- 問題回報：[Issues](https://github.com/pang2900/EatMap-Restaurant-Reservation-System/issues)

## ⭐ 如果這個專案對您有幫助，請給個星星！

---

**注意**：這是一個展示專案，請勿在環境中使用預設的密碼和金鑰。 