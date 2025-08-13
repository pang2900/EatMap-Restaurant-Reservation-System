# 組件遷移指南

本文件記錄了組件重構過程中的遷移對照表，幫助開發者更新 import 路徑。

## 遷移對照表

### 通用組件 (Common Components)

| 舊路徑 | 新路徑 | 狀態 |
|--------|--------|------|
| `@/components/NavBar.vue` | `@/components/common/layout/NavBar.vue` | ✅ 已遷移 |
| `@/components/FooterComponent.vue` | `@/components/common/layout/FooterComponent.vue` | ✅ 已遷移 |
| `@/components/reservation/ReservationForm.vue` | `@/components/common/reservation/ReservationForm.vue` | ✅ 已遷移 |
| `@/components/Comment.vue` | `@/components/common/Comment.vue` | ✅ 已遷移 |
| `@/components/GoogleLoginButton.vue` | `@/components/common/auth/GoogleLoginButton.vue` | ✅ 已遷移 |
| `@/components/MaptilerComponent.vue` | `@/components/common/map/MaptilerComponent.vue` | ✅ 已遷移 |
| `@/components/NotificationBell.vue` | `@/components/common/notifications/NotificationBell.vue` | ✅ 已遷移 |
| `@/components/NotificationButton.vue` | `@/components/common/notifications/NotificationButton.vue` | ✅ 已遷移 |
| `@/components/NotificationPreview.vue` | `@/components/common/notifications/NotificationPreview.vue` | ✅ 已遷移 |
| `@/components/PublishToggle.vue` | `@/components/common/controls/PublishToggle.vue` | ✅ 已遷移 |
| `@/components/ReservationComponent.vue` | `@/components/common/reservation/ReservationComponent.vue` | ✅ 已遷移 |

### 客戶組件 (Customer Components)

| 舊路徑 | 新路徑 | 狀態 |
|--------|--------|------|
| `@/components/HeroesComponent.vue` | `@/components/customer/HeroesComponent.vue` | ✅ 已遷移 |
| `@/components/PopularRestaurantComponent.vue` | `@/components/customer/PopularRestaurantComponent.vue` | ✅ 已遷移 |
| `@/components/SearchLocationComponent.vue` | `@/components/customer/search-filters/SearchLocationComponent.vue` | ✅ 已遷移 |
| `@/components/RestaurantInfoComponent.vue` | `@/components/customer/RestaurantInfoComponent.vue` | ✅ 已遷移 |

### 待遷移組件

| 舊路徑 | 建議新路徑 | 分類 |
|--------|------------|------|
| （全部已遷移） | | |

## 使用索引檔案簡化 Import

### 通用組件
```javascript
// 舊方式
import NavBar from '@/components/common/layout/NavBar.vue';
import FooterComponent from '@/components/common/layout/FooterComponent.vue';

// 新方式 (推薦)
import { NavBar, FooterComponent } from '@/components/common';
```

### 客戶組件
```javascript
// 舊方式
import HeroesComponent from '@/components/customer/HeroesComponent.vue';
import RestaurantCard from '@/components/customer/restaurant-card/RestaurantCard.vue';

// 新方式 (推薦)
import { HeroesComponent, RestaurantCard } from '@/components/customer';
```

## 更新步驟

1. **檢查依賴**: 使用 `grep -r "舊路徑" src/` 找出所有使用舊路徑的檔案
2. **更新 Import**: 將 import 語句更新為新路徑
3. **測試功能**: 確保組件功能正常
4. **刪除舊檔案**: 確認無其他依賴後刪除舊檔案

## 注意事項

- 更新 import 路徑時請同時檢查組件的依賴關係
- 某些組件可能需要更新內部的 import 路徑
- 建議使用索引檔案來簡化 import 語句
- 遷移完成後記得更新相關文件

## 新的目錄結構

```
src/components/
├── common/                 # 全系統共用組件
│   ├── layout/            # 佈局組件
│   ├── forms/             # 表單組件
│   ├── tables/            # 表格組件
│   ├── charts/            # 圖表組件
│   ├── modals/            # 對話框組件
│   ├── reservation/       # 預約組件
│   ├── auth/              # 認證組件
│   ├── notifications/     # 通知組件
│   ├── map/               # 地圖組件
│   └── controls/          # 控制項組件
├── admin/                 # 系統管理員專用組件
├── restaurantAdmin/       # 餐廳管理者專用組件
├── member/                # 會員專用組件
└── customer/              # 訪客專用組件
    ├── restaurant-card/   # 餐廳卡片
    └── search-filters/    # 搜尋篩選
```