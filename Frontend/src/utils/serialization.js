/**
 * 序列化和反序列化工具
 * 處理模型資料的轉換和格式化
 */

/**
 * 基礎序列化器類別
 */
export class BaseSerializer {
  /**
   * 序列化為JSON字符串
   */
  static toJson(obj) {
    return JSON.stringify(obj, this.jsonReplacer)
  }

  /**
   * 從JSON字符串反序列化
   */
  static fromJson(jsonStr) {
    return JSON.parse(jsonStr, this.jsonReviver)
  }

  /**
   * JSON序列化替換器
   */
  static jsonReplacer(key, value) {
    // 處理日期對象
    if (value instanceof Date) {
      return { __type: 'Date', value: value.toISOString() }
    }
    
    // 處理函數（忽略）
    if (typeof value === 'function') {
      return undefined
    }
    
    return value
  }

  /**
   * JSON反序列化恢復器
   */
  static jsonReviver(key, value) {
    // 恢復日期對象
    if (value && typeof value === 'object' && value.__type === 'Date') {
      return new Date(value.value)
    }
    
    return value
  }

  /**
   * 深度複製對象
   */
  static deepClone(obj) {
    return this.fromJson(this.toJson(obj))
  }

  /**
   * 清理空值
   */
  static cleanEmpty(obj) {
    const cleaned = {}
    
    Object.keys(obj).forEach(key => {
      const value = obj[key]
      
      if (value === null || value === undefined || value === '') {
        return // 跳過空值
      }
      
      if (Array.isArray(value)) {
        if (value.length > 0) {
          cleaned[key] = value.map(item => 
            typeof item === 'object' ? this.cleanEmpty(item) : item
          )
        }
      } else if (typeof value === 'object') {
        const cleanedNested = this.cleanEmpty(value)
        if (Object.keys(cleanedNested).length > 0) {
          cleaned[key] = cleanedNested
        }
      } else {
        cleaned[key] = value
      }
    })
    
    return cleaned
  }

  /**
   * 扁平化嵌套對象
   */
  static flatten(obj, prefix = '', separator = '.') {
    const flattened = {}
    
    Object.keys(obj).forEach(key => {
      const value = obj[key]
      const newKey = prefix ? `${prefix}${separator}${key}` : key
      
      if (value && typeof value === 'object' && !Array.isArray(value) && !(value instanceof Date)) {
        Object.assign(flattened, this.flatten(value, newKey, separator))
      } else {
        flattened[newKey] = value
      }
    })
    
    return flattened
  }

  /**
   * 反扁平化對象
   */
  static unflatten(obj, separator = '.') {
    const result = {}
    
    Object.keys(obj).forEach(key => {
      const keys = key.split(separator)
      let current = result
      
      for (let i = 0; i < keys.length - 1; i++) {
        const k = keys[i]
        if (!(k in current)) {
          current[k] = {}
        }
        current = current[k]
      }
      
      current[keys[keys.length - 1]] = obj[key]
    })
    
    return result
  }
}

/**
 * 用戶序列化器
 */
export class UserSerializer extends BaseSerializer {
  /**
   * 序列化用戶為API格式
   */
  static toApiFormat(user) {
    return this.cleanEmpty({
      id: user.id,
      email: user.email,
      name: user.name,
      phone: user.phone,
      avatar: user.avatar,
      roles: user.roles,
      permissions: user.permissions,
      profile: user.profile,
      status: user.status,
      isEmailVerified: user.isEmailVerified,
      isPhoneVerified: user.isPhoneVerified,
      restaurantId: user.restaurantId
    })
  }

  /**
   * 序列化用戶為儲存格式
   */
  static toStorageFormat(user) {
    return this.cleanEmpty({
      id: user.id,
      email: user.email,
      name: user.name,
      phone: user.phone,
      avatar: user.avatar,
      roles: user.roles,
      permissions: user.permissions,
      activeRole: user.activeRole,
      profile: user.profile,
      token: user.token,
      refreshToken: user.refreshToken,
      isEmailVerified: user.isEmailVerified,
      isPhoneVerified: user.isPhoneVerified,
      status: user.status,
      lastLoginAt: user.lastLoginAt,
      restaurantId: user.restaurantId,
      restaurantInfo: user.restaurantInfo,
      createdAt: user.createdAt,
      updatedAt: user.updatedAt
    })
  }

  /**
   * 序列化用戶為顯示格式
   */
  static toDisplayFormat(user) {
    return {
      id: user.id,
      name: user.getDisplayName(),
      fullName: user.getFullName(),
      email: user.email,
      phone: user.phone,
      avatar: user.avatar,
      roles: user.roles,
      activeRole: user.activeRole,
      isVerified: user.isEmailVerified && user.isPhoneVerified,
      profileCompletion: user.getProfileCompletion(),
      accountAge: user.getAccountAge(),
      stats: user.getStats()
    }
  }

  /**
   * 從API回應反序列化
   */
  static fromApiResponse(data) {
    return {
      id: data.id || data.memberId,
      email: data.email,
      name: data.name || data.nickname,
      phone: data.phone,
      avatar: data.avatar,
      roles: Array.isArray(data.roles) ? data.roles : [],
      permissions: Array.isArray(data.permissions) ? data.permissions : [],
      profile: data.profile || {},
      token: data.token,
      refreshToken: data.refreshToken,
      isEmailVerified: Boolean(data.isEmailVerified),
      isPhoneVerified: Boolean(data.isPhoneVerified),
      status: data.status || 'active',
      lastLoginAt: data.lastLoginAt,
      restaurantId: data.restaurantId,
      restaurantInfo: data.restaurantInfo,
      createdAt: data.createdAt,
      updatedAt: data.updatedAt
    }
  }
}

/**
 * 餐廳申請序列化器
 */
export class RestaurantApplicationSerializer extends BaseSerializer {
  /**
   * 序列化申請為API格式
   */
  static toApiFormat(application) {
    return this.cleanEmpty({
      id: application.id,
      applicantId: application.applicantId,
      restaurantName: application.restaurantName,
      description: application.description,
      cuisine: application.cuisine,
      priceRange: application.priceRange,
      contactPerson: application.contactPerson,
      contactPhone: application.contactPhone,
      contactEmail: application.contactEmail,
      address: application.address,
      businessHours: application.businessHours,
      facilities: application.facilities,
      capacity: application.capacity,
      tableCount: application.tableCount,
      documents: application.documents,
      website: application.website,
      socialMedia: application.socialMedia
    })
  }

  /**
   * 序列化申請為顯示格式
   */
  static toDisplayFormat(application) {
    return {
      id: application.id,
      restaurantName: application.restaurantName,
      status: application.status,
      statusText: application.getStatusText(),
      statusColor: application.getStatusColor(),
      fullAddress: application.getFullAddress(),
      businessHoursSummary: application.getBusinessHoursSummary(),
      progress: application.getProgress(),
      canEdit: application.canEdit(),
      canSubmit: application.canSubmit(),
      canCancel: application.canCancel(),
      submittedAt: application.submittedAt,
      reviewedAt: application.reviewedAt,
      createdAt: application.createdAt,
      updatedAt: application.updatedAt
    }
  }

  /**
   * 序列化申請為表單格式
   */
  static toFormFormat(application) {
    return {
      // 基本資訊
      restaurantName: application.restaurantName,
      description: application.description,
      cuisine: application.cuisine,
      priceRange: application.priceRange,
      
      // 聯絡資訊
      contactPerson: application.contactPerson,
      contactPhone: application.contactPhone,
      contactEmail: application.contactEmail,
      
      // 地址資訊
      'address.street': application.address.street,
      'address.city': application.address.city,
      'address.district': application.address.district,
      'address.postalCode': application.address.postalCode,
      
      // 營業資訊
      businessHours: application.businessHours,
      facilities: application.facilities,
      capacity: application.capacity,
      tableCount: application.tableCount,
      
      // 網站和社群媒體
      website: application.website,
      'socialMedia.facebook': application.socialMedia.facebook,
      'socialMedia.instagram': application.socialMedia.instagram,
      'socialMedia.line': application.socialMedia.line
    }
  }

  /**
   * 從表單格式反序列化
   */
  static fromFormFormat(formData) {
    const unflattened = this.unflatten(formData)
    
    return {
      restaurantName: formData.restaurantName,
      description: formData.description,
      cuisine: formData.cuisine,
      priceRange: formData.priceRange,
      contactPerson: formData.contactPerson,
      contactPhone: formData.contactPhone,
      contactEmail: formData.contactEmail,
      address: unflattened.address || {},
      businessHours: formData.businessHours,
      facilities: formData.facilities,
      capacity: formData.capacity,
      tableCount: formData.tableCount,
      website: formData.website,
      socialMedia: unflattened.socialMedia || {}
    }
  }

  /**
   * 從API回應反序列化
   */
  static fromApiResponse(data) {
    return {
      id: data.id,
      applicantId: data.applicantId,
      status: data.status,
      restaurantName: data.restaurantName,
      description: data.description,
      cuisine: Array.isArray(data.cuisine) ? data.cuisine : [],
      priceRange: data.priceRange,
      contactPerson: data.contactPerson,
      contactPhone: data.contactPhone,
      contactEmail: data.contactEmail,
      address: data.address || {},
      businessHours: data.businessHours || {},
      facilities: Array.isArray(data.facilities) ? data.facilities : [],
      capacity: Number(data.capacity) || 0,
      tableCount: Number(data.tableCount) || 0,
      documents: data.documents || {},
      website: data.website,
      socialMedia: data.socialMedia || {},
      reviewerId: data.reviewerId,
      reviewerNotes: data.reviewerNotes,
      rejectionReason: data.rejectionReason,
      reviewedAt: data.reviewedAt,
      submittedAt: data.submittedAt,
      createdAt: data.createdAt,
      updatedAt: data.updatedAt
    }
  }
}

/**
 * 通用序列化工具
 */
export class SerializationUtils {
  /**
   * 轉換駝峰命名為蛇形命名
   */
  static camelToSnake(obj) {
    const converted = {}
    
    Object.keys(obj).forEach(key => {
      const snakeKey = key.replace(/[A-Z]/g, letter => `_${letter.toLowerCase()}`)
      const value = obj[key]
      
      if (value && typeof value === 'object' && !Array.isArray(value) && !(value instanceof Date)) {
        converted[snakeKey] = this.camelToSnake(value)
      } else {
        converted[snakeKey] = value
      }
    })
    
    return converted
  }

  /**
   * 轉換蛇形命名為駝峰命名
   */
  static snakeToCamel(obj) {
    const converted = {}
    
    Object.keys(obj).forEach(key => {
      const camelKey = key.replace(/_([a-z])/g, (match, letter) => letter.toUpperCase())
      const value = obj[key]
      
      if (value && typeof value === 'object' && !Array.isArray(value) && !(value instanceof Date)) {
        converted[camelKey] = this.snakeToCamel(value)
      } else {
        converted[camelKey] = value
      }
    })
    
    return converted
  }

  /**
   * 格式化日期為顯示格式
   */
  static formatDateForDisplay(date) {
    if (!date) return ''
    
    const dateObj = new Date(date)
    if (isNaN(dateObj)) return ''
    
    return dateObj.toLocaleDateString('zh-TW', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    })
  }

  /**
   * 格式化檔案大小
   */
  static formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes'
    
    const k = 1024
    const sizes = ['Bytes', 'KB', 'MB', 'GB']
    const i = Math.floor(Math.log(bytes) / Math.log(k))
    
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i]
  }

  /**
   * 安全的JSON解析
   */
  static safeJsonParse(jsonStr, defaultValue = null) {
    try {
      return JSON.parse(jsonStr)
    } catch {
      return defaultValue
    }
  }

  /**
   * 安全的JSON字符串化
   */
  static safeJsonStringify(obj, defaultValue = '{}') {
    try {
      return JSON.stringify(obj)
    } catch {
      return defaultValue
    }
  }
}

export default {
  BaseSerializer,
  UserSerializer,
  RestaurantApplicationSerializer,
  SerializationUtils
}