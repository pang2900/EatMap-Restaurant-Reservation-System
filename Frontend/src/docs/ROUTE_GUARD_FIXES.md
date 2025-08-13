# 路由守衛修復文檔

## 修復的問題

### 1. authStore.isTokenExpired 方法不存在

**問題描述**：
路由守衛中調用了 `authStore.isTokenExpired()` 方法，但該方法在 auth store 中不存在。

**錯誤訊息**：
```
TypeError: authStore.isTokenExpired is not a function
```

**修復方案**：
替換為直接的 token 驗證邏輯：

```javascript
// 檢查 token 是否有效
if (authStore.user?.token) {
  try {
    // 簡單檢查 token 格式和過期時間
    const token = authStore.user.token
    const tokenParts = token.split('.')
    if (tokenParts.length !== 3) {
      throw new Error('Invalid token format')
    }
    
    // 解碼 token 檢查過期時間
    const payload = JSON.parse(atob(tokenParts[1]))
    const currentTime = Math.floor(Date.now() / 1000)
    
    if (payload.exp && payload.exp < currentTime) {
      // Token 已過期，重定向到登入頁面
      authStore.logout()
      next({ name: 'Login', query: { redirect: to.fullPath } })
      return false
    }
  } catch (error) {
    // Token 無效，重定向到登入頁面
    authStore.logout()
    next({ name: 'Login', query: { redirect: to.fullPath } })
    return false
  }
}
```

### 2. RestaurantDetailMain 路由重複 name 屬性

**問題描述**：
在 `customer.js` 路由配置中，RestaurantDetailMain 路由和其子路由有重複的 name 屬性。

**錯誤訊息**：
```
[Vue Router warn]: The route named "RestaurantDetailMain" has a child without a name and an empty path.
```

**修復方案**：
1. 移除重複的 name 屬性
2. 為空路徑的子路由添加名稱

```javascript
// 修復前
{
  path: '/restaurants/:id',
  name: 'RestaurantDetailMain',
  component: RestaurantDetail,
  props: true,
  name: 'RestaurantDetailMain', // 重複
  children: [
    {
      path: '', // 沒有名稱的空路徑
      redirect: 'info'
    },
    {
      path: 'info',
      name: 'RestaurantInfo',
      name: 'RestaurantInfo', // 重複
      component: RestaurantInfo
    }
  ]
}

// 修復後
{
  path: '/restaurants/:id',
  name: 'RestaurantDetailMain',
  component: RestaurantDetail,
  props: true,
  children: [
    {
      path: '',
      name: 'RestaurantDetailDefault', // 添加名稱
      redirect: 'info'
    },
    {
      path: 'info',
      name: 'RestaurantInfo',
      component: RestaurantInfo
    }
  ]
}
```

### 3. 路由重定向管理器初始化問題

**問題描述**：
重定向管理器的初始化邏輯有重複的導航守衛註冊。

**修復方案**：
簡化初始化邏輯，避免重複註冊守衛：

```javascript
// 修復前
export function initializeRedirectManager(router) {
  router.beforeEach(handleRouteRedirect) // 重複註冊
  // ...
}

// 修復後
export function setupRouterGuards(router) {
  // 直接在這裡處理重定向邏輯，不需要額外的初始化函數
  router.beforeEach(async (to, from, next) => {
    // 1. 處理路由重定向
    const redirectResult = await handleRouteRedirectGuard(to, from, next)
    if (redirectResult !== true) {
      return
    }
    // 其他守衛邏輯...
  })
}
```

### 4. 重定向處理邏輯優化

**修復方案**：
直接在路由守衛中處理重定向，而不是使用回調函數：

```javascript
async function handleRouteRedirectGuard(to, from, next) {
  const redirectConfig = redirectManager.checkRedirect(to.path)
  
  if (redirectConfig) {
    // 記錄和執行重定向
    redirectManager.logRedirect({...})
    redirectManager.updateStats(redirectConfig)
    
    if (redirectConfig.targetName) {
      next({ name: redirectConfig.targetName })
    } else {
      next(redirectConfig.target)
    }
    
    return false // 停止後續處理
  }
  
  return true // 繼續處理
}
```

## 修復後的效果

### 1. 消除錯誤訊息
- ✅ 不再出現 `authStore.isTokenExpired is not a function` 錯誤
- ✅ 不再出現路由重複 name 屬性警告
- ✅ 路由守衛正常運行，不會導致無限循環

### 2. 改善功能
- ✅ Token 驗證邏輯更加健壯
- ✅ 路由重定向功能正常工作
- ✅ 日誌記錄功能正常運行

### 3. 性能優化
- ✅ 避免重複的守衛註冊
- ✅ 簡化重定向處理邏輯
- ✅ 減少不必要的函數調用

## 測試驗證

### 1. 路由重定向測試
可以通過訪問以下舊路徑來測試重定向功能：
- `/admin/member-management` → `/admin/users`
- `/admin/notifications/list` → `/admin/notifications`
- `/admin/system/notification-management` → `/admin/notifications`

### 2. Token 驗證測試
- 有效 token：正常訪問受保護路由
- 過期 token：自動重定向到登入頁面
- 無效 token：自動重定向到登入頁面

### 3. 路由守衛測試
使用 `testRouteGuards.js` 工具進行自動化測試：

```javascript
import { quickTestRouteGuards } from '@/utils/testRouteGuards'

// 執行測試
quickTestRouteGuards().then(report => {
  console.log('測試結果:', report)
})
```

## 維護建議

### 1. 定期檢查
- 定期檢查路由配置是否有重複的 name 屬性
- 監控路由守衛的性能和錯誤率
- 檢查 token 驗證邏輯是否需要更新

### 2. 日誌監控
- 監控重定向事件的頻率
- 檢查是否有異常的重定向循環
- 分析用戶訪問舊路徑的模式

### 3. 測試覆蓋
- 為所有路由守衛邏輯編寫單元測試
- 定期執行端到端測試
- 測試各種邊界情況和錯誤場景

## 總結

通過這些修復，路由系統現在更加穩定和可靠：

1. **錯誤處理**：消除了所有已知的路由相關錯誤
2. **功能完整**：路由重定向和守衛功能正常工作
3. **性能優化**：避免了重複註冊和不必要的函數調用
4. **可維護性**：代碼結構更清晰，易於維護和擴展

這些修復確保了管理員系統的路由重構能夠平滑進行，為用戶提供良好的使用體驗。