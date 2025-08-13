# 🔒 安全設定說明

## 環境變數設定

### 前端設定
1. 複製 `Frontend/env.example` 為 `Frontend/.env.local`
2. 填入實際的 API 網址和其他設定值

### 後端設定
1. 複製 `Backend/EatMapBackend/env.example` 為 `Backend/EatMapBackend/.env`
2. 填入實際的資料庫連線字串、API 金鑰等敏感資訊

## 已修正的安全問題

✅ **硬編碼的 localhost 網址** - 已改為使用環境變數
✅ **硬編碼的測試 IP 地址** - 已改為使用 127.0.0.1
✅ **硬編碼的 API 端點** - 已改為使用環境變數
✅ **敏感配置資訊** - 已移至環境變數檔案
✅ **開發配置檔案** - 已移至 .gitignore 並建立範例檔案
✅ **Git 忽略設定** - 已更新 .gitignore 檔案

## 部署注意事項

1. **不要將 .env 檔案上傳到 Git**
2. **生產環境使用不同的環境變數值**
3. **定期更換 API 金鑰和密碼**
4. **使用 HTTPS 進行生產環境部署**

## 環境變數清單

### 前端 (VITE_*)
- `VITE_API_BASEURL` - API 基礎網址
- `VITE_IMAGE_BASE_URL` - 圖片基礎網址
- `VITE_PROXY_TARGET` - 代理目標
- `VITE_APP_TITLE` - 應用程式標題

### 後端
- `DB_SERVER` - 資料庫伺服器
- `JWT_SECRET_KEY` - JWT 密鑰
- `ADMIN_APPROVAL_SECRET` - 管理員審核密鑰
- `MAPTILER_API_KEY` - 地圖 API 金鑰
- `AZURE_*_KEY` - Azure AI 服務金鑰

## 安全檢查清單

- [ ] 環境變數檔案已建立且包含實際值
- [ ] .env 檔案已加入 .gitignore
- [ ] 所有硬編碼的網址已改為環境變數
- [ ] 敏感資訊已從程式碼中移除
- [ ] 開發配置檔案已加入 .gitignore
- [ ] 生產環境使用安全的金鑰和密碼 