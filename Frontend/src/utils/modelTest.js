/**
 * 模型測試工具
 * 用於驗證User和RestaurantApplication模型的功能
 */

import { ModelFactory } from '@/models'
import { APPLICATION_STATUS } from '@/models/RestaurantApplication'

/**
 * 測試User模型
 */
export const testUserModel = () => {
  console.log('=== 測試User模型 ===')
  
  // 測試基本創建
  const userData = {
    id: '123',
    email: 'test@example.com',
    name: '測試用戶',
    phone: '0912345678',
    roles: ['member', 'restaurant_admin'],
    profile: {
      firstName: '測試',
      lastName: '用戶'
    }
  }
  
  const user = ModelFactory.createUser(userData)
  console.log('創建用戶:', user)
  
  // 測試角色檢查
  console.log('是否為會員:', user.isMember())
  console.log('是否為餐廳管理者:', user.isRestaurantAdmin())
  console.log('是否為系統管理員:', user.isAdmin())
  console.log('最高權限等級:', user.getHighestRoleLevel())
  console.log('可訪問的角色:', user.getAccessibleRoles())
  
  // 測試角色切換
  console.log('當前活動角色:', user.activeRole)
  user.setActiveRole('RESTAURANT_ADMIN')
  console.log('切換後活動角色:', user.activeRole)
  
  // 測試資料驗證
  const validation = user.validate()
  console.log('驗證結果:', validation)
  
  // 測試序列化
  console.log('API格式:', user.toApiFormat())
  console.log('儲存格式:', user.toStorageFormat())
  
  // 測試統計資訊
  console.log('用戶統計:', user.getStats())
  console.log('資料完整度:', user.getProfileCompletion() + '%')
  
  return user
}

/**
 * 測試RestaurantApplication模型
 */
export const testRestaurantApplicationModel = () => {
  console.log('\n=== 測試RestaurantApplication模型 ===')
  
  // 測試基本創建
  const applicationData = {
    applicantId: '123',
    restaurantName: '測試餐廳',
    description: '這是一家測試餐廳',
    cuisine: ['中式', '台式'],
    priceRange: '中等',
    contactPerson: '張三',
    contactPhone: '0912345678',
    contactEmail: 'restaurant@example.com',
    address: {
      street: '測試街123號',
      city: '台北市',
      district: '中正區',
      postalCode: '100'
    },
    capacity: 50,
    tableCount: 10
  }
  
  const application = ModelFactory.createRestaurantApplication(applicationData)
  console.log('創建申請:', application)
  
  // 測試狀態檢查
  console.log('當前狀態:', application.getStatusText())
  console.log('狀態顏色:', application.getStatusColor())
  console.log('可以提交:', application.canSubmit())
  console.log('可以編輯:', application.canEdit())
  
  // 測試資料驗證
  const validation = application.validate()
  console.log('驗證結果:', validation)
  
  // 測試狀態轉換
  if (application.canSubmit()) {
    application.submit()
    console.log('提交後狀態:', application.getStatusText())
  }
  
  // 測試審核流程
  application.startReview('admin123')
  console.log('開始審核後狀態:', application.getStatusText())
  
  application.approve('admin123', '申請資料完整，通過審核')
  console.log('通過審核後狀態:', application.getStatusText())
  
  // 測試序列化
  console.log('API格式:', application.toApiFormat())
  console.log('顯示格式:', application.toDisplayFormat())
  
  // 測試進度計算
  console.log('申請進度:', application.getProgress() + '%')
  
  return application
}

/**
 * 測試模型工廠
 */
export const testModelFactory = () => {
  console.log('\n=== 測試ModelFactory ===')
  
  // 測試從API回應創建用戶
  const apiUserData = {
    id: '456',
    email: 'api@example.com',
    nickname: 'API用戶',
    roles: ['member']
  }
  
  const userFromApi = ModelFactory.createUserFromApi(apiUserData)
  console.log('從API創建用戶:', userFromApi)
  
  // 測試批量創建
  const usersData = [
    { id: '1', name: '用戶1', roles: ['member'] },
    { id: '2', name: '用戶2', roles: ['restaurant_admin'] },
    { id: '3', name: '用戶3', roles: ['admin'] }
  ]
  
  const users = ModelFactory.createBatch(ModelFactory.createUser, usersData)
  console.log('批量創建用戶:', users)
  
  // 測試模型類型檢查
  console.log('是否為User:', ModelFactory.isUser(userFromApi))
  console.log('模型類型:', ModelFactory.getModelType(userFromApi))
}

/**
 * 執行所有測試
 */
export const runAllTests = () => {
  try {
    const user = testUserModel()
    const application = testRestaurantApplicationModel()
    testModelFactory()
    
    console.log('\n=== 所有測試完成 ===')
    return { user, application, success: true }
  } catch (error) {
    console.error('測試失敗:', error)
    return { success: false, error }
  }
}

// 如果在開發環境，可以在控制台執行測試
if (process.env.NODE_ENV === 'development') {
  // 將測試函數掛載到全域，方便在控制台調用
  window.testModels = {
    testUserModel,
    testRestaurantApplicationModel,
    testModelFactory,
    runAllTests
  }
  
  console.log('模型測試工具已載入，可在控制台執行 window.testModels.runAllTests()')
}

export default {
  testUserModel,
  testRestaurantApplicationModel,
  testModelFactory,
  runAllTests
}