/**
 * 統一的資料驗證系統
 * 提供各種常用的驗證函數和規則
 */

// 基本驗證函數
export const validateRequired = (value) => {
  if (value === null || value === undefined) return false
  if (typeof value === 'string') return value.trim().length > 0
  if (Array.isArray(value)) return value.length > 0
  return true
}

export const validateEmail = (email) => {
  if (!email) return false
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  return emailRegex.test(email)
}

export const validatePhone = (phone) => {
  if (!phone) return false
  // 台灣手機號碼格式：09xxxxxxxx 或 +886-9xxxxxxxx
  const phoneRegex = /^(\+886-?)?0?9\d{8}$|^0\d{1,2}-?\d{6,8}$/
  return phoneRegex.test(phone.replace(/\s/g, ''))
}

export const validateUrl = (url) => {
  if (!url) return false
  try {
    new URL(url)
    return true
  } catch {
    return false
  }
}

export const validatePassword = (password) => {
  if (!password) return false
  // 至少8個字符，包含大小寫字母和數字
  const passwordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[a-zA-Z\d@$!%*?&]{8,}$/
  return passwordRegex.test(password)
}

export const validateLength = (value, min = 0, max = Infinity) => {
  if (!value) return min === 0
  const length = typeof value === 'string' ? value.trim().length : value.length
  return length >= min && length <= max
}

export const validateNumber = (value, min = -Infinity, max = Infinity) => {
  const num = Number(value)
  return !isNaN(num) && num >= min && num <= max
}

export const validateDate = (date) => {
  if (!date) return false
  const dateObj = new Date(date)
  return dateObj instanceof Date && !isNaN(dateObj)
}

export const validateTime = (time) => {
  if (!time) return false
  const timeRegex = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/
  return timeRegex.test(time)
}

// 複合驗證函數
export const validateBusinessHours = (businessHours) => {
  if (!businessHours || typeof businessHours !== 'object') return false
  
  const days = ['monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday', 'sunday']
  
  for (const day of days) {
    const hours = businessHours[day]
    if (!hours || typeof hours !== 'object') return false
    
    if (!hours.closed) {
      if (!validateTime(hours.open) || !validateTime(hours.close)) return false
      
      // 檢查開始時間是否早於結束時間
      const [openHour, openMin] = hours.open.split(':').map(Number)
      const [closeHour, closeMin] = hours.close.split(':').map(Number)
      const openMinutes = openHour * 60 + openMin
      const closeMinutes = closeHour * 60 + closeMin
      
      if (openMinutes >= closeMinutes) return false
    }
  }
  
  return true
}

export const validateAddress = (address) => {
  if (!address || typeof address !== 'object') return false
  
  const required = ['street', 'city', 'district']
  return required.every(field => validateRequired(address[field]))
}

export const validateSocialMedia = (socialMedia) => {
  if (!socialMedia || typeof socialMedia !== 'object') return true
  
  const platforms = ['facebook', 'instagram', 'line']
  
  for (const platform of platforms) {
    const url = socialMedia[platform]
    if (url && !validateUrl(url)) return false
  }
  
  return true
}

// 驗證規則類別
export class ValidationRule {
  constructor(validator, message, options = {}) {
    this.validator = validator
    this.message = message
    this.options = options
  }

  validate(value) {
    const isValid = this.validator(value, this.options)
    return {
      isValid,
      message: isValid ? null : this.message
    }
  }
}

// 預定義的驗證規則
export const VALIDATION_RULES = {
  required: new ValidationRule(
    validateRequired,
    '此欄位為必填項目'
  ),
  
  email: new ValidationRule(
    validateEmail,
    '請輸入有效的電子郵件地址'
  ),
  
  phone: new ValidationRule(
    validatePhone,
    '請輸入有效的電話號碼'
  ),
  
  url: new ValidationRule(
    validateUrl,
    '請輸入有效的網址'
  ),
  
  password: new ValidationRule(
    validatePassword,
    '密碼至少需要8個字符，包含大小寫字母和數字'
  ),
  
  minLength: (min) => new ValidationRule(
    (value) => validateLength(value, min),
    `至少需要 ${min} 個字符`
  ),
  
  maxLength: (max) => new ValidationRule(
    (value) => validateLength(value, 0, max),
    `最多只能 ${max} 個字符`
  ),
  
  numberRange: (min, max) => new ValidationRule(
    (value) => validateNumber(value, min, max),
    `數值必須在 ${min} 到 ${max} 之間`
  ),
  
  positiveNumber: new ValidationRule(
    (value) => validateNumber(value, 0),
    '請輸入正數'
  ),
  
  date: new ValidationRule(
    validateDate,
    '請輸入有效的日期'
  ),
  
  time: new ValidationRule(
    validateTime,
    '請輸入有效的時間格式 (HH:MM)'
  )
}

// 驗證器類別
export class Validator {
  constructor() {
    this.rules = {}
  }

  /**
   * 添加驗證規則
   */
  addRule(field, rule) {
    if (!this.rules[field]) {
      this.rules[field] = []
    }
    this.rules[field].push(rule)
    return this
  }

  /**
   * 添加必填規則
   */
  required(field, message) {
    return this.addRule(field, new ValidationRule(
      validateRequired,
      message || '此欄位為必填項目'
    ))
  }

  /**
   * 添加電子郵件規則
   */
  email(field, message) {
    return this.addRule(field, new ValidationRule(
      validateEmail,
      message || '請輸入有效的電子郵件地址'
    ))
  }

  /**
   * 添加電話規則
   */
  phone(field, message) {
    return this.addRule(field, new ValidationRule(
      validatePhone,
      message || '請輸入有效的電話號碼'
    ))
  }

  /**
   * 添加長度規則
   */
  length(field, min, max, message) {
    return this.addRule(field, new ValidationRule(
      (value) => validateLength(value, min, max),
      message || `長度必須在 ${min} 到 ${max} 之間`
    ))
  }

  /**
   * 添加數字範圍規則
   */
  numberRange(field, min, max, message) {
    return this.addRule(field, new ValidationRule(
      (value) => validateNumber(value, min, max),
      message || `數值必須在 ${min} 到 ${max} 之間`
    ))
  }

  /**
   * 添加自定義規則
   */
  custom(field, validator, message) {
    return this.addRule(field, new ValidationRule(validator, message))
  }

  /**
   * 執行驗證
   */
  validate(data) {
    const errors = {}
    let isValid = true

    Object.keys(this.rules).forEach(field => {
      const fieldRules = this.rules[field]
      const value = this.getFieldValue(data, field)

      for (const rule of fieldRules) {
        const result = rule.validate(value)
        if (!result.isValid) {
          errors[field] = result.message
          isValid = false
          break // 只顯示第一個錯誤
        }
      }
    })

    return { isValid, errors }
  }

  /**
   * 獲取嵌套欄位的值
   */
  getFieldValue(data, field) {
    const keys = field.split('.')
    let value = data

    for (const key of keys) {
      if (value && typeof value === 'object') {
        value = value[key]
      } else {
        return undefined
      }
    }

    return value
  }

  /**
   * 清除所有規則
   */
  clear() {
    this.rules = {}
    return this
  }
}

// 便利函數：快速驗證
export const quickValidate = (data, rules) => {
  const validator = new Validator()
  
  Object.keys(rules).forEach(field => {
    const fieldRules = Array.isArray(rules[field]) ? rules[field] : [rules[field]]
    fieldRules.forEach(rule => {
      validator.addRule(field, rule)
    })
  })
  
  return validator.validate(data)
}

// 表單驗證混入
export const formValidationMixin = {
  data() {
    return {
      validationErrors: {},
      isValidating: false
    }
  },
  
  methods: {
    /**
     * 驗證表單
     */
    validateForm(data, rules) {
      this.isValidating = true
      const result = quickValidate(data, rules)
      this.validationErrors = result.errors
      this.isValidating = false
      return result.isValid
    },
    
    /**
     * 清除驗證錯誤
     */
    clearValidationErrors() {
      this.validationErrors = {}
    },
    
    /**
     * 獲取欄位錯誤訊息
     */
    getFieldError(field) {
      return this.validationErrors[field] || null
    },
    
    /**
     * 檢查欄位是否有錯誤
     */
    hasFieldError(field) {
      return !!this.validationErrors[field]
    }
  }
}

export default {
  // 基本驗證函數
  validateRequired,
  validateEmail,
  validatePhone,
  validateUrl,
  validatePassword,
  validateLength,
  validateNumber,
  validateDate,
  validateTime,
  
  // 複合驗證函數
  validateBusinessHours,
  validateAddress,
  validateSocialMedia,
  
  // 類別和規則
  ValidationRule,
  VALIDATION_RULES,
  Validator,
  
  // 便利函數
  quickValidate,
  formValidationMixin
}