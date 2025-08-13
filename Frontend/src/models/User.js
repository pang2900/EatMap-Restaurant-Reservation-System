/**
 * 用戶模型類別
 * 包含角色檢查、權限驗證和資料處理方法
 */

import { PermissionChecker, ROLES } from '@/utils/permissions'
import { validateEmail, validatePhone, validateRequired } from '@/utils/validation'

export class User {
  constructor(data = {}) {
    // 基本資訊
    this.id = data.id || data.memberId || null
    this.email = data.email || ''
    this.name = data.name || data.nickname || ''
    this.phone = data.phone || ''
    this.avatar = data.avatar || ''
    
    // 角色和權限
    this.roles = this.normalizeRoles(data.roles || []);
    this.permissions = data.permissions || []
    this.activeRole = data.activeRole || this.getDefaultRole()
    
    // 個人資料
    this.profile = {
      firstName: data.profile?.firstName || '',
      lastName: data.profile?.lastName || '',
      birthday: data.profile?.birthday || null,
      gender: data.profile?.gender || '',
      address: data.profile?.address || '',
      preferences: data.profile?.preferences || {},
      ...data.profile
    }
    
    // 認證相關
    this.token = data.token || ''
    this.refreshToken = data.refreshToken || ''
    this.isEmailVerified = data.isEmailVerified || false
    this.isPhoneVerified = data.isPhoneVerified || false
    
    // 狀態
    this.status = data.status || 'active' // active, inactive, suspended, pending
    this.lastLoginAt = data.lastLoginAt || null
    this.createdAt = data.createdAt || null
    this.updatedAt = data.updatedAt || null
    
    // 餐廳相關（如果是餐廳管理者）
    this.restaurantId = data.restaurantId || null
    this.restaurantInfo = data.restaurantInfo || null
  }

  /**
   * 標準化角色
   */
  normalizeRoles(roles) {
    if (!Array.isArray(roles)) {
      roles = roles ? [roles] : []
    }
    // 先轉為小寫，再通過 PermissionChecker 標準化
    const lowercaseRoles = roles.map(r => String(r).toLowerCase());
    return PermissionChecker.normalizeRoles(lowercaseRoles)
  }

  /**
   * 獲取預設角色
   */
  getDefaultRole() {
    if (!this.roles || this.roles.length === 0) return ROLES.CUSTOMER
    return this.roles.includes(ROLES.MEMBER) ? ROLES.MEMBER : this.roles[0]
  }

  /**
   * 角色檢查方法
   */
  hasRole(role) {
    return PermissionChecker.hasRole(this.roles, role)
  }

  hasPermission(role) {
    return PermissionChecker.hasPermission(this.roles, role)
  }

  canAccessRole(targetRole) {
    return PermissionChecker.canAccessRole(this.roles, targetRole)
  }

  getHighestRoleLevel() {
    return PermissionChecker.getHighestRoleLevel(this.roles)
  }

  getAccessibleRoles() {
    return PermissionChecker.getAccessibleRoles(this.roles)
  }

  /**
   * 便利的角色檢查方法
   */
  isGuest() {
    return PermissionChecker.isGuest(this)
  }

  isMember() {
    return PermissionChecker.isMember(this.roles)
  }

  isRestaurantAdmin() {
    return PermissionChecker.isRestaurantAdmin(this.roles)
  }

  isAdmin() {
    return PermissionChecker.isAdmin(this.roles)
  }

  /**
   * 角色切換
   */
  setActiveRole(role) {
    if (this.canAccessRole(role)) {
      this.activeRole = role
      this.updatedAt = new Date().toISOString()
      console.log(`User activeRole updated to: ${role}`)
      return true
    }
    console.warn(`Cannot access role: ${role}. Available roles:`, this.roles)
    return false
  }

  /**
   * 資料驗證
   */
  validate() {
    const errors = {}

    // 基本資訊驗證
    if (!validateRequired(this.email)) {
      errors.email = '電子郵件為必填項目'
    } else if (!validateEmail(this.email)) {
      errors.email = '電子郵件格式不正確'
    }

    if (!validateRequired(this.name)) {
      errors.name = '姓名為必填項目'
    }

    if (this.phone && !validatePhone(this.phone)) {
      errors.phone = '電話號碼格式不正確'
    }

    // 角色驗證
    if (this.roles.length === 0) {
      errors.roles = '至少需要一個角色'
    }

    // 狀態驗證
    const validStatuses = ['active', 'inactive', 'suspended', 'pending']
    if (!validStatuses.includes(this.status)) {
      errors.status = '無效的用戶狀態'
    }

    return {
      isValid: Object.keys(errors).length === 0,
      errors
    }
  }

  /**
   * 序列化為API格式
   */
  toApiFormat() {
    return {
      id: this.id,
      email: this.email,
      name: this.name,
      phone: this.phone,
      avatar: this.avatar,
      roles: this.roles,
      permissions: this.permissions,
      profile: this.profile,
      status: this.status,
      isEmailVerified: this.isEmailVerified,
      isPhoneVerified: this.isPhoneVerified,
      restaurantId: this.restaurantId
    }
  }

  /**
   * 序列化為儲存格式
   */
  toStorageFormat() {
    return {
      id: this.id,
      email: this.email,
      name: this.name,
      phone: this.phone,
      avatar: this.avatar,
      roles: this.roles,
      permissions: this.permissions,
      activeRole: this.activeRole,
      profile: this.profile,
      token: this.token,
      refreshToken: this.refreshToken,
      isEmailVerified: this.isEmailVerified,
      isPhoneVerified: this.isPhoneVerified,
      status: this.status,
      lastLoginAt: this.lastLoginAt,
      restaurantId: this.restaurantId,
      restaurantInfo: this.restaurantInfo
    }
  }

  /**
   * 從API回應建立User實例
   */
  static fromApiResponse(data) {
    return new User(data)
  }

  /**
   * 從儲存資料建立User實例
   */
  static fromStorage(data) {
    return new User(data)
  }

  /**
   * 更新用戶資料
   */
  update(data) {
    Object.keys(data).forEach(key => {
      if (key === 'roles') {
        this.roles = this.normalizeRoles(data.roles)
      } else if (key === 'profile' && typeof data.profile === 'object') {
        this.profile = { ...this.profile, ...data.profile }
      } else if (this.hasOwnProperty(key)) {
        this[key] = data[key]
      }
    })
    
    this.updatedAt = new Date().toISOString()
    return this
  }

  /**
   * 複製用戶實例
   */
  clone() {
    return new User(this.toStorageFormat())
  }

  /**
   * 檢查是否為有效的用戶
   */
  isValid() {
    return this.validate().isValid
  }

  /**
   * 獲取顯示名稱
   */
  getDisplayName() {
    return this.name || this.email || `用戶 ${this.id}`
  }

  /**
   * 獲取完整姓名
   */
  getFullName() {
    const { firstName, lastName } = this.profile
    if (firstName && lastName) {
      return `${lastName} ${firstName}`
    }
    return this.name
  }

  /**
   * 檢查是否需要完善資料
   */
  needsProfileCompletion() {
    return !this.name || !this.phone || !this.isEmailVerified
  }

  /**
   * 檢查是否可以申請餐廳
   */
  canApplyForRestaurant() {
    return this.isMember() && !this.isRestaurantAdmin() && this.isEmailVerified
  }

  /**
   * 獲取用戶統計資訊
   */
  getStats() {
    return {
      roleCount: this.roles.length,
      highestRoleLevel: this.getHighestRoleLevel(),
      isVerified: this.isEmailVerified && this.isPhoneVerified,
      profileCompletion: this.getProfileCompletion(),
      accountAge: this.getAccountAge()
    }
  }

  /**
   * 獲取資料完整度百分比
   */
  getProfileCompletion() {
    const fields = ['name', 'email', 'phone', 'avatar']
    const profileFields = ['firstName', 'lastName', 'birthday', 'address']
    
    let completed = 0
    let total = fields.length + profileFields.length

    fields.forEach(field => {
      if (this[field]) completed++
    })

    profileFields.forEach(field => {
      if (this.profile[field]) completed++
    })

    return Math.round((completed / total) * 100)
  }

  /**
   * 獲取帳戶年齡（天數）
   */
  getAccountAge() {
    if (!this.createdAt) return 0
    const created = new Date(this.createdAt)
    const now = new Date()
    return Math.floor((now - created) / (1000 * 60 * 60 * 24))
  }
}

export default User