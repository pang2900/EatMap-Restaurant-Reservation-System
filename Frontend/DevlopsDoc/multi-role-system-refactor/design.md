# Design Document

## Overview

本設計文件詳細說明 EatMap 前端多角色系統重構的技術架構和實施方案。重構將現有的角色系統從分散式結構改為統一的階層式架構，提供更清晰的檔案組織、更強健的權限控制和更好的可維護性。

重構的核心目標是建立一個可擴展的多角色系統，支援四種主要角色：
- **CUSTOMER** (訪客) - 瀏覽和搜尋餐廳
- **MEMBER** (註冊會員) - 預約管理和個人資料
- **RESTAURANT_ADMIN** (餐廳管理者) - 餐廳營運管理
- **ADMIN** (系統管理員) - 平台管理和審核

## Architecture

### 系統架構圖

```mermaid
graph TB
    subgraph "Frontend Architecture"
        subgraph "Views Layer"
            A[admin/] --> A1[dashboard/]
            A --> A2[users/]
            A --> A3[restaurants/]
            A --> A4[system/]
            A --> A5[reports/]
            
            M[member/] --> M1[dashboard/]
            M --> M2[reservations/]
            M --> M3[profile/]
            M --> M4[restaurant-apply/]
            
            R[restaurantAdmin/] --> R1[dashboard/]
            R --> R2[menu/]
            R --> R3[reservations/]
            R --> R4[tables/]
            R --> R5[staff/]
            R --> R6[analytics/]
            
            C[customer/] --> C1[browse/]
            C --> C2[search/]
            C --> C3[restaurant-detail/]
            C --> C4[auth/]
            
            S[shared/] --> S1[error/]
            S --> S2[loading/]
            S --> S3[maintenance/]
        end
        
        subgraph "Components Layer"
            CC[common/] --> CC1[forms/]
            CC --> CC2[tables/]
            CC --> CC3[charts/]
            CC --> CC4[modals/]
            
            AC[admin/] --> AC1[user-management/]
            AC --> AC2[approval-workflow/]
            
            RC[restaurantAdmin/] --> RC1[menu-editor/]
            RC --> RC2[reservation-calendar/]
            RC --> RC3[table-layout/]
            
            MC[member/] --> MC1[dashboard/]
            MC --> MC2[layout/]
            
            CUC[customer/] --> CUC1[restaurant-card/]
            CUC --> CUC2[search-filters/]
        end
        
        subgraph "State Management"
            AUTH[auth.js]
            ADMIN_STORE[admin/]
            REST_STORE[restaurantAdmin/]
            MEM_STORE[member/]
            CUST_STORE[customer/]
        end
        
        subgraph "Router & Guards"
            ROUTER[Router]
            GUARDS[Route Guards]
            PERMS[Permission System]
        end
    end
    
    AUTH --> GUARDS
    GUARDS --> PERMS
    PERMS --> ROUTER
```

### 權限階層架構

```mermaid
graph TD
    ADMIN[ADMIN - Level 3] --> RESTAURANT_ADMIN[RESTAURANT_ADMIN - Level 2]
    RESTAURANT_ADMIN --> MEMBER[MEMBER - Level 1]
    MEMBER --> CUSTOMER[CUSTOMER - Level 0]
    
    ADMIN -.-> |可訪問所有功能| ALL[All Features]
    RESTAURANT_ADMIN -.-> |可訪問會員和訪客功能| MEM_CUST[Member + Customer Features]
    MEMBER -.-> |可訪問訪客功能| CUST_FEAT[Customer Features]
    CUSTOMER -.-> |僅訪客功能| PUBLIC[Public Features]
```

## Components and Interfaces

### 檔案結構重組

#### 新的 Views 結構
```
src/views/
├── admin/                    # 系統管理員專區
│   ├── dashboard/
│   │   └── Dashboard.vue
│   ├── users/
│   │   ├── UserManagement.vue
│   │   ├── UserDetail.vue
│   │   └── UserPermissions.vue
│   ├── restaurants/
│   │   ├── RestaurantApproval.vue
│   │   ├── RestaurantList.vue
│   │   └── RestaurantDetail.vue
│   ├── system/
│   │   ├── SystemSettings.vue
│   │   ├── SystemLogs.vue
│   │   └── SystemMonitoring.vue
│   └── reports/
│       ├── UserReports.vue
│       ├── ReservationReports.vue
│       └── RevenueReports.vue
│
├── member/                   # 註冊會員專區 (保持現有結構)
│   ├── dashboard/
│   ├── reservations/
│   ├── profile/
│   └── restaurant-apply/     # 新增：餐廳申請流程
│       ├── ApplicationForm.vue
│       ├── ApplicationStatus.vue
│       └── ApplicationHistory.vue
│
├── restaurantAdmin/          # 餐廳管理者專區 (重新命名和擴展)
│   ├── dashboard/
│   │   └── Dashboard.vue
│   ├── menu/
│   │   ├── MenuManagement.vue
│   │   ├── MenuEditor.vue
│   │   └── MenuCategories.vue
│   ├── reservations/
│   │   ├── ReservationManagement.vue
│   │   ├── ReservationCalendar.vue
│   │   └── ReservationSettings.vue
│   ├── tables/
│   │   ├── TableManagement.vue
│   │   ├── TableLayout.vue
│   │   └── TableSettings.vue
│   ├── reviews/
│   │   ├── ReviewManagement.vue
│   │   └── ReviewResponses.vue
│   ├── staff/
│   │   ├── StaffManagement.vue
│   │   ├── StaffSchedule.vue
│   │   └── StaffPermissions.vue
│   ├── analytics/
│   │   ├── BusinessAnalytics.vue
│   │   ├── ReservationAnalytics.vue
│   │   └── RevenueAnalytics.vue
│   └── settings/
│       ├── RestaurantSettings.vue
│       ├── BusinessHours.vue
│       └── ContactInfo.vue
│
├── customer/                 # 未註冊訪客專區
│   ├── browse/
│   │   ├── RestaurantList.vue
│   │   ├── RestaurantGrid.vue
│   │   └── RestaurantMap.vue
│   ├── search/
│   │   ├── SearchPage.vue
│   │   ├── SearchFilters.vue
│   │   └── SearchResults.vue
│   ├── restaurant-detail/
│   │   ├── RestaurantDetail.vue
│   │   ├── RestaurantInfo.vue
│   │   ├── RestaurantMenu.vue
│   │   └── RestaurantReviews.vue
│   └── auth/
│       ├── LoginPrompt.vue
│       ├── RegisterPrompt.vue
│       └── AuthBenefits.vue
│
└── shared/                   # 共用頁面
    ├── error/
    │   ├── NotFound.vue
    │   ├── Unauthorized.vue
    │   └── ServerError.vue
    ├── loading/
    │   ├── PageLoading.vue
    │   └── ComponentLoading.vue
    └── maintenance/
        └── MaintenancePage.vue
```

#### 新的 Components 結構
```
src/components/
├── common/                   # 全系統共用組件
│   ├── forms/
│   │   ├── BaseForm.vue
│   │   ├── FormField.vue
│   │   ├── FormValidation.vue
│   │   └── FormActions.vue
│   ├── tables/
│   │   ├── DataTable.vue
│   │   ├── TablePagination.vue
│   │   ├── TableFilters.vue
│   │   └── TableActions.vue
│   ├── charts/
│   │   ├── LineChart.vue
│   │   ├── BarChart.vue
│   │   ├── PieChart.vue
│   │   └── ChartContainer.vue
│   └── modals/
│       ├── BaseModal.vue
│       ├── ConfirmModal.vue
│       └── InfoModal.vue
│
├── admin/                    # 系統管理員專用組件
│   ├── user-management/
│   │   ├── UserTable.vue
│   │   ├── UserForm.vue
│   │   └── UserPermissionEditor.vue
│   ├── approval-workflow/
│   │   ├── ApprovalQueue.vue
│   │   ├── ApprovalCard.vue
│   │   └── ApprovalActions.vue
│   └── system-monitoring/
│       ├── SystemMetrics.vue
│       ├── LogViewer.vue
│       └── AlertPanel.vue
│
├── restaurantAdmin/          # 餐廳管理專用組件
│   ├── menu-editor/
│   │   ├── MenuItemEditor.vue
│   │   ├── CategoryManager.vue
│   │   └── PriceManager.vue
│   ├── reservation-calendar/
│   │   ├── CalendarView.vue
│   │   ├── TimeSlotManager.vue
│   │   └── BookingOverview.vue
│   ├── table-layout/
│   │   ├── TableLayoutEditor.vue
│   │   ├── TableStatusIndicator.vue
│   │   └── SeatingChart.vue
│   ├── staff-scheduler/
│   │   ├── StaffSchedule.vue
│   │   ├── ShiftManager.vue
│   │   └── StaffAvailability.vue
│   └── analytics-widgets/
│       ├── RevenueWidget.vue
│       ├── BookingTrendsWidget.vue
│       └── CustomerInsightsWidget.vue
│
├── member/                   # 會員專用組件
│   ├── dashboard/
│   │   ├── MemberDashboard.vue
│   │   ├── QuickActions.vue
│   │   └── RecentActivity.vue
│   └── layout/
│       ├── MemberSidebar.vue
│       ├── MemberHeader.vue
│       └── MemberNavigation.vue
│
└── customer/                 # 訪客專用組件
    ├── restaurant-card/
    │   ├── RestaurantCard.vue
    │   ├── RestaurantPreview.vue
    │   └── RestaurantRating.vue
    ├── search-filters/
    │   ├── LocationFilter.vue
    │   ├── CuisineFilter.vue
    │   ├── PriceFilter.vue
    │   └── AvailabilityFilter.vue
    └── booking-form/
        ├── GuestBookingForm.vue
        ├── DateTimePicker.vue
        └── PartySize.vue
```

### 路由系統重構

#### 新的路由配置
```javascript
// router/index.js
const routes = [
  // 公開路由 - 不需要認證
  {
    path: '/',
    name: 'Home',
    component: Home
  },
  
  // 訪客路由 - 不需要認證，但有特定佈局
  {
    path: '/browse',
    component: CustomerLayout,
    meta: { role: 'CUSTOMER' },
    children: [
      {
        path: 'restaurants',
        name: 'BrowseRestaurants',
        component: () => import('@/views/customer/browse/RestaurantList.vue')
      },
      {
        path: 'search',
        name: 'SearchRestaurants',
        component: () => import('@/views/customer/search/SearchPage.vue')
      },
      {
        path: 'restaurant/:id',
        name: 'RestaurantDetail',
        component: () => import('@/views/customer/restaurant-detail/RestaurantDetail.vue'),
        props: true
      }
    ]
  },
  
  // 會員路由 - 需要 MEMBER 權限
  {
    path: '/member',
    component: MemberLayout,
    meta: { requiresAuth: true, role: 'MEMBER' },
    children: [
      {
        path: 'dashboard',
        name: 'MemberDashboard',
        component: () => import('@/views/member/dashboard/MemberCenter.vue')
      },
      {
        path: 'restaurant-apply',
        name: 'RestaurantApplication',
        component: () => import('@/views/member/restaurant-apply/ApplicationForm.vue')
      },
      // ... 其他會員路由
    ]
  },
  
  // 餐廳管理者路由 - 需要 RESTAURANT_ADMIN 權限
  {
    path: '/restaurant-admin',
    component: RestaurantAdminLayout,
    meta: { requiresAuth: true, role: 'RESTAURANT_ADMIN' },
    children: [
      {
        path: 'dashboard',
        name: 'RestaurantAdminDashboard',
        component: () => import('@/views/restaurantAdmin/dashboard/Dashboard.vue')
      },
      {
        path: 'menu',
        name: 'MenuManagement',
        component: () => import('@/views/restaurantAdmin/menu/MenuManagement.vue')
      },
      {
        path: 'reservations',
        name: 'ReservationManagement',
        component: () => import('@/views/restaurantAdmin/reservations/ReservationManagement.vue')
      },
      // ... 其他餐廳管理路由
    ]
  },
  
  // 系統管理員路由 - 需要 ADMIN 權限
  {
    path: '/admin',
    component: AdminLayout,
    meta: { requiresAuth: true, role: 'ADMIN' },
    children: [
      {
        path: 'dashboard',
        name: 'AdminDashboard',
        component: () => import('@/views/admin/dashboard/Dashboard.vue')
      },
      {
        path: 'users',
        name: 'UserManagement',
        component: () => import('@/views/admin/users/UserManagement.vue')
      },
      {
        path: 'restaurants',
        name: 'RestaurantApproval',
        component: () => import('@/views/admin/restaurants/RestaurantApproval.vue')
      },
      // ... 其他管理員路由
    ]
  }
];
```

#### 權限守衛系統
```javascript
// middleware/auth.js
export const roleGuard = (to, from, next) => {
  const authStore = useAuthStore();
  const userRole = authStore.userRole;
  const requiredRole = to.meta.role;
  
  // 檢查認證狀態
  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    authStore.redirectUrl = to.fullPath;
    return next({ name: 'Login' });
  }
  
  // 檢查角色權限
  if (requiredRole && !hasPermission(userRole, requiredRole)) {
    return next({ name: 'Unauthorized' });
  }
  
  next();
};

// 階層式權限檢查
function hasPermission(userRole, requiredRole) {
  const roleHierarchy = {
    'CUSTOMER': 0,
    'MEMBER': 1,
    'RESTAURANT_ADMIN': 2,
    'ADMIN': 3
  };
  
  const userLevel = roleHierarchy[userRole] || 0;
  const requiredLevel = roleHierarchy[requiredRole] || 0;
  
  return userLevel >= requiredLevel;
}
```

## Data Models

### 用戶角色模型
```javascript
// models/User.js
export class User {
  constructor(data) {
    this.id = data.id;
    this.email = data.email;
    this.name = data.name;
    this.roles = data.roles || ['CUSTOMER'];
    this.permissions = data.permissions || [];
    this.profile = data.profile || {};
    this.createdAt = data.createdAt;
    this.updatedAt = data.updatedAt;
  }
  
  // 權限檢查方法
  hasRole(role) {
    return this.roles.includes(role);
  }
  
  hasPermission(permission) {
    return this.permissions.includes(permission);
  }
  
  // 獲取最高權限等級
  getHighestRoleLevel() {
    const roleHierarchy = {
      'CUSTOMER': 0,
      'MEMBER': 1,
      'RESTAURANT_ADMIN': 2,
      'ADMIN': 3
    };
    
    return Math.max(...this.roles.map(role => roleHierarchy[role] || 0));
  }
  
  // 檢查是否可以訪問特定角色的功能
  canAccessRole(targetRole) {
    const roleHierarchy = {
      'CUSTOMER': 0,
      'MEMBER': 1,
      'RESTAURANT_ADMIN': 2,
      'ADMIN': 3
    };
    
    const userLevel = this.getHighestRoleLevel();
    const targetLevel = roleHierarchy[targetRole] || 0;
    
    return userLevel >= targetLevel;
  }
}
```

### 餐廳申請模型
```javascript
// models/RestaurantApplication.js
export class RestaurantApplication {
  constructor(data) {
    this.id = data.id;
    this.userId = data.userId;
    this.restaurantName = data.restaurantName;
    this.businessLicense = data.businessLicense;
    this.address = data.address;
    this.phone = data.phone;
    this.description = data.description;
    this.documents = data.documents || [];
    this.status = data.status || 'PENDING'; // PENDING, APPROVED, REJECTED
    this.reviewNotes = data.reviewNotes;
    this.reviewedBy = data.reviewedBy;
    this.reviewedAt = data.reviewedAt;
    this.createdAt = data.createdAt;
    this.updatedAt = data.updatedAt;
  }
  
  // 狀態檢查方法
  isPending() {
    return this.status === 'PENDING';
  }
  
  isApproved() {
    return this.status === 'APPROVED';
  }
  
  isRejected() {
    return this.status === 'REJECTED';
  }
  
  // 獲取狀態顯示文字
  getStatusText() {
    const statusMap = {
      'PENDING': '審核中',
      'APPROVED': '已通過',
      'REJECTED': '已拒絕'
    };
    return statusMap[this.status] || '未知狀態';
  }
}
```

## Error Handling

### 統一錯誤處理系統

#### 錯誤類型定義
```javascript
// utils/errors.js
export class AuthenticationError extends Error {
  constructor(message = '認證失敗') {
    super(message);
    this.name = 'AuthenticationError';
    this.code = 'AUTH_FAILED';
  }
}

export class AuthorizationError extends Error {
  constructor(message = '權限不足') {
    super(message);
    this.name = 'AuthorizationError';
    this.code = 'PERMISSION_DENIED';
  }
}

export class ValidationError extends Error {
  constructor(message = '資料驗證失敗', fields = {}) {
    super(message);
    this.name = 'ValidationError';
    this.code = 'VALIDATION_FAILED';
    this.fields = fields;
  }
}

export class NetworkError extends Error {
  constructor(message = '網路連線錯誤') {
    super(message);
    this.name = 'NetworkError';
    this.code = 'NETWORK_ERROR';
  }
}
```

#### 全域錯誤處理器
```javascript
// utils/errorHandler.js
import { ElMessage, ElNotification } from 'element-plus';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';

export class ErrorHandler {
  static handle(error, context = '') {
    console.error(`[${context}]`, error);
    
    switch (error.constructor) {
      case AuthenticationError:
        this.handleAuthError(error);
        break;
      case AuthorizationError:
        this.handleAuthzError(error);
        break;
      case ValidationError:
        this.handleValidationError(error);
        break;
      case NetworkError:
        this.handleNetworkError(error);
        break;
      default:
        this.handleGenericError(error);
    }
  }
  
  static handleAuthError(error) {
    const authStore = useAuthStore();
    const router = useRouter();
    
    ElMessage.error('登入已過期，請重新登入');
    authStore.logout();
    router.push({ name: 'Login' });
  }
  
  static handleAuthzError(error) {
    ElMessage.warning(error.message);
    // 可以選擇重定向到適當的頁面
  }
  
  static handleValidationError(error) {
    ElMessage.error(error.message);
    // 可以顯示具體的欄位錯誤
    if (error.fields) {
      Object.entries(error.fields).forEach(([field, message]) => {
        ElNotification.error({
          title: `${field} 錯誤`,
          message: message
        });
      });
    }
  }
  
  static handleNetworkError(error) {
    ElMessage.error('網路連線異常，請檢查網路設定');
  }
  
  static handleGenericError(error) {
    ElMessage.error(error.message || '發生未知錯誤');
  }
}

// API 攔截器中使用
api.interceptors.response.use(
  response => response,
  error => {
    const { status, data } = error.response || {};
    
    switch (status) {
      case 401:
        ErrorHandler.handle(new AuthenticationError(data?.message));
        break;
      case 403:
        ErrorHandler.handle(new AuthorizationError(data?.message));
        break;
      case 422:
        ErrorHandler.handle(new ValidationError(data?.message, data?.errors));
        break;
      default:
        ErrorHandler.handle(new NetworkError());
    }
    
    return Promise.reject(error);
  }
);
```

## Testing Strategy

### 測試架構設計

#### 單元測試策略
```javascript
// tests/unit/stores/auth.spec.js
import { describe, it, expect, beforeEach } from 'vitest';
import { setActivePinia, createPinia } from 'pinia';
import { useAuthStore } from '@/stores/auth';

describe('Auth Store', () => {
  beforeEach(() => {
    setActivePinia(createPinia());
  });
  
  describe('Role Permission System', () => {
    it('should correctly identify user roles', () => {
      const authStore = useAuthStore();
      authStore.user = {
        roles: ['MEMBER', 'RESTAURANT_ADMIN']
      };
      
      expect(authStore.hasRole('MEMBER')).toBe(true);
      expect(authStore.hasRole('RESTAURANT_ADMIN')).toBe(true);
      expect(authStore.hasRole('ADMIN')).toBe(false);
    });
    
    it('should check hierarchical permissions correctly', () => {
      const authStore = useAuthStore();
      authStore.user = {
        roles: ['RESTAURANT_ADMIN']
      };
      
      expect(authStore.canAccessRole('CUSTOMER')).toBe(true);
      expect(authStore.canAccessRole('MEMBER')).toBe(true);
      expect(authStore.canAccessRole('RESTAURANT_ADMIN')).toBe(true);
      expect(authStore.canAccessRole('ADMIN')).toBe(false);
    });
  });
});
```

#### 組件測試策略
```javascript
// tests/unit/components/common/forms/BaseForm.spec.js
import { describe, it, expect } from 'vitest';
import { mount } from '@vue/test-utils';
import BaseForm from '@/components/common/forms/BaseForm.vue';

describe('BaseForm Component', () => {
  it('should render form fields correctly', () => {
    const wrapper = mount(BaseForm, {
      props: {
        fields: [
          { name: 'email', type: 'email', label: 'Email', required: true },
          { name: 'password', type: 'password', label: 'Password', required: true }
        ]
      }
    });
    
    expect(wrapper.find('input[type="email"]').exists()).toBe(true);
    expect(wrapper.find('input[type="password"]').exists()).toBe(true);
  });
  
  it('should validate required fields', async () => {
    const wrapper = mount(BaseForm, {
      props: {
        fields: [
          { name: 'email', type: 'email', label: 'Email', required: true }
        ]
      }
    });
    
    await wrapper.find('form').trigger('submit');
    expect(wrapper.find('.error-message').exists()).toBe(true);
  });
});
```

#### 路由測試策略
```javascript
// tests/unit/router/guards.spec.js
import { describe, it, expect, beforeEach } from 'vitest';
import { createRouter, createWebHistory } from 'vue-router';
import { setActivePinia, createPinia } from 'pinia';
import { useAuthStore } from '@/stores/auth';
import { roleGuard } from '@/middleware/auth';

describe('Route Guards', () => {
  let router;
  let authStore;
  
  beforeEach(() => {
    setActivePinia(createPinia());
    authStore = useAuthStore();
    
    router = createRouter({
      history: createWebHistory(),
      routes: [
        {
          path: '/admin',
          meta: { requiresAuth: true, role: 'ADMIN' }
        },
        {
          path: '/member',
          meta: { requiresAuth: true, role: 'MEMBER' }
        }
      ]
    });
  });
  
  it('should redirect unauthenticated users to login', () => {
    const to = { meta: { requiresAuth: true, role: 'MEMBER' } };
    const from = {};
    const next = vi.fn();
    
    authStore.user = null;
    
    roleGuard(to, from, next);
    
    expect(next).toHaveBeenCalledWith({ name: 'Login' });
  });
  
  it('should allow access for users with sufficient permissions', () => {
    const to = { meta: { requiresAuth: true, role: 'MEMBER' } };
    const from = {};
    const next = vi.fn();
    
    authStore.user = { roles: ['RESTAURANT_ADMIN'] };
    
    roleGuard(to, from, next);
    
    expect(next).toHaveBeenCalledWith();
  });
});
```

### 整合測試策略

#### E2E 測試場景
```javascript
// tests/e2e/role-switching.spec.js
import { test, expect } from '@playwright/test';

test.describe('Role Switching Flow', () => {
  test('member can apply for restaurant admin role', async ({ page }) => {
    // 登入為會員
    await page.goto('/login');
    await page.fill('[data-testid="email"]', 'member@example.com');
    await page.fill('[data-testid="password"]', 'password');
    await page.click('[data-testid="login-button"]');
    
    // 導航到申請頁面
    await page.goto('/member/restaurant-apply');
    
    // 填寫申請表單
    await page.fill('[data-testid="restaurant-name"]', 'Test Restaurant');
    await page.fill('[data-testid="business-license"]', '12345678');
    await page.fill('[data-testid="address"]', 'Test Address');
    await page.fill('[data-testid="phone"]', '0912345678');
    
    // 提交申請
    await page.click('[data-testid="submit-application"]');
    
    // 驗證申請成功
    await expect(page.locator('[data-testid="success-message"]')).toBeVisible();
  });
  
  test('admin can approve restaurant applications', async ({ page }) => {
    // 登入為管理員
    await page.goto('/login');
    await page.fill('[data-testid="email"]', 'admin@example.com');
    await page.fill('[data-testid="password"]', 'password');
    await page.click('[data-testid="login-button"]');
    
    // 導航到審核頁面
    await page.goto('/admin/restaurants');
    
    // 找到待審核的申請
    const applicationRow = page.locator('[data-testid="application-row"]').first();
    await applicationRow.locator('[data-testid="approve-button"]').click();
    
    // 確認審核
    await page.click('[data-testid="confirm-approve"]');
    
    // 驗證審核成功
    await expect(page.locator('[data-testid="approval-success"]')).toBeVisible();
  });
});
```

### 測試配置

#### Vitest 配置
```javascript
// vitest.config.js
import { defineConfig } from 'vitest/config';
import vue from '@vitejs/plugin-vue';
import { fileURLToPath } from 'node:url';

export default defineConfig({
  plugins: [vue()],
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['./tests/setup.js']
  },
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url))
    }
  }
});
```

#### 測試設定檔
```javascript
// tests/setup.js
import { config } from '@vue/test-utils';
import ElementPlus from 'element-plus';

// 全域組件註冊
config.global.plugins = [ElementPlus];

// Mock localStorage
Object.defineProperty(window, 'localStorage', {
  value: {
    getItem: vi.fn(),
    setItem: vi.fn(),
    removeItem: vi.fn(),
    clear: vi.fn(),
  },
  writable: true,
});

// Mock router
vi.mock('vue-router', () => ({
  useRouter: () => ({
    push: vi.fn(),
    replace: vi.fn(),
    go: vi.fn(),
    back: vi.fn(),
    forward: vi.fn(),
  }),
  useRoute: () => ({
    params: {},
    query: {},
    path: '/',
  }),
}));
```

這個設計文件提供了完整的技術架構和實施細節，確保重構過程中的每個環節都有明確的指導原則和最佳實踐。