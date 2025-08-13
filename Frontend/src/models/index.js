/**
 * 模型工廠和統一導出
 * 提供模型的創建、管理和工具函數
 */

import User from './User'
import RestaurantApplication, { APPLICATION_STATUS, APPLICATION_STATUS_TEXT, APPLICATION_STATUS_COLOR } from './RestaurantApplication'
import { UserSerializer, RestaurantApplicationSerializer } from '@/utils/serialization'

/**
 * 模型工廠類別
 */
export class ModelFactory {
  /**
   * 創建User實例
   */
  static createUser(data = {}) {
    return new User(data)
  }

  /**
   * 從API回應創建User實例
   */
  static createUserFromApi(apiData) {
    const normalizedData = UserSerializer.fromApiResponse(apiData)
    return new User(normalizedData)
  }

  /**
   * 從儲存資料創建User實例
   */
  static createUserFromStorage(storageData) {
    return new User(storageData)
  }

  /**
   * 創建RestaurantApplication實例
   */
  static createRestaurantApplication(data = {}) {
    return new RestaurantApplication(data)
  }

  /**
   * 從API回應創建RestaurantApplication實例
   */
  static createRestaurantApplicationFromApi(apiData) {
    const normalizedData = RestaurantApplicationSerializer.fromApiResponse(apiData)
    return new RestaurantApplication(normalizedData)
  }

  /**
   * 從表單資料創建RestaurantApplication實例
   */
  static createRestaurantApplicationFromForm(formData) {
    const normalizedData = RestaurantApplicationSerializer.fromFormFormat(formData)
    return new RestaurantApplication(normalizedData)
  }

  /**
   * 批量創建模型實例
   */
  static createBatch(ModelClass, dataArray) {
    if (!Array.isArray(dataArray)) return []
    return dataArray.map(data => new ModelClass(data))
  }

  /**
   * 驗證模型類型
   */
  static isUser(obj) {
    return obj instanceof User
  }

  static isRestaurantApplication(obj) {
    return obj instanceof RestaurantApplication
  }

  /**
   * 獲取模型類型名稱
   */
  static getModelType(obj) {
    if (obj instanceof User) return 'User'
    if (obj instanceof RestaurantApplication) return 'RestaurantApplication'
    return 'Unknown'
  }
}

/**
 * 模型管理器
 */
export class ModelManager {
  constructor() {
    this.cache = new Map()
    this.observers = new Map()
  }

  /**
   * 緩存模型實例
   */
  cache(key, model) {
    this.cache.set(key, model)
    this.notifyObservers(key, 'cached', model)
    return model
  }

  /**
   * 獲取緩存的模型實例
   */
  getCached(key) {
    return this.cache.get(key)
  }

  /**
   * 移除緩存
   */
  removeCached(key) {
    const model = this.cache.get(key)
    this.cache.delete(key)
    this.notifyObservers(key, 'removed', model)
    return model
  }

  /**
   * 清除所有緩存
   */
  clearCache() {
    this.cache.clear()
    this.notifyObservers('*', 'cleared', null)
  }

  /**
   * 添加觀察者
   */
  addObserver(key, callback) {
    if (!this.observers.has(key)) {
      this.observers.set(key, [])
    }
    this.observers.get(key).push(callback)
  }

  /**
   * 移除觀察者
   */
  removeObserver(key, callback) {
    const observers = this.observers.get(key)
    if (observers) {
      const index = observers.indexOf(callback)
      if (index > -1) {
        observers.splice(index, 1)
      }
    }
  }

  /**
   * 通知觀察者
   */
  notifyObservers(key, action, model) {
    const observers = this.observers.get(key) || []
    const globalObservers = this.observers.get('*') || []
    
    (observers.concat(globalObservers)).forEach(callback => {
      try {
        callback(key, action, model)
      } catch (error) {
        console.error('Observer callback error:', error)
      }
    })
  }

  /**
   * 獲取緩存統計
   */
  getCacheStats() {
    const stats = {
      total: this.cache.size,
      byType: {}
    }

    this.cache.forEach(model => {
      const type = ModelFactory.getModelType(model)
      stats.byType[type] = (stats.byType[type] || 0) + 1
    })

    return stats
  }
}

/**
 * 模型工具函數
 */
export const ModelUtils = {
  /**
   * 比較兩個模型是否相等
   */
  isEqual(model1, model2) {
    if (!model1 || !model2) return model1 === model2
    if (ModelFactory.getModelType(model1) !== ModelFactory.getModelType(model2)) return false
    
    // 比較ID
    if (model1.id && model2.id) {
      return model1.id === model2.id
    }
    
    // 深度比較
    return JSON.stringify(model1) === JSON.stringify(model2)
  },

  /**
   * 合併模型資料
   */
  merge(target, source) {
    if (!target || !source) return target
    if (ModelFactory.getModelType(target) !== ModelFactory.getModelType(source)) {
      throw new Error('Cannot merge different model types')
    }
    
    return target.update(source)
  },

  /**
   * 驗證模型陣列
   */
  validateArray(models) {
    if (!Array.isArray(models)) return { isValid: false, errors: ['Not an array'] }
    
    const errors = []
    let isValid = true

    models.forEach((model, index) => {
      if (typeof model.validate === 'function') {
        const validation = model.validate()
        if (!validation.isValid) {
          isValid = false
          errors.push(`Item ${index}: ${Object.values(validation.errors).join(', ')}`)
        }
      }
    })

    return { isValid, errors }
  },

  /**
   * 排序模型陣列
   */
  sort(models, field, direction = 'asc') {
    if (!Array.isArray(models)) return []
    
    return models.sort((a, b) => {
      let aValue = a[field]
      let bValue = b[field]
      
      // 處理日期
      if (aValue instanceof Date) aValue = aValue.getTime()
      if (bValue instanceof Date) bValue = bValue.getTime()
      
      // 處理字符串
      if (typeof aValue === 'string') aValue = aValue.toLowerCase()
      if (typeof bValue === 'string') bValue = bValue.toLowerCase()
      
      if (direction === 'desc') {
        return bValue > aValue ? 1 : bValue < aValue ? -1 : 0
      } else {
        return aValue > bValue ? 1 : aValue < bValue ? -1 : 0
      }
    })
  },

  /**
   * 過濾模型陣列
   */
  filter(models, predicate) {
    if (!Array.isArray(models)) return []
    return models.filter(predicate)
  },

  /**
   * 分組模型陣列
   */
  groupBy(models, field) {
    if (!Array.isArray(models)) return {}
    
    return models.reduce((groups, model) => {
      const key = model[field]
      if (!groups[key]) {
        groups[key] = []
      }
      groups[key].push(model)
      return groups
    }, {})
  },

  /**
   * 分頁模型陣列
   */
  paginate(models, page = 1, pageSize = 10) {
    if (!Array.isArray(models)) return { data: [], total: 0, page, pageSize, totalPages: 0 }
    
    const total = models.length
    const totalPages = Math.ceil(total / pageSize)
    const startIndex = (page - 1) * pageSize
    const endIndex = startIndex + pageSize
    const data = models.slice(startIndex, endIndex)
    
    return {
      data,
      total,
      page,
      pageSize,
      totalPages,
      hasNext: page < totalPages,
      hasPrev: page > 1
    }
  }
}

// 創建全域模型管理器實例
export const modelManager = new ModelManager()

// 導出所有模型和相關工具
export {
  User,
  RestaurantApplication,
  APPLICATION_STATUS,
  APPLICATION_STATUS_TEXT,
  APPLICATION_STATUS_COLOR,
  UserSerializer,
  RestaurantApplicationSerializer
}

export default {
  ModelFactory,
  ModelManager,
  ModelUtils,
  modelManager,
  User,
  RestaurantApplication,
  APPLICATION_STATUS,
  APPLICATION_STATUS_TEXT,
  APPLICATION_STATUS_COLOR
}