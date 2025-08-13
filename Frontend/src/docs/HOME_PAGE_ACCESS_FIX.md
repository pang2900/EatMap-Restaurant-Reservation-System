# 首頁無法訪問問題修復指南

## 問題描述

用戶無法正常訪問首頁 (`/`)，系統在以下頁面間無限循環跳轉：
- `/` (首頁)
- `/error/unauthorized` (未授權頁面)
- `/error/server` (伺服器錯誤頁面)
- `/member/dashboard` (會員儀表板)

## 問題根本原因

1. **權限檢查過於嚴格**：首頁設定了 `role: ROLES.CUSTOMER` 要求，但用戶角色為 `['member', 'admin']`
2. **階層式權限檢查未正確實施**：路由守衛使用簡單的角色匹配而非階層式檢查
3. **錯誤頁面被權限檢查攔截**：導致無限循環跳轉

## 已實施的修復

### 1. 移除首頁的角色要求

**文件**: `src/router/modules/customer.js`

```javascript
// 修復前
{
  path: '/',
  name: 'Home',
  component: Home,
  meta: {
    title: 'EatMap - 美食地圖',
    role: ROLES.CUSTOMER  // 移除這個要求
  }
}

// 修復後
{
  path: '/',
  name: 'Home',
  component: Home,
  meta: {
    title: 'EatMap - 美食地圖'
    // 移除 role 要求，讓所有用戶都能訪問首頁
  }
}
```

### 2. 實施階層式權限檢查

**文件**: `src/router/guards.js`

```javascript
// 修復前：簡單角色匹配
if (!userRoles.includes(requiredRole)) {
  // 拒絕訪問
}

// 修復後：階層式權限檢查
const { PermissionChecker } = await import('@/utils/permissions')
if (!PermissionChecker.hasPermission(userRoles, requiredRole)) {
  // 拒絕訪問
}
```

### 3. 跳過錯誤頁面的權限檢查

**文件**: `src/router/guards.js`

```javascript
// 跳過錯誤頁面的權限檢查，避免無限循環
if (to.name === 'Unauthorized' || to.name === 'ServerError' || to.name === 'NotFound') {
  return true
}
```

## 調試工具

### 1. 路由調試工具

**文件**: `src/utils/debugRouteGuards.js`

在瀏覽器控制台中使用：
```javascript
// 檢查用戶狀態
window.debugRouteGuards.debugUserStatus()

// 自動診斷路由問題
window.debugRouteGuards.autodiagnoseRouteIssues()

// 檢查常見路由的訪問權限
window.debugRouteGuards.checkCommonRoutes()
```

### 2. 快速修復工具

**文件**: `src/utils/quickRouteGuardFix.js`

在瀏覽器控制台中使用：
```javascript
// 診斷當前問題
window.quickRouteGuardFix.diagnoseCurrentIssue()

// 應用快速修復（臨時解決方案）
window.quickRouteGuardFix.applyQuickRouteGuardFix(router)
```

## 驗證修復效果

### 1. 手動測試

1. **訪問首頁**：
   - URL: `http://localhost:3000/`
   - 預期：正常顯示首頁內容

2. **已登入用戶訪問首頁**：
   - 用戶角色: `['member', 'admin']`
   - 預期：正常顯示首頁，不會被重定向

3. **訪問需要權限的頁面**：
   - URL: `http://localhost:3000/admin/dashboard`
   - 預期：admin 用戶可以訪問，member 用戶被重定向到未授權頁面

### 2. 自動化測試

使用調試工具進行自動化測試：

```javascript
// 在瀏覽器控制台執行
window.debugRouteGuards.checkCommonRoutes()
```

預期輸出：
```
✅ / (Home) OK
✅ /member/dashboard (MemberDashboard) OK
✅ /admin/dashboard (AdminDashboard) OK
✅ /login (Login) OK
✅ /error/unauthorized (Unauthorized) OK
✅ /error/server (ServerError) OK
```

## 權限階層說明

根據 `src/utils/permissions.js` 中的定義：

```javascript
export const ROLE_HIERARCHY = {
  'customer': 0,    // 一般訪客
  'member': 1,      // 註冊會員
  'restaurantowner': 2,  // 餐廳管理者
  'admin': 3,       // 系統管理員
  'systemadmin': 4  // 超級管理員
}
```

**權限繼承規則**：
- `member` 用戶可以訪問需要 `customer` 權限的頁面
- `admin` 用戶可以訪問需要 `member` 或 `customer` 權限的頁面
- 以此類推

## 常見問題排除

### Q1: 首頁仍然無法訪問

**解決方案**：
1. 檢查瀏覽器控制台是否有錯誤訊息
2. 執行 `window.debugRouteGuards.autodiagnoseRouteIssues()`
3. 確認路由配置是否正確載入

### Q2: 用戶在頁面間循環跳轉

**解決方案**：
1. 檢查錯誤頁面是否被權限檢查攔截
2. 確認 `getUserDashboard` 函數返回的路徑是否正確
3. 檢查用戶角色是否正確設定

### Q3: 權限檢查不正確

**解決方案**：
1. 確認使用階層式權限檢查而非簡單角色匹配
2. 檢查 `PermissionChecker.hasPermission` 方法是否正確導入
3. 驗證用戶角色格式是否正確

## 監控和維護

### 1. 日誌監控

路由守衛會記錄以下事件：
- 路由導航事件
- 權限檢查失敗事件
- 重定向事件

### 2. 性能監控

注意以下指標：
- 路由導航響應時間
- 權限檢查執行時間
- 重定向頻率

### 3. 定期檢查

建議定期執行以下檢查：
- 路由配置完整性
- 權限階層正確性
- 錯誤處理機制

## 未來改進建議

### 1. 短期改進（1-2週）

- [ ] 完善單元測試覆蓋
- [ ] 優化權限檢查性能
- [ ] 改善錯誤訊息提示

### 2. 中期改進（1-2個月）

- [ ] 實施更細粒度的權限控制
- [ ] 添加權限快取機制
- [ ] 建立權限管理界面

### 3. 長期改進（3-6個月）

- [ ] 實施動態權限系統
- [ ] 集成外部身份驗證服務
- [ ] 建立完整的審計日誌系統

## 總結

通過以上修復，首頁訪問問題應該得到解決：

1. ✅ 移除了首頁的不必要角色要求
2. ✅ 實施了階層式權限檢查
3. ✅ 避免了錯誤頁面的權限檢查循環
4. ✅ 提供了完整的調試工具
5. ✅ 建立了監控和維護機制

用戶現在應該能夠正常訪問首頁，同時保持適當的權限控制。