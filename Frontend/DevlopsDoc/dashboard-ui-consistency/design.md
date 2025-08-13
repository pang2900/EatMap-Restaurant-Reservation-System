# Design Document

## Overview

本設計文件旨在建立一個統一的 Dashboard 設計系統，解決目前會員 dashboard 和管理員 dashboard 之間的 UI/UX 不一致問題。通過建立共用的設計 token、組件庫和佈局系統，確保兩個 dashboard 提供一致的用戶體驗。

## Architecture

### 設計系統架構

```
Dashboard Design System
├── Design Tokens (設計令牌)
│   ├── Colors (顏色系統)
│   ├── Typography (字體系統)
│   ├── Spacing (間距系統)
│   └── Shadows (陰影系統)
├── Component Library (組件庫)
│   ├── DashboardCard (儀表板卡片)
│   ├── StatCard (統計卡片)
│   ├── QuickActions (快速操作)
│   └── EmptyState (空狀態)
├── Layout System (佈局系統)
│   ├── DashboardGrid (網格系統)
│   ├── ResponsiveContainer (響應式容器)
│   └── SectionSpacing (區塊間距)
└── Theme System (主題系統)
    ├── MemberTheme (會員主題)
    └── AdminTheme (管理員主題)
```

### 技術架構

- **SCSS 變數系統**: 使用現有的 `variables.scss` 和 `mixins.scss` 作為基礎
- **Vue 3 組合式 API**: 建立可重用的組件和 composables
- **Element Plus 整合**: 與現有 UI 框架保持一致
- **響應式設計**: 支援桌面、平板和移動設備

## Components and Interfaces

### 檔案結構規劃

基於現有的資料夾結構，新增以下組件：

```
EatmapFrontend/src/components/common/dashboard/
├── DashboardCard.vue
├── StatCard.vue
├── QuickActions.vue
├── EmptyState.vue
├── DashboardGrid.vue
└── index.js

EatmapFrontend/src/styles/
├── dashboard.scss (新增)
└── dashboard-tokens.scss (新增)

EatmapFrontend/src/composables/
└── useDashboard.js (新增)
```

### 1. DashboardCard 組件

**檔案位置**: `src/components/common/dashboard/DashboardCard.vue`

**用途**: 統一的卡片容器，用於包裝各種 dashboard 內容

**Props Interface**:
```typescript
interface DashboardCardProps {
  title?: string
  subtitle?: string
  headerActions?: boolean
  padding?: 'sm' | 'md' | 'lg'
  shadow?: 'light' | 'base' | 'dark'
  hoverable?: boolean
  loading?: boolean
}
```

**設計規範**:
- 背景色: `#ffffff`
- 邊框: `1px solid #f0f0f0`
- 圓角: `16px`
- 內邊距: `24px`
- 陰影: `0 4px 12px rgba(0,0,0,0.08)`
- Hover 效果: `transform: translateY(-2px)` + 陰影加深

### 2. StatCard 組件

**檔案位置**: `src/components/common/dashboard/StatCard.vue`

**用途**: 統一的統計數據展示卡片

**Props Interface**:
```typescript
interface StatCardProps {
  title: string
  value: string | number
  icon: string
  color: string
  change?: {
    value: number
    type: 'increase' | 'decrease'
    period?: string
  }
  loading?: boolean
}
```

**設計規範**:
- 佈局: Flex 橫向排列 (圖示 + 內容)
- 圖示容器: `64px × 64px`, 圓角 `16px`
- 數值字體: `32px`, 粗細 `700`
- 標題字體: `16px`, 顏色 `#666`
- 變化指標: 包含箭頭圖示和百分比

### 3. QuickActions 組件

**檔案位置**: `src/components/common/dashboard/QuickActions.vue`

**用途**: 統一的快速操作按鈕組

**Props Interface**:
```typescript
interface QuickAction {
  key: string
  text: string
  icon: string
  color: string
  onClick: () => void
}

interface QuickActionsProps {
  actions: QuickAction[]
  layout?: 'grid' | 'list'
  columns?: number
}
```

### 4. EmptyState 組件

**檔案位置**: `src/components/common/dashboard/EmptyState.vue`

**用途**: 統一的空狀態展示

**Props Interface**:
```typescript
interface EmptyStateProps {
  icon: string
  title: string
  description?: string
  actionText?: string
  onAction?: () => void
}
```

### 5. DashboardGrid 組件

**檔案位置**: `src/components/common/dashboard/DashboardGrid.vue`

**用途**: 響應式網格佈局容器

**Props Interface**:
```typescript
interface DashboardGridProps {
  columns?: number
  gap?: string
  responsive?: boolean
}
```

## Data Models

### Dashboard 配置模型

```typescript
interface DashboardConfig {
  layout: {
    maxWidth: string
    padding: string
    gap: string
  }
  sections: DashboardSection[]
  theme: 'member' | 'admin'
}

interface DashboardSection {
  id: string
  title?: string
  type: 'stats' | 'chart' | 'list' | 'actions'
  span: number
  component: string
  props: Record<string, any>
}
```

### 統計數據模型

```typescript
interface StatData {
  key: string
  label: string
  value: number
  change?: {
    value: number
    type: 'increase' | 'decrease'
    period: string
  }
  icon: string
  color: string
}
```

## Error Handling

### 載入狀態處理

1. **骨架屏 (Skeleton)**: 
   - 統計卡片顯示灰色佔位符
   - 圖表區域顯示載入動畫
   - 列表項目顯示條狀佔位符

2. **載入指示器**:
   - 全局載入: 頁面級別的載入遮罩
   - 區塊載入: 卡片級別的載入狀態
   - 按鈕載入: 操作按鈕的載入狀態

### 錯誤狀態處理

1. **網路錯誤**:
   - 顯示統一的錯誤提示
   - 提供重試按鈕
   - 保持頁面結構完整

2. **數據錯誤**:
   - 顯示友好的錯誤訊息
   - 提供替代內容或建議操作
   - 記錄錯誤日誌

3. **權限錯誤**:
   - 顯示權限不足提示
   - 引導用戶聯繫管理員
   - 隱藏無權限的功能區塊

## Testing Strategy

### 1. 視覺回歸測試

- **工具**: Storybook + Chromatic
- **覆蓋範圍**: 所有 dashboard 組件的各種狀態
- **測試場景**: 
  - 不同主題 (會員/管理員)
  - 不同螢幕尺寸
  - 載入/錯誤/空狀態

### 2. 組件單元測試

- **工具**: Vitest + Vue Test Utils
- **測試重點**:
  - Props 驗證
  - 事件觸發
  - 條件渲染
  - 響應式行為

### 3. 整合測試

- **工具**: Cypress
- **測試場景**:
  - Dashboard 頁面載入
  - 用戶互動流程
  - 響應式佈局
  - 主題切換

### 4. 可訪問性測試

- **工具**: axe-core
- **檢查項目**:
  - 鍵盤導航
  - 螢幕閱讀器支援
  - 顏色對比度
  - ARIA 標籤

## Design Tokens

### 新增樣式檔案

**檔案位置**: `src/styles/dashboard-tokens.scss`

這個檔案將擴展現有的 `variables.scss`，新增 dashboard 專用的設計 token：

```scss
// 引入現有變數
@use './variables' as vars;

// Dashboard 專用顏色 (基於現有系統)
$dashboard-primary: vars.$primary-color; // #409eff
$dashboard-success: vars.$success-color; // #67c23a
$dashboard-warning: vars.$warning-color; // #e6a23c
$dashboard-danger: vars.$danger-color; // #f56c6c

// 背景色 (使用現有變數)
$dashboard-bg: vars.$bg-lighter; // #fafafa
$dashboard-card-bg: vars.$bg-white; // #ffffff
$dashboard-section-bg: vars.$bg-light; // #f8f9fa

// 文字色 (使用現有變數)
$dashboard-text-primary: vars.$text-primary; // #303133
$dashboard-text-secondary: vars.$text-regular; // #606266
$dashboard-text-muted: vars.$text-secondary; // #909399

// 邊框色 (使用現有變數)
$dashboard-border-light: vars.$border-light; // #e4e7ed
$dashboard-border-base: vars.$border-base; // #dcdfe6
```

**檔案位置**: `src/styles/dashboard.scss`

主要的 dashboard 樣式檔案：

```scss
// 引入依賴
@use './dashboard-tokens' as tokens;
@use './variables' as vars;
@use './mixins' as mixins;

// Dashboard 專用間距 (基於現有系統)
$dashboard-section-gap: vars.$spacing-lg; // 24px
$dashboard-card-padding: vars.$spacing-lg; // 24px
$dashboard-card-gap: vars.$spacing-md; // 16px
$dashboard-stat-gap: 20px;

// 響應式間距 (基於現有系統)
$dashboard-mobile-padding: vars.$spacing-md; // 16px
$dashboard-tablet-padding: 20px;
$dashboard-desktop-padding: vars.$spacing-lg; // 24px

// Dashboard 卡片陰影 (基於現有系統)
$dashboard-shadow-light: vars.$shadow-light;
$dashboard-shadow-hover: vars.$shadow-base;
$dashboard-shadow-active: vars.$shadow-dark;
```

### 整合現有系統

更新 `src/styles/index.scss` 以包含新的 dashboard 樣式：

```scss
// 現有引入...
@import './variables';
@import './mixins';
@import './utilities';
@import './responsive';

// 新增 dashboard 樣式
@import './dashboard-tokens';
@import './dashboard';
```

## Responsive Design

### 斷點系統

- **Mobile**: `< 768px`
  - 單欄佈局
  - 統計卡片垂直堆疊
  - 簡化操作按鈕

- **Tablet**: `768px - 1024px`
  - 兩欄佈局
  - 統計卡片 2×2 網格
  - 保持主要功能

- **Desktop**: `> 1024px`
  - 多欄佈局
  - 統計卡片水平排列
  - 完整功能展示

### 佈局適配

```scss
.dashboard-container {
  max-width: 1400px;
  margin: 0 auto;
  padding: $dashboard-desktop-padding;

  @include media-down(lg) {
    padding: $dashboard-tablet-padding;
  }

  @include media-down(md) {
    padding: $dashboard-mobile-padding;
  }
}

.dashboard-grid {
  display: grid;
  gap: $dashboard-section-gap;
  
  // Desktop: 3 columns
  grid-template-columns: 2fr 1fr;
  
  @include media-down(lg) {
    // Tablet: 2 columns
    grid-template-columns: 1fr 1fr;
  }
  
  @include media-down(md) {
    // Mobile: 1 column
    grid-template-columns: 1fr;
  }
}
```

## Implementation Phases

### Phase 1: 設計系統基礎
- 在 `src/styles/` 新增 `dashboard-tokens.scss` 和 `dashboard.scss`
- 在 `src/components/common/` 新增 `dashboard/` 資料夾
- 創建基礎組件 (DashboardCard, StatCard, QuickActions, EmptyState)
- 在 `src/composables/` 新增 `useDashboard.js`
- 更新 `src/components/common/index.js` 匯出新組件

### Phase 2: 會員 Dashboard 重構
- 重構 `src/views/member/dashboard/MemberDashboard.vue`
- 重構 `src/components/member/layout/MemberLayout.vue` 的間距
- 應用新的設計系統和組件
- 實現統一的載入和錯誤狀態

### Phase 3: 管理員 Dashboard 重構
- 重構 `src/views/admin/dashboard/Dashboard.vue`
- 重構 `src/views/admin/AdminLayout.vue` 的間距
- 應用相同的設計系統
- 保持功能完整性，確保主題一致性

### Phase 4: 測試和優化
- 進行視覺回歸測試
- 性能優化
- 可訪問性改進
- 更新相關的 Storybook 文件 (如果有的話)

## Migration Strategy

### 漸進式遷移

1. **向後兼容**: 新組件與現有代碼共存
2. **逐步替換**: 按頁面/功能模組逐步遷移
3. **測試驗證**: 每個階段都進行充分測試
4. **用戶反饋**: 收集用戶使用反饋並持續改進

### 風險控制

- **功能回退**: 保留舊版本作為備用
- **A/B 測試**: 部分用戶先體驗新版本
- **監控告警**: 實時監控頁面性能和錯誤率