# API Process Flow (API 流程)

本文件描述了 EatMap 後端 API 的主要業務流程，以幫助理解不同 API 端點之間的協作關係。

## 1. 會員註冊與登入流程

```mermaid
graph TD
    A[用戶] -->|1. 選擇註冊方式| B{註冊方式}
    B -->|手機快速註冊| C[POST /api/member/registration/quick-register]
    B -->|Email/手機正式註冊| D[POST /api/member/registration/register]
    B -->|Google 登入/註冊| E[POST /api/auth/google]

    C -->|發送驗證碼| F[POST /api/member/verification/send-verification-code]
    D -->|發送驗證碼| F
    E -->|返回臨時 Token| G{臨時會員}

    F -->|2. 輸入驗證碼| H[POST /api/member/verification/verify-code]
    H -->|驗證成功，返回 JWT Token| I[已登入會員]

    G -->|3. 補齊資料並驗證手機| J[POST /api/member/registration/complete-social-registration]
    J -->|發送驗證碼| K[POST /api/member/verification/send-phone-verification]
    K -->|4. 輸入驗證碼| L[POST /api/member/verification/verify-phone]
    L -->|驗證成功，返回 JWT Token| I

    I -->|5. 登入| M[POST /api/member/auth/login]
    M -->|登入成功，返回 JWT Token| I

    I -->|6. 忘記密碼| N[POST /api/member/auth/forgot-password]
    N -->|發送重設碼| O[POST /api/member/auth/reset-password]
    O -->|重設成功| P[密碼已更新]
```

**流程說明:**

1.  **用戶選擇註冊方式：**
    *   **手機快速註冊 (`/api/member/registration/quick-register`):** 用戶提供手機號碼和暱稱，系統建立臨時會員，並發送驗證碼。
    *   **Email/手機正式註冊 (`/api/member/registration/register`):** 用戶提供 Email/手機、密碼和暱稱，系統建立會員，並發送驗證碼。
    *   **Google 登入/註冊 (`/api/auth/google`):** 用戶透過 Google 帳號登入。如果是新用戶，系統會建立臨時會員並返回臨時 JWT Token；如果是現有用戶，則直接登入並返回 JWT Token。
2.  **驗證碼驗證 (`/api/member/verification/verify-code`):** 用戶輸入收到的驗證碼進行驗證。成功後，會員狀態會更新，並返回正式的 JWT Token，實現自動登入。
3.  **臨時會員補齊資料 (`/api/member/registration/complete-social-registration`):** 針對透過社群登入的臨時會員，需要補齊手機號碼和暱稱。系統會發送手機驗證碼。
4.  **手機驗證 (`/api/member/verification/verify-phone`):** 臨時會員輸入手機驗證碼，成功後升級為正式會員，並返回 JWT Token。
5.  **登入 (`/api/member/auth/login`):** 已註冊會員使用帳號和密碼登入，獲取 JWT Token。
6.  **忘記密碼 (`/api/member/auth/forgot-password` -> `/api/member/auth/reset-password`):** 用戶請求重設密碼，系統發送驗證碼。用戶使用驗證碼和新密碼重設。

## 2. 餐廳預約流程

```mermaid
graph TD
    A[用戶] -->|1. 查詢餐廳列表| B[GET /api/Restaurants]
    B -->|2. 選擇餐廳，查詢詳細資訊| C[GET /api/Restaurants/{id}]
    C -->|3. 選擇日期，查詢可用時段| D[GET /api/Restaurants/{restaurantId}/available-slots]
    D -->|4. 選擇時段、人數，提交預約| E[POST /api/reservations]
    E -->|5. 預約成功，返回預約資訊| F{預約成功}
    F -->|6. (可選) 支付訂金| G[POST /api/payment/create-order]
    G -->|7. 重定向至綠界付款頁面| H[GET /api/payment/redirect/{paymentId}]
    H -->|8. 綠界回調通知| I[POST /api/payment/webhook/ecpay]
    I -->|9. 更新預約支付狀態| J[預約支付完成]

    F -->|10. 查詢我的預約| K[GET /api/reservations]
    K -->|11. 查詢預約詳情| L[GET /api/reservations/{id}]
    L -->|12. 取消預約| M[DELETE /api/reservations/{id}]
    M -->|13. 預約取消成功| N[預約已取消]
```

**流程說明:**

1.  **查詢餐廳列表 (`/api/Restaurants`):** 用戶瀏覽所有餐廳的簡要資訊。
2.  **查詢餐廳詳細資訊 (`/api/Restaurants/{id}`):** 用戶選擇特定餐廳，查看其詳細資訊。
3.  **查詢可用時段 (`/api/Restaurants/{restaurantId}/available-slots`):** 用戶選擇預約日期，查詢該餐廳在該日期的所有可用預約時間槽。
4.  **提交預約 (`/api/reservations`):** 用戶選擇時間槽、輸入人數及其他資訊，提交預約請求。此 API 支援會員和非會員預約。
5.  **預約成功：** 後端處理預約，並返回預約成功資訊。
6.  **支付訂金 (`/api/payment/create-order`):** (可選) 如果預約需要支付訂金，用戶發起支付請求。
7.  **重定向至綠界付款頁面 (`/api/payment/redirect/{paymentId}`):** 後端生成綠界付款表單並重定向用戶到綠界金流頁面。
8.  **綠界回調通知 (`/api/payment/webhook/ecpay`):** 綠界金流服務在用戶完成支付後，會自動向後端發送回調通知。
9.  **更新預約支付狀態：** 後端接收到綠界回調後，更新預約的支付狀態。
10. **查詢我的預約 (`/api/reservations`):** 會員查詢自己所有預約的列表。
11. **查詢預約詳情 (`/api/reservations/{id}`):** 會員查詢特定預約的詳細資訊。
12. **取消預約 (`/api/reservations/{id}`):** 會員取消已建立的預約。
13. **預約取消成功：** 後端處理取消請求，並更新預約狀態。

## 3. 餐廳管理員操作流程

```mermaid
graph TD
    A[餐廳管理員] -->|1. 登入| B[POST /api/member/auth/login]
    B -->|登入成功，獲取 JWT Token| C[已登入餐廳管理員]

    C -->|2. 查詢我的餐廳可用時段| D[GET /api/restaurantmanager/restaurants/{restaurantId}/AvailableSlots]
    C -->|3. 查詢餐廳預約列表| E[GET /api/restaurant/reservations]
    E -->|4. 查詢特定預約詳情| F[GET /api/restaurant/reservations/{id}]
    E -->|5. 獲取餐廳預約統計| G[GET /api/restaurant/reservations/stats/daily]
    F -->|6. 更新預約狀態| H[PATCH /api/restaurant/reservations/{id}/status]
    H -->|7. 預約狀態更新成功| I[預約狀態已更新]
```

**流程說明:**

1.  **登入 (`/api/member/auth/login`):** 餐廳管理員使用其帳號登入，獲取 JWT Token。
2.  **查詢我的餐廳可用時段 (`/api/restaurantmanager/restaurants/{restaurantId}/AvailableSlots`):** 餐廳管理員查詢其所屬餐廳的可用預約時間槽。
3.  **查詢餐廳預約列表 (`/api/restaurant/reservations`):** 餐廳管理員查詢其所屬餐廳的所有預約列表，可進行篩選和分頁。
4.  **查詢特定預約詳情 (`/api/restaurant/reservations/{id}`):** 餐廳管理員查詢特定預約的詳細資訊。
5.  **獲取餐廳預約統計 (`/api/restaurant/reservations/stats/daily`):** 餐廳管理員獲取其所屬餐廳在特定日期的預約統計數據。
6.  **更新預約狀態 (`/api/restaurant/reservations/{id}/status`):** 餐廳管理員更新預約的狀態 (例如：確認、取消)。
7.  **預約狀態更新成功：** 後端處理更新請求，並返回成功訊息。

## 4. 系統管理員操作流程

```mermaid
graph TD
    A[系統管理員] -->|1. 登入| B[POST /api/member/auth/login]
    B -->|登入成功，獲取 JWT Token| C[已登入系統管理員]

    C -->|2. 獲取所有評論| D[GET /api/admin/comments]
    D -->|3. 刪除評論| E[DELETE /api/admin/comments/{id}]

    C -->|4. 賦予會員角色| F[POST /api/admin/member/assign-role]
    C -->|5. 獲取會員申訴列表| G[GET /api/admin/member/appeals]
    G -->|6. 獲取指定申訴詳情| H[GET /api/admin/member/appeals/{id}]
    H -->|7. 更新申訴狀態/回應| I[PUT /api/admin/member/appeals/{id}]

    C -->|8. 獲取黑名單列表| J[GET /api/admin/member/blacklists]
    J -->|9. 獲取指定黑名單記錄| K[GET /api/admin/member/blacklists/{id}]
    C -->|10. 加入黑名單| L[POST /api/admin/member/blacklists]
    K -->|11. 更新黑名單記錄| M[PUT /api/admin/member/blacklists/{id}]
    K -->|12. 移除黑名單| N[DELETE /api/admin/member/blacklists/{id}]

    C -->|13. 獲取所有會員列表| O[GET /api/admin/member]
    C -->|14. 發送推播通知| P[POST /api/admin/notifications/send-push]

    C -->|15. 新增積分交易| Q[POST /api/admin/points/transaction]
    C -->|16. 獲取積分排名| R[GET /api/admin/points/top-members-by-points]

    C -->|17. 獲取所有預約列表| S[GET /api/admin/reservations]
    S -->|18. 獲取特定預約詳情| T[GET /api/admin/reservations/{id}]
    S -->|19. 獲取系統預約統計| U[GET /api/admin/reservations/stats]
    T -->|20. 更新預約狀態| V[PATCH /api/admin/reservations/{id}/status]

    C -->|21. 獲取餐廳經理申請列表| W[GET /api/admin/restaurant-applications]
    W -->|22. 審核餐廳經理申請| X[PUT /api/admin/restaurant-applications/{id}/review]

    C -->|23. 獲取餐廳列表| Y[GET /api/admin/restaurants]
    C -->|24. 新增餐廳| Z[POST /api/admin/restaurants]
    Y -->|25. 更新餐廳資訊| AA[PUT /api/admin/restaurants/{id}]
    Y -->|26. 刪除餐廳| BB[DELETE /api/admin/restaurants/{id}]
    Y -->|27. 切換餐廳可見性| CC[PUT /api/admin/restaurants/my-restaurant/{restaurantId}/visibility]

    C -->|28. 創建角色| DD[POST /api/admin/roles]
    C -->|29. 更新角色| EE[PUT /api/admin/roles/{id}]
    C -->|30. 刪除角色| FF[DELETE /api/admin/roles/{id}]
    C -->|31. 分配角色給會員| GG[POST /api/admin/roles/assign]
    C -->|32. 從會員移除角色| HH[DELETE /api/admin/roles/unassign]

    C -->|33. 取得待遷移記錄數量| II[GET /api/DataMigration/pending-count]
    C -->|34. 執行資料遷移| JJ[POST /api/DataMigration/migrate-reservation-datetime]
    C -->|35. 驗證資料遷移| KK[GET /api/DataMigration/validate-migration]
    C -->|36. 取得遷移狀態| LL[GET /api/DataMigration/status]

    C -->|37. 獲取所有角色| MM[GET /api/Role]
    C -->|38. 獲取指定角色| NN[GET /api/Role/{id}]
    C -->|39. 獲取會員所有角色| OO[GET /api/Role/member/{memberId}/roles]

    C -->|40. 測試資料庫連線| PP[GET /api/Test/database-connection]
    C -->|41. 獲取資料庫所有資料表| QQ[GET /api/Test/tables]

    C -->|42. 測試錯誤處理| RR[GET /api/ErrorTest/...] 
```

**流程說明:**

系統管理員登入後，可以執行以下各模組的管理操作：

*   **評論管理:** 查詢所有評論、刪除評論。
*   **會員管理:** 賦予會員角色、管理會員申訴 (查詢、更新)、管理黑名單 (查詢、新增、更新、移除)、查詢所有會員列表。
*   **通知管理:** 發送推播通知給會員。
*   **積分管理:** 手動新增積分交易、查詢積分排名前 N 的會員。
*   **預約管理:** 查詢所有預約、查詢特定預約詳情、獲取系統預約統計、更新預約狀態。
*   **餐廳申請管理:** 查詢餐廳經理申請列表、審核餐廳經理申請。
*   **餐廳管理:** 查詢、新增、更新、刪除餐廳、切換餐廳可見性。
*   **角色管理:** 創建、更新、刪除角色、分配/移除會員角色。
*   **資料遷移:** 查詢待遷移數量、執行資料遷移、驗證遷移結果、查詢遷移狀態。
*   **角色查詢:** 查詢所有角色、指定角色、會員所有角色。
*   **測試工具:** 測試資料庫連線、獲取資料庫所有資料表、測試錯誤處理。
