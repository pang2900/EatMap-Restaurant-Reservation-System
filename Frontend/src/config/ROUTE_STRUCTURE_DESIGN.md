# 管理員系統路由結構設計文檔

## 概述

本文檔詳細說明了 EatMap 管理員系統的新路由結構設計，包括統一的命名規範、分組策略、元數據結構和重定向策略。

## 設計目標

1. **統一性**：建立一致的路由命名和路徑規範
2. **清晰性**：按業務邏輯分組，結構清晰易懂
3. **可維護性**：易於擴展和維護的路由結構
4. **向後相容性**：平滑遷移，不破壞現有功能

## 路由命名規範

### 命名格式
```
Admin{Group}{Feature}[{Action}]
```

### 範例
- `AdminDashboard` - 管理儀表板
- `AdminUserManagement` - 用戶管理
- `AdminUserDetail` - 用戶詳情
- `AdminRestaurantApproval` - 餐廳審核
- `AdminSystemSettings` - 系統設定

### 命名規則
1. 所有管理員路由以 `Admin` 開頭
2. 分組名稱使用 PascalCase（如 `User`, `Restaurant`）
3. 功能名稱使用 PascalCase（如 `Management`, `Detail`）
4. 操作名稱可選，使用 PascalCase（如 `Approval`, `Settings`）

## 路由路徑規範

### 路徑格式
```
/admin/{group}[/{feature}][/{action}][/{id}]
```

### 範例
- `/admin/dashboard` - 儀表板
- `/admin/users` - 用戶管理
- `/admin/users/roles` - 角色管理
- `/admin/users/:id` - 用戶詳情
- `/admin/restaurants/approvals` - 餐廳審核

### 路徑規則
1. 所有管理員路由以 `/admin` 開頭
2. 分組名稱使用小寫複數形式（如 `users`, `restaurants`）
3. 功能名稱使用小寫（如 `roles`, `approvals`）
4. 動態參數使用 `:id` 格式

## 路由分組結構

### 1. 儀表板 (Dashboard)
```
📊 儀表板 (/admin/dashboard)
├── 管理儀表板
```

**用途**：系統總覽和關鍵指標展示

### 2. 用戶管理 (Users)
```
👥 用戶管理 (/admin/users)
├── 用戶管理 (/)
├── 角色權限管理 (/roles)
├── 用戶詳情 (/:id)
└── 權限設定 (/:id/permissions)
```

**用途**：管理系統用戶、會員和權限

### 3. 餐廳管理 (Restaurants)
```
🍽️ 餐廳管理 (/admin/restaurants)
├── 餐廳列表 (/)
├── 餐廳審核 (/approvals)
└── 餐廳詳情 (/:id)
```

**用途**：管理餐廳資訊和審核流程

### 4. 營運管理 (Operations)
```
📋 營運管理 (/admin/operations)
├── 預約管理 (/reservations)
├── 評論管理 (/comments)
└── 訂單管理 (/orders) [暫時隱藏]
```

**用途**：日常營運相關功能管理

### 5. 通知管理 (Notifications)
```
🔔 通知管理 (/admin/notifications)
├── 通知管理 (/)
└── 通知模板 (/templates) [未來啟用]
```

**用途**：系統通知和模板管理

### 6. 報表統計 (Reports)
```
📊 報表統計 (/admin/reports)
├── 用戶報表 (/users)
├── 預約報表 (/reservations) [暫時隱藏]
├── 營收報表 (/revenue) [暫時隱藏]
└── 系統報表 (/system)
```

**用途**：各類統計報表和數據分析

### 7. 系統管理 (System)
```
⚙️ 系統管理 (/admin/system)
├── 系統設定 (/settings) [暫時隱藏]
├── 操作日誌 (/logs)
└── 系統監控 (/monitoring)
```

**用途**：系統配置和監控功能

## 路由元數據結構

### 標準元數據字段
```javascript
{
  title: string,           // 頁面標題
  icon: string,           // 頁面圖示
  breadcrumb: string[],   // 麵包屑路徑
  status: RouteStatus,    // 路由狀態
  requiresAuth: boolean,  // 是否需要認證
  roles: string[],        // 允許的角色
  group: RouteGroups,     // 所屬分組
  description: string,    // 頁面描述
  permissions: Object,    // 詳細權限配置
  showInNav: boolean,     // 是否在導覽中顯示
  order: number,          // 排序順序
  cache: Object          // 快取配置
}
```

### 路由狀態
- `active` - 功能完整可用
- `development` - 開發中
- `hidden` - 暫時隱藏
- `deprecated` - 已棄用

### 權限級別
- `read` - 讀取權限
- `write` - 寫入權限
- `delete` - 刪除權限
- `admin` - 管理員權限

## 重定向策略

### 向後相容性重定向
```javascript
{
  // 舊通知管理路由
  '/admin/notifications/list': '/admin/notifications',
  '/admin/notifications/templates': '/admin/notifications',
  
  // 舊用戶管理路由
  '/admin/member-management': '/admin/users',
  '/admin/user-management': '/admin/users',
  
  // 舊營運管理路由
  '/admin/reservations': '/admin/operations/reservations',
  '/admin/comments': '/admin/operations/comments',
  '/admin/orders': '/admin/operations/orders'
}
```

### 重定向類型
1. **永久重定向** - 路由已永久移動
2. **臨時重定向** - 路由暫時移動
3. **功能合併** - 多個功能合併為一個
4. **功能拆分** - 一個功能拆分為多個

## 遷移策略

### 遷移階段
1. **準備階段** - 創建新路由結構，保持舊路由可用
2. **過渡階段** - 添加重定向，逐步引導用戶使用新路由
3. **完成階段** - 移除舊路由，完成遷移

### 遷移類型
- `redirect` - 簡單重定向
- `rename` - 路由重命名
- `merge` - 功能合併
- `split` - 功能拆分
- `remove` - 功能移除

## 實施指南

### 1. 路由配置生成
```javascript
import { generateAdminRoutes } from '@/config/routeGenerator'

const adminRoutes = generateAdminRoutes()
```

### 2. 元數據創建
```javascript
import { createManagementRouteMeta } from '@/utils/routeMetadata'

const meta = createManagementRouteMeta({
  title: '用戶管理',
  icon: 'fas fa-users',
  group: RouteGroups.USERS,
  description: '管理系統用戶'
})
```

### 3. 遷移處理
```javascript
import { checkRouteMigration } from '@/utils/routeMigration'

const migration = checkRouteMigration('OldRouteName')
if (migration) {
  // 處理遷移邏輯
}
```

## 驗證和測試

### 配置驗證
```javascript
import { validateRouteConfiguration } from '@/config/routeGenerator'

const validation = validateRouteConfiguration()
if (!validation.isValid) {
  console.error('Route configuration errors:', validation.errors)
}
```

### 遷移驗證
```javascript
import { validateMigrationConfig } from '@/utils/routeMigration'

const migrationValidation = validateMigrationConfig()
```

## 統計和監控

### 路由統計
- 總路由數量
- 各分組路由數量
- 各狀態路由數量
- 組件映射覆蓋率

### 遷移統計
- 總遷移數量
- 已完成遷移數量
- 待處理遷移數量
- 遷移完成率

## 最佳實踐

### 1. 命名一致性
- 使用統一的命名規範
- 避免縮寫和特殊字符
- 保持語義清晰

### 2. 分組邏輯
- 按業務功能分組
- 避免過深的嵌套
- 保持分組平衡

### 3. 元數據完整性
- 提供完整的元數據
- 設置適當的權限
- 配置合理的快取策略

### 4. 向後相容性
- 提供重定向支持
- 記錄遷移過程
- 保持平滑過渡

## 維護和擴展

### 添加新路由
1. 在 `RouteStructure` 中定義路由
2. 在 `ComponentMap` 中映射組件
3. 更新導覽配置
4. 添加相應測試

### 修改現有路由
1. 更新路由配置
2. 添加重定向規則
3. 更新相關文檔
4. 通知相關團隊

### 移除舊路由
1. 標記為 `deprecated`
2. 添加警告訊息
3. 設置移除時間表
4. 清理相關代碼

## 工具和輔助功能

### 開發工具
- 路由配置生成器
- 元數據創建工具
- 遷移管理工具
- 驗證和測試工具

### 監控工具
- 路由使用統計
- 遷移進度追蹤
- 錯誤監控
- 性能分析

## 總結

新的路由結構設計提供了：
- 統一的命名和路徑規範
- 清晰的業務邏輯分組
- 完整的元數據支持
- 平滑的遷移策略
- 強大的驗證和監控功能

這個設計確保了系統的可維護性、可擴展性和用戶體驗的一致性。