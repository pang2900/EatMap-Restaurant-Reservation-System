# Customer預約前端整合文件

## 概述

前端表單整合的核心就是**辨別用戶是否已註冊會員**，然後決定使用哪個API端點和顯示哪些表單欄位。這個設計大幅降低了預約門檻，擴大了用戶群。

## 核心邏輯

### 模式辨別
```javascript
// 計算屬性：檢查用戶是否已登入
const isAuthenticated = computed(() => authStore.isAuthenticated);
const isCustomerMode = computed(() => !isAuthenticated.value);
```

**判斷邏輯**：
- `isAuthenticated = true` → **會員模式** (Member Mode)
- `isAuthenticated = false` → **Customer模式** (Customer Mode)

## 表單欄位差異

### 會員模式欄位
- ✅ 預約日期 (reservationDate)
- ✅ 預約時間 (reservationTime)  
- ✅ 用餐人數 (partySize)
- ✅ 聯絡電話 (contactPhone)
- ✅ 特殊要求 (specialRequests)

### Customer模式欄位
- ✅ 預約日期 (reservationDate)
- ✅ 預約時間 (reservationTime)
- ✅ 用餐人數 (partySize)
- ✅ 暱稱 (nickname) - **新增**
- ✅ 手機號碼 (phoneNumber) - **新增**
- ✅ 特殊要求 (specialRequests)

## 動態驗證規則

### 會員模式驗證
```javascript
{
  reservationDate: [{ required: true, message: '請選擇預約日期' }],
  reservationTime: [{ required: true, message: '請選擇預約時間' }],
  partySize: [{ required: true, min: 1, message: '人數至少為1人' }],
  contactPhone: [
    { required: true, message: '請輸入聯絡電話' },
    { pattern: /^[0-9]{8,10}$/, message: '請輸入有效的電話號碼' }
  ]
}
```

### Customer模式驗證
```javascript
{
  reservationDate: [{ required: true, message: '請選擇預約日期' }],
  reservationTime: [{ required: true, message: '請選擇預約時間' }],
  partySize: [{ required: true, min: 1, message: '人數至少為1人' }],
  phoneNumber: [
    { required: true, message: '請輸入手機號碼' },
    { pattern: /^09\d{8}$/, message: '請輸入有效的手機號碼格式 (09xxxxxxxx)' }
  ],
  nickname: [
    { required: true, message: '請輸入暱稱' },
    { min: 1, max: 50, message: '暱稱長度必須在1-50字元之間' }
  ]
}
```

## API調用邏輯

### 會員模式
```javascript
// 會員預約API
const reservationData = {
  restaurantId: props.restaurantId,
  reservationDate: formattedDate,
  reservationTime: form.value.reservationTime,
  partySize: form.value.partySize,
  contactPhone: form.value.contactPhone,
  specialRequests: form.value.specialRequests || ''
};

result = await reservationStore.createReservation(reservationData);
```

### Customer模式
```javascript
// Customer預約API
const customerReservationData = {
  restaurantId: props.restaurantId,
  reservationDate: formattedDate,
  reservationTime: form.value.reservationTime,
  partySize: form.value.partySize,
  phoneNumber: form.value.phoneNumber,
  nickname: form.value.nickname,
  specialRequests: form.value.specialRequests || ''
};

result = await reservationStore.createCustomerReservation(customerReservationData);
```

## 成功回應處理

### 會員模式成功
- 顯示訊息：「預約已成功建立」
- 行為：顯示支付選項對話框
- 後續：可選擇立即支付或稍後支付

### Customer模式成功
- 顯示訊息：「預約已成功建立，已為您自動建立帳戶」
- 行為：顯示通知預覽
- 儲存：臨時token到localStorage
- 提示：可升級為正式會員

## 用戶體驗流程

### 會員用戶流程
1. 用戶已登入 → 顯示會員預約表單
2. 填寫預約資訊 + 聯絡電話
3. 提交 → 調用會員預約API (`/api/member/reservations`)
4. 成功 → 顯示支付選項
5. 選擇支付方式 → 完成預約

### Customer用戶流程
1. 用戶未登入 → 顯示Customer預約表單
2. 看到模式提示：「Customer預約模式 - 只需填寫暱稱和手機號碼即可完成預約」
3. 填寫預約資訊 + 暱稱 + 手機號碼
4. 提交 → 調用Customer預約API (`/api/customer/reservations`)
5. 後台自動建立臨時會員
6. 成功 → 顯示預約確認 + 升級提示
7. 儲存臨時token → 可查看預約詳情

## 視覺差異

### Customer模式指示器
```vue
<div v-if="isCustomerMode" class="mode-indicator">
  <el-tag type="info" size="small">
    <el-icon><User /></el-icon>
    Customer預約模式
  </el-tag>
  <p class="mode-description">只需填寫暱稱和手機號碼即可完成預約</p>
</div>
```

### 條件式欄位顯示
```vue
<!-- Customer模式：暱稱和手機號碼 -->
<template v-if="isCustomerMode">
  <el-form-item label="暱稱" prop="nickname">
    <el-input v-model="form.nickname" placeholder="請輸入您的暱稱" />
    <div class="form-hint">用於餐廳識別您的預約</div>
  </el-form-item>
  
  <el-form-item label="手機號碼" prop="phoneNumber">
    <el-input v-model="form.phoneNumber" placeholder="請輸入手機號碼 (09xxxxxxxx)" />
    <div class="form-hint">餐廳會透過此號碼與您聯繫，我們會為您自動建立帳戶</div>
  </el-form-item>
</template>

<!-- 會員模式：聯絡電話 -->
<el-form-item v-else label="聯絡電話" prop="contactPhone">
  <el-input v-model="form.contactPhone" placeholder="請輸入聯絡電話" />
  <div class="form-hint">餐廳可能會透過此電話與您聯繫</div>
</el-form-item>
```

## Store整合

### 新增Customer預約方法
```javascript
// reservation.js store
const createCustomerReservation = async (reservationData) => {
  loading.value = true;
  error.value = null;
  
  try {
    const response = await reservationApi.createCustomerReservation(reservationData);
    return response.data;
  } catch (err) {
    console.error('建立Customer預約失敗:', err);
    error.value = err.response?.data?.message || '建立Customer預約失敗';
    throw err;
  } finally {
    loading.value = false;
  }
};
```

## 錯誤處理

### 通用錯誤
- 餐廳 ID 為必填欄位
- 預約日期和時間為必填欄位
- 預約日期格式無效，請使用 YYYY-MM-DD 格式
- 預約時間格式無效，請使用 HH:mm 格式

### 會員模式特有錯誤
- 請輸入聯絡電話
- 請輸入有效的電話號碼

### Customer模式特有錯誤
- 手機號碼為必填欄位
- 暱稱為必填欄位
- 請輸入有效的手機號碼格式 (09xxxxxxxx)
- 暱稱長度必須在1-50字元之間

## 技術實現細節

### 1. 響應式模式切換
使用Vue 3的`computed`屬性實現響應式模式切換，當用戶登入狀態改變時，表單會自動切換模式。

### 2. 動態驗證規則
驗證規則也是`computed`屬性，根據當前模式動態生成不同的驗證規則。

### 3. 條件式渲染
使用`v-if`和`v-else`實現條件式欄位渲染，確保只顯示當前模式需要的欄位。

### 4. 統一錯誤處理
兩種模式都使用相同的錯誤處理機制，確保用戶體驗一致。

## 測試覆蓋

詳見 `test_customer_reservation_frontend.js`，包含：
- ✅ 模式辨別邏輯測試
- ✅ 表單欄位顯示邏輯測試
- ✅ 驗證規則測試
- ✅ API調用邏輯測試
- ✅ 成功回應處理測試
- ✅ 錯誤處理測試
- ✅ 用戶體驗流程測試

## 優勢總結

1. **無縫切換**：根據登入狀態自動切換模式
2. **降低門檻**：Customer模式只需暱稱和手機號碼
3. **擴大用戶群**：吸引不願註冊的潛在客戶
4. **自動建帳**：後台自動建立臨時會員
5. **升級路徑**：提供升級為正式會員的選項
6. **統一體驗**：兩種模式保持一致的用戶體驗

---

**建立日期**: 2024-01-20  
**版本**: 1.0  
**作者**: AI Assistant  
**狀態**: 已實現，待測試