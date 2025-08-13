# CustomerMenusController API 文件

## 概述

`CustomerMenusController` 是專為訪客（未登入用戶）設計的菜單查看 API，提供餐廳菜單的瀏覽功能，包括完整菜單、簡化菜單、菜單詳細資訊和菜單分類等功能。

## 基礎資訊

- **Controller 路徑**: `/api/customer/menus`
- **授權要求**: 無（`[AllowAnonymous]`）
- **命名空間**: `EatMapBackend.Controllers.Customer`

## API 端點

### 1. 取得指定餐廳的完整菜單（按分類分組）

**端點**: `GET /api/customer/menus/restaurant/{restaurantId}`

**描述**: 取得指定餐廳的完整菜單，按分類分組，包含所有加購選項。

**參數**:
- `restaurantId` (int): 餐廳 ID

**回應格式**:
```json
{
  "success": true,
  "message": "取得菜單成功",
  "data": [
    {
      "menuCategoryId": 1,
      "categoryName": "主餐",
      "menus": [
        {
          "menuId": 1,
          "name": "牛肉麵",
          "description": "香濃牛肉湯底",
          "price": 150,
          "imageUrl": "https://example.com/beef-noodle.jpg",
          "isAvailable": true,
          "menuCategoryId": 1,
          "categoryName": "主餐",
          "sortOrder": 1,
          "optionGroups": [
            {
              "optionGroupId": 1,
              "groupName": "調味料",
              "description": "選擇您喜歡的調味料",
              "selectionType": "multiple",
              "maxSelectable": 3,
              "sortOrder": 1,
              "options": [
                {
                  "itemOptionId": 1,
                  "optionName": "辣椒",
                  "price": 0,
                  "isDefault": false,
                  "sortOrder": 1
                }
              ]
            }
          ]
        }
      ]
    }
  ],
  "restaurantName": "測試餐廳"
}
```

### 2. 取得指定餐廳的簡化菜單（不含加購選項）

**端點**: `GET /api/customer/menus/restaurant/{restaurantId}/simple`

**描述**: 取得指定餐廳的簡化菜單，不包含加購選項，適合快速瀏覽。

**參數**:
- `restaurantId` (int): 餐廳 ID

**回應格式**:
```json
{
  "success": true,
  "message": "取得簡化菜單成功",
  "data": [
    {
      "menuId": 1,
      "name": "牛肉麵",
      "description": "香濃牛肉湯底",
      "price": 150,
      "imageUrl": "https://example.com/beef-noodle.jpg",
      "isAvailable": true,
      "menuCategoryId": 1,
      "sortOrder": 1,
      "optionGroups": []
    }
  ],
  "restaurantName": "測試餐廳"
}
```

### 3. 取得單一菜單項目的詳細資訊

**端點**: `GET /api/customer/menus/{menuId}`

**描述**: 取得單一菜單項目的詳細資訊，包含所有加購選項。

**參數**:
- `menuId` (int): 菜單項目 ID

**回應格式**:
```json
{
  "success": true,
  "message": "取得菜單詳細資訊成功",
  "data": {
    "menuId": 1,
    "name": "牛肉麵",
    "description": "香濃牛肉湯底",
    "price": 150,
    "imageUrl": "https://example.com/beef-noodle.jpg",
    "isAvailable": true,
    "menuCategoryId": 1,
    "categoryName": "主餐",
    "sortOrder": 1,
    "optionGroups": [
      {
        "optionGroupId": 1,
        "groupName": "調味料",
        "description": "選擇您喜歡的調味料",
        "selectionType": "multiple",
        "maxSelectable": 3,
        "sortOrder": 1,
        "options": [
          {
            "itemOptionId": 1,
            "optionName": "辣椒",
            "price": 0,
            "isDefault": false,
            "sortOrder": 1
          }
        ]
      }
    ]
  }
}
```

### 4. 取得指定餐廳的菜單分類

**端點**: `GET /api/customer/menus/restaurant/{restaurantId}/categories`

**描述**: 取得指定餐廳的所有菜單分類，不包含菜單項目。

**參數**:
- `restaurantId` (int): 餐廳 ID

**回應格式**:
```json
{
  "success": true,
  "message": "取得菜單分類成功",
  "data": [
    {
      "menuCategoryId": 1,
      "categoryName": "主餐",
      "menus": []
    },
    {
      "menuCategoryId": 0,
      "categoryName": "其他",
      "menus": []
    }
  ],
  "restaurantName": "測試餐廳"
}
```

## 錯誤處理

### 404 Not Found
當餐廳不存在或未啟用時：
```json
{
  "message": "找不到指定的餐廳或餐廳未啟用"
}
```

當菜單項目不存在或不可用時：
```json
{
  "message": "找不到指定的菜單項目或項目不可用"
}
```

### 500 Internal Server Error
當發生內部錯誤時：
```json
{
  "success": false,
  "message": "取得菜單時發生錯誤",
  "error": "錯誤詳細訊息"
}
```

## 資料模型

### CustomerMenuDto
訪客查看菜單用的 DTO，包含：
- 基本菜單資訊（ID、名稱、描述、價格、圖片）
- 可用性狀態
- 分類資訊
- 排序順序
- 加購選項群組

### CustomerOptionGroupDto
訪客查看加購選項群組用的 DTO，包含：
- 群組基本資訊
- 選擇類型（single/multiple）
- 最大可選擇數量
- 選項列表

### CustomerItemOptionDto
訪客查看加購選項用的 DTO，包含：
- 選項基本資訊
- 價格
- 預設狀態
- 排序順序

### CustomerMenuCategoryDto
訪客查看菜單分類用的 DTO，包含：
- 分類基本資訊
- 該分類下的菜單項目

## 特色功能

1. **按分類分組**: 菜單按分類自動分組，便於瀏覽
2. **未分類處理**: 自動處理未分類的菜單項目，歸類為"其他"
3. **排序支援**: 支援菜單項目和選項的排序
4. **可用性過濾**: 只顯示可用的菜單項目
5. **餐廳驗證**: 驗證餐廳是否存在且已啟用
6. **錯誤處理**: 完整的錯誤處理和回應機制

## 使用範例

### 前端整合範例

```javascript
// 取得餐廳完整菜單
async function getRestaurantMenus(restaurantId) {
  try {
    const response = await fetch(`/api/customer/menus/restaurant/${restaurantId}`);
    const result = await response.json();
    
    if (result.success) {
      // 處理菜單資料
      result.data.forEach(category => {
        console.log(`分類: ${category.categoryName}`);
        category.menus.forEach(menu => {
          console.log(`- ${menu.name}: $${menu.price}`);
        });
      });
    }
  } catch (error) {
    console.error('取得菜單失敗:', error);
  }
}

// 取得菜單詳細資訊
async function getMenuDetail(menuId) {
  try {
    const response = await fetch(`/api/customer/menus/${menuId}`);
    const result = await response.json();
    
    if (result.success) {
      const menu = result.data;
      console.log(`菜單: ${menu.name}`);
      console.log(`價格: $${menu.price}`);
      console.log(`描述: ${menu.description}`);
      
      // 處理加購選項
      menu.optionGroups.forEach(group => {
        console.log(`選項群組: ${group.groupName}`);
        group.options.forEach(option => {
          console.log(`- ${option.optionName}: $${option.price}`);
        });
      });
    }
  } catch (error) {
    console.error('取得菜單詳細資訊失敗:', error);
  }
}
```

## 測試

專案包含完整的整合測試，位於 `Tests/CustomerMenusControllerTests.cs`，涵蓋：
- 成功案例測試
- 錯誤處理測試
- 資料驗證測試

可使用以下指令執行測試：
```bash
dotnet test --filter "CustomerMenusControllerTests"
``` 