# 餐廳預約系統設計文件

## 概述

餐廳預約系統採用簡化的三層架構設計，包含前端展示層、Web API 控制器層和資料庫層。控制器直接處理業務邏輯和資料庫操作，避免不必要的抽象層，保持程式碼簡潔性。系統整合第三方金流服務（綠界）和通知服務，支援多種預約場景和業務規則。設計重點在於確保資料一致性、交易安全性和使用者體驗的流暢性。

## 架構

### 系統架構圖

```mermaid
graph TB
    A[前端 Vue.js] --> B[Web API Controllers]
    
    B --> C[CustomerReservationController]
    B --> D[AdminReservationController]
    B --> E[CustomerTimeSlotController]
    B --> F[AdminTimeSlotController]
    B --> G[MemberTimeSlotController]
    B --> H[AdminNotificationController]
    B --> I[MemberNotificationController]
    
    C --> J[EatMapDbContext]
    D --> J
    E --> J
    F --> J
    G --> J
    H --> J
    I --> J
    
    J --> K[(SQL Server 資料庫)]
    
    C --> L[金流服務 - 綠界]
    H --> M[簡訊服務]
    H --> N[Email服務]
    
    O[排程服務] --> F
    O --> H
```

### 簡化架構設計

1. **前端層 (Frontend Layer)**
   - Vue.js 前端應用
   - 響應式設計支援桌面和行動裝置
   - 即時狀態更新和驗證

2. **控制器層 (Controller Layer)**
   - 直接處理 API 請求和業務邏輯
   - JWT 認證和授權
   - 輸入驗證和錯誤處理
   - 整合第三方服務調用

3. **資料模型層 (Models Layer)**
   - Entity Framework 實體模型
   - DTO 資料傳輸物件
   - 驗證屬性和業務規則

4. **資料庫層 (Database Layer)**
   - EatMapDbContext 直接資料庫操作
   - Entity Framework Core ORM
   - 資料庫交易管理

## 元件和介面

### 核心控制器

#### 1. CustomerReservationController

**職責：**
- 處理會員預約相關 API 請求
- 直接執行預約建立、修改、取消業務邏輯
- 整合金流和通知服務調用
- 驗證預約規則和限制

**主要端點：**
```csharp
[ApiController]
[Route("api/customer/reservations")]
public class CustomerReservationController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateReservation(CreateReservationDto request);
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetReservation(int id);
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReservation(int id, UpdateReservationDto request);
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelReservation(int id, CancelReservationDto request);
    
    [HttpGet("member/{memberId}")]
    public async Task<IActionResult> GetMemberReservations(int memberId);
}
```

#### 2. AdminReservationController

**職責：**
- 處理餐廳管理者預約管理 API 請求
- 執行預約確認、狀態變更業務邏輯
- 管理餐廳預約清單和統計

**主要端點：**
```csharp
[ApiController]
[Route("api/admin/reservations")]
public class AdminReservationController : ControllerBase
{
    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> ConfirmReservation(int id, ConfirmReservationDto request);
    
    [HttpGet("restaurant/{restaurantId}")]
    public async Task<IActionResult> GetRestaurantReservations(int restaurantId, DateTime date);
    
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateReservationStatus(int id, UpdateStatusDto request);
}
```

#### 3. CustomerTimeSlotController

**職責：**
- 處理會員查詢可用時段 API 請求
- 計算時段可用性和容量
- 提供時段選擇相關資訊

**主要端點：**
```csharp
[ApiController]
[Route("api/customer/timeslots")]
public class CustomerTimeSlotController : ControllerBase
{
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableTimeSlots(int restaurantId, DateTime date);
    
    [HttpGet("check-availability")]
    public async Task<IActionResult> CheckTimeSlotAvailability(int restaurantId, DateTime date, TimeSpan time, int guestCount);
}
```

#### 4. AdminTimeSlotController

**職責：**
- 處理餐廳管理者時段管理 API 請求
- 執行時段 CRUD 操作
- 自動生成時段功能

**主要端點：**
```csharp
[ApiController]
[Route("api/admin/timeslots")]
public class AdminTimeSlotController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTimeSlot(CreateTimeSlotDto request);
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTimeSlot(int id, UpdateTimeSlotDto request);
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTimeSlot(int id);
    
    [HttpPost("generate")]
    public async Task<IActionResult> GenerateAutoTimeSlots(GenerateTimeSlotsDto request);
}
```

#### 5. 通知控制器

**職責：**
- 處理通知相關 API 請求
- 直接調用第三方通知服務
- 管理通知歷史和狀態

**主要端點：**
```csharp
[ApiController]
[Route("api/notifications")]
public class AdminNotificationController : ControllerBase
{
    [HttpGet("reservation/{reservationId}")]
    public async Task<IActionResult> GetNotificationHistory(int reservationId);
    
    [HttpPost("send")]
    public async Task<IActionResult> SendNotification(SendNotificationDto request);
}
```

### API 端點設計

#### 預約相關 API

```
POST   /api/reservations                    # 建立預約
GET    /api/reservations/{id}               # 取得預約詳情
PUT    /api/reservations/{id}               # 修改預約
DELETE /api/reservations/{id}               # 取消預約
POST   /api/reservations/{id}/confirm       # 確認預約
GET    /api/reservations/member/{memberId}  # 取得會員預約清單
GET    /api/reservations/restaurant/{restaurantId} # 取得餐廳預約清單
```

#### 時段相關 API

```
GET    /api/timeslots/available             # 取得可預約時段
POST   /api/timeslots                       # 建立時段
PUT    /api/timeslots/{id}                  # 修改時段
DELETE /api/timeslots/{id}                  # 刪除時段
POST   /api/timeslots/generate              # 自動生成時段
```

#### 通知相關 API

```
GET    /api/notifications/reservation/{reservationId} # 取得預約通知歷史
POST   /api/notifications/send              # 手動發送通知
```

## 資料模型

### 核心實體模型

#### Reservation 實體
```csharp
public class Reservation
{
    public int ReservationID { get; set; }
    public int MemberID { get; set; }
    public int RestaurantID { get; set; }
    public DateTime ReserveDate { get; set; }
    public TimeSpan ReserveTime { get; set; }
    public int ReserveNumber { get; set; }
    public string ReserveNote { get; set; }
    public ReservationStatus ReserveStatus { get; set; }
    public string Phone { get; set; }
    public string CancelReason { get; set; }
    public DateTime? CancelDate { get; set; }
    public bool IsConfirmed { get; set; }
    public DateTime? ConfirmedDate { get; set; }
    public string ConfirmedBy { get; set; }
    public bool AdvancePay { get; set; }
    public int? AdvancePaymentID { get; set; }
    public string PaymentOrderNo { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string PaymentResponse { get; set; }
    public ActiveStatus IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public string LastModifiedBy { get; set; }
    public DateTime UpdatedDate { get; set; }
    
    // 導航屬性
    public virtual Member Member { get; set; }
    public virtual Restaurant Restaurant { get; set; }
    public virtual AdvancePayment AdvancePayment { get; set; }
    public virtual ICollection<ReservationNotification> Notifications { get; set; }
}
```

#### AvailableDateTime 實體
```csharp
public class AvailableDateTime
{
    public int AvailableDateTimeID { get; set; }
    public int RestaurantID { get; set; }
    public DateTime AvailableDate { get; set; }
    public TimeSpan AvailableTime { get; set; }
    public int MaxGuests { get; set; }
    public ActiveStatus IsActive { get; set; }
    public TimePeriod? ReservePeriod { get; set; }
    public DateTime CreatedDate { get; set; }
    public string LastModifiedBy { get; set; }
    public DateTime UpdatedDate { get; set; }
    
    // 導航屬性
    public virtual Restaurant Restaurant { get; set; }
}
```

### 列舉類型

```csharp
public enum ReservationStatus
{
    Reserved = 1,    // 已預約
    Cancelled = 2,   // 已取消
    Completed = 3,   // 已完成
    NoShow = 4       // 未出席
}

public enum PaymentStatus
{
    Unpaid = 0,      // 未付款
    Paid = 1,        // 已付款
    Failed = 2,      // 失敗
    Refunded = 3     // 退款
}

public enum TimePeriod
{
    Morning = 0,     // 早上
    Noon = 1,        // 中午
    Afternoon = 2,   // 下午
    Evening = 3      // 晚上
}

public enum ActiveStatus
{
    Inactive = 0,    // 未啟用
    Active = 1,      // 啟用
    Pending = 2,     // 審核中
    Deleted = 99     // 標記刪除
}
```

## 錯誤處理

### 錯誤分類和處理策略

1. **驗證錯誤 (Validation Errors)**
   - 輸入格式錯誤
   - 業務規則違反
   - 回傳 400 Bad Request 和詳細錯誤訊息

2. **授權錯誤 (Authorization Errors)**
   - 未登入或權限不足
   - 回傳 401 Unauthorized 或 403 Forbidden

3. **資源不存在錯誤 (Not Found Errors)**
   - 預約、時段或其他資源不存在
   - 回傳 404 Not Found

4. **衝突錯誤 (Conflict Errors)**
   - 時段已滿或重複預約
   - 回傳 409 Conflict

5. **系統錯誤 (System Errors)**
   - 資料庫連線失敗
   - 第三方服務異常
   - 回傳 500 Internal Server Error

### 錯誤回應格式

```json
{
  "success": false,
  "errorCode": "TIMESLOT_FULL",
  "message": "所選時段已滿，請選擇其他時段",
  "details": {
    "availableSlots": ["18:30", "19:00", "19:30"]
  },
  "timestamp": "2024-01-15T10:30:00Z"
}
```

## 測試策略

### 測試層級

1. **單元測試 (Unit Tests)**
   - 業務邏輯元件測試
   - 資料驗證測試
   - 覆蓋率目標：80%

2. **整合測試 (Integration Tests)**
   - API 端點測試
   - 資料庫操作測試
   - 第三方服務整合測試

3. **端對端測試 (E2E Tests)**
   - 完整預約流程測試
   - 使用者介面測試
   - 跨瀏覽器相容性測試

### 測試場景

1. **正常流程測試**
   - 成功建立預約
   - 成功付款和確認
   - 成功取消和退款

2. **邊界條件測試**
   - 時段容量上限
   - 預約時間限制
   - 付款金額邊界

3. **異常情況測試**
   - 網路中斷處理
   - 付款失敗處理
   - 並發預約衝突

4. **效能測試**
   - 高並發預約處理
   - 大量資料查詢效能
   - 系統負載測試

### 測試資料管理

- 使用測試資料庫
- 自動化測試資料準備和清理
- 模擬第三方服務回應
- 測試環境隔離