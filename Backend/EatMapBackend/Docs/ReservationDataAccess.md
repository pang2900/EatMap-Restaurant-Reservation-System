# 預約系統資料存取層

本文檔說明了 EatMap 預約系統的資料存取層實作。

## 概述

預約系統資料存取層提供了一系列方法，用於處理預約、時間槽和付款相關的資料庫操作。這些方法實作在 `EatMapV2Context` 的部分類別中，並使用 Entity Framework Core 進行資料庫操作。

## 主要功能

### 時間槽管理

- `GetAvailableTimeSlotsAsync`: 取得特定餐廳和日期的可用時間槽
- `IsTimeSlotAvailableAsync`: 檢查時間槽是否可用於指定人數的預約
- `GetOrCreateTimeSlotAsync`: 取得特定餐廳的時間槽，如果不存在則創建

### 預約管理

- `CreateReservationAsync`: 創建新的預約
- `UpdateReservationStatusAsync`: 更新預約狀態
- `GetMemberReservationsAsync`: 獲取會員的預約列表
- `GetRestaurantReservationsAsync`: 獲取餐廳的預約列表
- `GetReservationDetailsAsync`: 獲取預約詳情
- `CanMemberAccessReservationAsync`: 檢查會員是否有權限操作預約

### 付款管理

- `CreatePaymentAsync`: 創建付款記錄
- `UpdatePaymentStatusAsync`: 更新付款狀態
- `GetReservationPaymentsAsync`: 獲取預約的付款記錄

## 交易支援

所有涉及多個資料庫操作的方法都使用交易來確保資料一致性。例如：

- 創建預約時，同時更新時間槽的已預訂座位數
- 取消預約時，釋放時間槽的座位
- 確認付款時，更新預約狀態

## 資料庫索引

為了提高查詢效能，添加了以下索引：

- `IX_ReservationNew_Restaurant_Time_Status`: 優化餐廳+時間+狀態查詢
- `IX_TimeSlot_Restaurant_StartTime_Available`: 優化餐廳+時間+可用性查詢
- `IX_Payment_TransactionId_Status`: 優化交易ID+狀態查詢

## 使用範例

### 查詢可用時間槽

```csharp
// 獲取明天的可用時間槽
var tomorrow = DateTime.Now.Date.AddDays(1);
var availableSlots = await _context.GetAvailableTimeSlotsAsync(restaurantId, tomorrow);
```

### 創建預約

```csharp
// 創建新預約
var reservation = await _context.CreateReservationAsync(
    memberId: currentUserId,
    restaurantId: model.RestaurantId,
    reservationTime: model.ReservationTime,
    partySize: model.PartySize,
    specialRequests: model.SpecialRequests
);
```

### 取消預約

```csharp
// 取消預約
var updatedReservation = await _context.UpdateReservationStatusAsync(
    reservationId: id,
    status: ReservationStatus.Cancelled,
    cancelReason: "客戶要求取消"
);
```

### 處理付款

```csharp
// 創建付款記錄
var payment = await _context.CreatePaymentAsync(
    reservationId: reservationId,
    transactionId: ecpayResponse.MerchantTradeNo,
    amount: amount
);

// 更新付款狀態
var updatedPayment = await _context.UpdatePaymentStatusAsync(
    transactionId: merchantTradeNo,
    status: PaymentStatus.Paid,
    ecPayResponse: responseJson
);
```

## 錯誤處理

所有方法都包含適當的錯誤處理，並在發生錯誤時回滾交易。常見的錯誤包括：

- 找不到指定的預約、時間槽或付款記錄
- 時間槽沒有足夠的座位
- 預約時間是過去時間
- 預約人數超出範圍
- 付款金額無效

## 單元測試

資料存取層的所有方法都有對應的單元測試，使用 Entity Framework Core 的內存數據庫進行測試。