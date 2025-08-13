# Requirements Document

## Introduction

本規格旨在重構 EatMap 前端應用的多角色系統架構，改善現有的檔案結構、路由權限設計、組件共享策略和狀態管理。目標是建立一個更清晰、可維護且可擴展的角色權限系統，支援系統管理員(ADMIN)、餐廳管理者(RESTAURANT_ADMIN)、註冊會員(MEMBER)和未註冊訪客(CUSTOMER)四種角色。

## Requirements

### Requirement 1

**User Story:** 作為開發者，我希望有一個清晰的檔案結構，讓每個角色的功能模組都有明確的組織方式，以便於維護和擴展。

#### Acceptance Criteria

1. WHEN 檢視 src/views/ 目錄 THEN 系統 SHALL 包含 admin/、member/、restaurantAdmin/、customer/ 和 shared/ 五個主要目錄
2. WHEN 檢視 admin/ 目錄 THEN 系統 SHALL 包含 dashboard/、users/、restaurants/、system/ 和 reports/ 子目錄
3. WHEN 檢視 restaurantAdmin/ 目錄 THEN 系統 SHALL 包含 dashboard/、menu/、reservations/、tables/、reviews/、staff/、analytics/ 和 settings/ 子目錄
4. WHEN 檢視 member/ 目錄 THEN 系統 SHALL 包含現有的 dashboard/、reservations/、profile/ 和新增的 restaurant-apply/ 子目錄
5. WHEN 檢視 customer/ 目錄 THEN 系統 SHALL 包含 browse/、search/、restaurant-detail/ 和 auth/ 子目錄

### Requirement 2

**User Story:** 作為系統架構師，我希望有一個基於角色的路由權限系統，確保不同角色只能訪問其授權的功能頁面。

#### Acceptance Criteria

1. WHEN 用戶嘗試訪問需要認證的路由 THEN 系統 SHALL 檢查用戶的登入狀態
2. WHEN 用戶嘗試訪問特定角色的路由 THEN 系統 SHALL 驗證用戶是否具有相應的角色權限
3. WHEN 未授權用戶嘗試訪問受保護的路由 THEN 系統 SHALL 重定向到 /unauthorized 頁面
4. WHEN ADMIN 角色用戶訪問 /admin 路由 THEN 系統 SHALL 允許訪問所有管理功能
5. WHEN RESTAURANT_ADMIN 角色用戶訪問 /restaurant-admin 路由 THEN 系統 SHALL 允許訪問餐廳管理功能
6. WHEN MEMBER 角色用戶訪問 /member 路由 THEN 系統 SHALL 允許訪問會員功能
7. WHEN CUSTOMER 角色用戶訪問 /browse 路由 THEN 系統 SHALL 允許訪問瀏覽功能且不需要登入

### Requirement 3

**User Story:** 作為開發者，我希望有一個分層的組件共享策略，讓不同角色可以重用適當的組件，同時保持功能的獨立性。

#### Acceptance Criteria

1. WHEN 檢視 src/components/ 目錄 THEN 系統 SHALL 包含 common/、admin/、restaurantAdmin/、member/ 和 customer/ 五個主要目錄
2. WHEN 任何角色需要使用基礎組件 THEN 系統 SHALL 從 common/ 目錄提供 forms/、tables/、charts/ 和 modals/ 組件
3. WHEN 系統管理員需要專用組件 THEN 系統 SHALL 從 admin/ 目錄提供 user-management/、approval-workflow/ 和 system-monitoring/ 組件
4. WHEN 餐廳管理者需要專用組件 THEN 系統 SHALL 從 restaurantAdmin/ 目錄提供 menu-editor/、reservation-calendar/、table-layout/、staff-scheduler/ 和 analytics-widgets/ 組件
5. WHEN 會員需要專用組件 THEN 系統 SHALL 從 member/ 目錄提供 dashboard/ 和 layout/ 組件
6. WHEN 訪客需要專用組件 THEN 系統 SHALL 從 customer/ 目錄提供 restaurant-card/、search-filters/ 和 booking-form/ 組件

### Requirement 4

**User Story:** 作為開發者，我希望有一個分層的狀態管理系統，讓每個角色的狀態都有獨立的管理模組。

#### Acceptance Criteria

1. WHEN 檢視 store/modules/ 目錄 THEN 系統 SHALL 包含 auth.js 和各角色專用的狀態模組目錄
2. WHEN 系統需要管理認證狀態 THEN 系統 SHALL 使用 auth.js 模組處理所有角色的認證邏輯
3. WHEN 系統管理員需要狀態管理 THEN 系統 SHALL 使用 admin/ 目錄下的 users.js、restaurants.js 和 system.js 模組
4. WHEN 餐廳管理者需要狀態管理 THEN 系統 SHALL 使用 restaurantAdmin/ 目錄下的 menu.js、reservations.js、tables.js、staff.js 和 analytics.js 模組
5. WHEN 會員需要狀態管理 THEN 系統 SHALL 使用 member/ 目錄下的 profile.js 和 applications.js 模組
6. WHEN 訪客需要狀態管理 THEN 系統 SHALL 使用 customer/ 目錄下的 browse.js 和 booking.js 模組

### Requirement 5

**User Story:** 作為會員，我希望能夠申請成為餐廳管理者，並在審核通過後獲得相應的權限和功能訪問。

#### Acceptance Criteria

1. WHEN 會員訪問 /member/restaurant-apply THEN 系統 SHALL 顯示餐廳申請表單
2. WHEN 會員提交餐廳申請 THEN 系統 SHALL 將申請資料發送給系統管理員審核
3. WHEN 系統管理員在 /admin/restaurants 審核申請 THEN 系統 SHALL 提供批准或拒絕的選項
4. WHEN 申請被批准 THEN 系統 SHALL 將用戶角色更新為 RESTAURANT_ADMIN
5. WHEN 用戶獲得 RESTAURANT_ADMIN 權限 THEN 系統 SHALL 允許訪問 /restaurant-admin 路由下的所有功能
6. WHEN RESTAURANT_ADMIN 用戶登入 THEN 系統 SHALL 在會員中心提供切換到餐廳管理模式的選項

### Requirement 6

**User Story:** 作為系統架構師，我希望有一個階層式的權限系統，確保高權限角色可以訪問低權限角色的功能。

#### Acceptance Criteria

1. WHEN 系統檢查權限 THEN 系統 SHALL 使用階層式權限模型：CUSTOMER(0) < MEMBER(1) < RESTAURANT_ADMIN(2) < ADMIN(3)
2. WHEN ADMIN 角色用戶訪問任何路由 THEN 系統 SHALL 允許訪問所有功能
3. WHEN RESTAURANT_ADMIN 角色用戶訪問 MEMBER 或 CUSTOMER 功能 THEN 系統 SHALL 允許訪問
4. WHEN MEMBER 角色用戶訪問 CUSTOMER 功能 THEN 系統 SHALL 允許訪問
5. WHEN 低權限角色嘗試訪問高權限功能 THEN 系統 SHALL 拒絕訪問並重定向到適當的錯誤頁面

### Requirement 7

**User Story:** 作為開發者，我希望重構過程能夠保持現有功能的完整性，確保不會破壞現有的用戶體驗。

#### Acceptance Criteria

1. WHEN 重構完成後 THEN 系統 SHALL 保持所有現有功能的正常運作
2. WHEN 現有用戶登入 THEN 系統 SHALL 根據其角色正確重定向到相應的儀表板
3. WHEN 重構過程中 THEN 系統 SHALL 保持 API 調用的一致性
4. WHEN 重構完成後 THEN 系統 SHALL 通過所有現有的測試案例
5. WHEN 用戶使用現有功能 THEN 系統 SHALL 提供與重構前相同的用戶體驗