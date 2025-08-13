# Controllers 結構分析與優化建議

## 當前結構問題

### 1. 檔案分散與重複
- **根目錄 Controllers**：大量 Controller 檔案散落在根目錄
- **子目錄 Controllers**：Customer/、Restaurant/、Old/ 等子目錄
- **命名不一致**：部分功能分散在不同層級，命名規則不統一

### 2. 潛在衝突
- **Controllers/Old/MemberReservationController.cs** vs **Controllers/UnifiedReservationController.cs**
- **Controllers/Old/MemberCommentsController.cs** vs **Controllers/AdminCommentsController.cs**
- **Controllers/Customer/CustomerRestaurantController.cs** vs **Controllers/RestaurantReservationController.cs**

### 3. 結構混亂
- **Admin 相關**：AdminReservationController、AdminMemberController、AdminRoleController 等散落在根目錄
- **Member 相關**：MemberAuthController、MemberRegistrationController、MemberProfileController 等散落在根目錄
- **Restaurant 相關**：RestaurantApplicationController、RestaurantReservationController 等散落在根目錄

## 建議優化方案

### 方案 A：按角色分層（推薦）
```
Controllers/
├── Base/
│   └── BaseApiController.cs
├── Admin/
│   ├── AdminReservationController.cs
│   ├── AdminMemberController.cs
│   ├── AdminRoleController.cs
│   ├── AdminRestaurantController.cs
│   ├── AdminCommentsController.cs
│   ├── AdminPointController.cs
│   ├── AdminNotificationController.cs
│   └── AdminRestaurantApplicationController.cs
├── Member/
│   ├── MemberAuthController.cs
│   ├── MemberRegistrationController.cs
│   ├── MemberProfileController.cs
│   ├── MemberVerificationController.cs
│   ├── MemberCenterController.cs
│   ├── GoogleAuthController.cs
│   ├── PaymentController.cs
│   ├── PaymentWebhookController.cs
│   ├── PointController.cs
│   └── NotificationController.cs
├── Customer/
│   ├── CustomerRestaurantController.cs
│   ├── CustomerCommentsController.cs
│   └── MapTilerController.cs
├── Restaurant/
│   ├── RestaurantApplicationController.cs
│   ├── RestaurantReservationController.cs
│   └── RestaurantManagerReservationController.cs
├── Reservation/
│   └── UnifiedReservationController.cs
├── System/
│   ├── HealthController.cs
│   ├── DataMigrationController.cs
│   ├── ErrorTestController.cs
│   └── TestController.cs
└── Archive/
    └── [Old 目錄下的檔案]
```

### 方案 B：按功能分層
```
Controllers/
├── Auth/
├── Reservation/
├── Restaurant/
├── Member/
├── Admin/
└── System/
```

## 優化步驟建議

1. **建立新目錄結構**
2. **移動檔案**（不刪除，僅重新組織）
3. **更新命名空間**（如需要）
4. **更新路由配置**（如需要）
5. **測試確認功能正常**
6. **移除舊檔案**（確認無問題後）

## 注意事項

- **向後相容**：確保 API 路徑不變
- **測試優先**：每次移動後都要測試
- **文檔更新**：更新相關 API 文檔
- **團隊溝通**：確保團隊成員了解新結構

---

> 本分析基於當前檔案結構，實際調整時需考慮業務邏輯與團隊習慣。 