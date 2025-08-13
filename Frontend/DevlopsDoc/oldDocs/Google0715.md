# 第三方登入 (Google) 功能實作紀錄 - 2025/07/15

## 1. 專案目標

在現有的 Vue 3 前端專案中，整合 Google 第三方登入功能。新使用者透過 Google 登入後，需引導至手機綁定頁面，完成驗證後方可成為正式會員。已完成驗證的舊使用者則能直接登入。

## 2. 實作流程與邏輯

### 第一步：套件選擇與安裝

- **初次嘗試**: 嘗試安裝 `vue3-google-oauth` 套件。
- **遇到的問題**: `npm install` 指令回報 `E404 Not Found` 錯誤，表示該套件在 npm registry 中不存在或名稱不正確。
- **解決方案**: 透過網路搜尋，找到目前社群主流且維護良好的替代套件 `vue3-google-login`。
- **最終指令**:
  ```bash
  npm install vue3-google-login
  ```

### 第二步：前端初始化 (`src/main.js`)

為了讓整個 Vue app 都能使用 Google 登入功能，需要在專案進入點 `main.js` 中進行初始化。

- **修改內容**: 引入 `vue3GoogleLogin` 並使用 `app.use()` 將其註冊為插件，同時提供必要的 Google Client ID。
- **程式碼**:
  ```javascript
  // src/main.js
  import { createApp } from 'vue';
  import App from './App.vue';
  import vue3GoogleLogin from 'vue3-google-login';
  // ... 其他 import

  const app = createApp(App);

  app.use(vue3GoogleLogin, {
    clientId: 'YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com' // 此處需替換為真實的 Client ID
  });

  // ... 其他 app.use()
  app.mount('#app');
  ```

### 第三步：登入按鈕組件 (`GoogleLoginButton.vue`)

將原有的手動實作 Google 按鈕，改為使用 `vue3-google-login` 套件提供的 `<GoogleLogin>` 組件，以簡化程式碼並與 `main.js` 的初始化方式保持一致。

- **修改內容**:
  - 移除舊的 `g_id_onload` 和 `g_id_signin` div。
  - 移除手動載入 Google script 和 `onMounted` 中的渲染邏輯。
  - 改用 `<GoogleLogin>` 組件，並將登入成功後的回呼函式綁定到 `:callback` 屬性。
- **程式碼**:
  ```vue
  <template>
    <GoogleLogin :callback="handleLoginSuccess" />
  </template>

  <script setup>
  // ... handleLoginSuccess 邏輯 ...
  </script>
  ```

### 第四步：建立手機驗證流程 (核心邏輯)

這是本次實作最複雜的部分，目標是區分新舊使用者，並引導新使用者完成手機綁定。

#### A. 後端 API 規格定義

與後端協調，定義 `/api/MemberAccount/social-login` 的行為：

1.  **已驗證的舊用戶**: (`IsTemp=false`) -> 回應 `{ success: true, needsVerification: false, token: "正式JWT" }`。
2.  **全新的用戶**: (資料庫無此人) -> 建立 `IsTemp=true` 的帳號，回應 `{ success: true, needsVerification: true, token: "臨時JWT" }`。
3.  **未驗證手機的舊用戶**: (`IsTemp=true`) -> 回應 `{ success: true, needsVerification: true, token: "臨時JWT" }`。

#### B. 前端狀態管理 (`src/stores/auth.js`)

擴充 Pinia store 以管理臨時驗證狀態：

- 新增 `tempToken` 狀態，並與 `localStorage` 同步，用於儲存臨時 JWT。
- 新增 `isAwaitingVerification` computed 屬性，判斷當前是否處於等待驗證的流程中。
- 新增 `startSocialVerification(token)` action，用於接收臨時 token 並啟動驗證流程。
- 新增 `completeSocialVerification(token)` action，用於清除臨時 token 並儲存正式 token。
- 修改 `logout` 和 `initAuth` 函式，使其能正確處理 `tempToken` 的清除與初始化。

#### C. 前端流程控制 (`GoogleLoginButton.vue`)

修改 `handleLoginSuccess` 回呼函式，使其能根據後端回應進行導向：

- **程式碼**:
  ```javascript
  const handleLoginSuccess = async (response) => {
    // ... fetch API ...
    const data = await res.json();

    if (res.ok && data.success) {
      if (data.needsVerification) {
        // 後端告知需要驗證
        authStore.startSocialVerification(data.token);
        router.push('/member/auth/verify-phone');
      } else {
        // 無需驗證，直接登入
        authStore.setAuthTokenAndUser(data.token);
        router.push('/member/center');
      }
    }
    // ... error handling ...
  };
  ```

#### D. 手機驗證頁面 (`VerifyPhone.vue`)

改造此頁面，使其專門用於處理第三方登入後的手機綁定：

- **移除密碼欄位**：第三方登入不需設定密碼。
- **加入安全檢查**：在 `onMounted` 中檢查 `authStore.isAwaitingVerification`，若為 `false` 則踢回登入頁。
- **修改驗證邏輯**：
  - 點擊「確認綁定」時，呼叫一個**新的後端 API** (e.g., `/api/MemberAccount/complete-social-verification`)。
  - 請求中需附帶**手機號碼**、**驗證碼**以及儲存在 `authStore` 中的**臨時 JWT**。
  - 成功後，後端返回**正式 JWT**，前端呼叫 `authStore.completeSocialVerification()` 完成登入，並導向會員中心。

## 3. 遇到的主要問題與解決方案

1.  **問題**: Google API 資源載入失敗 (`Failed to load resource: the server responded with...`)。
    - **原因**: Google OAuth Client ID 的安全設定不正確。Google 會驗證發起請求的來源 (origin)。
    - **解決方案**: 前往 Google Cloud Console，在對應的「OAuth 2.0 用戶端 ID」設定中，將前端開發伺服器的網址加入到「已授權的 JavaScript 來源」清單。對於 Vite 專案，預設需要加入 `http://localhost` 和 `http://localhost:5173`。

2.  **問題**: 登出行為釐清。
    - **描述**: 使用者詢問登出 app 是否會同時登出 Google 帳號。
    - **解決方案**:
      - **只登出 App**: 在 `authStore.logout` 中只清除本地的 token (`localStorage.removeItem('token')`) 和使用者狀態 (`user.value = null`)。
      - **同時登出 App 和 Google**: 在執行上述本地登出邏輯前，先呼叫 `vue3-google-login` 提供的 `googleLogout()` 函式。
      - **最終選擇**: 根據使用者需求，採用了同時登出的方案。

## 4. 總結

本次實作成功建立了一套完整且安全的第三方登入流程。前端透過 `vue3-google-login` 處理與 Google 的互動，並利用 Pinia 進行靈活的狀態管理，能夠根據後端 API 的回應智慧地引導使用者完成手機綁定或直接登入。整個流程的關鍵在於前後端清晰的 API 規格定義，特別是 `needsVerification` 標記和臨時/正式 Token 的轉換機制。
