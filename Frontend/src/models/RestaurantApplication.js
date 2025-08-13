/**
 * 餐廳申請模型類別
 * 處理餐廳申請流程的資料模型和業務邏輯
 */

import { validateRequired, validateEmail, validatePhone, validateUrl } from '@/utils/validation'

// 申請狀態常數
export const APPLICATION_STATUS = {
  DRAFT: 'DRAFT',           // 草稿
  SUBMITTED: 'SUBMITTED',   // 已提交
  REVIEWING: 'REVIEWING',   // 審核中
  APPROVED: 'APPROVED',     // 已通過
  REJECTED: 'REJECTED',     // 已拒絕
  CANCELLED: 'CANCELLED'    // 已取消
}

// 申請狀態顯示文字
export const APPLICATION_STATUS_TEXT = {
  [APPLICATION_STATUS.DRAFT]: '草稿',
  [APPLICATION_STATUS.SUBMITTED]: '已提交',
  [APPLICATION_STATUS.REVIEWING]: '審核中',
  [APPLICATION_STATUS.APPROVED]: '已通過',
  [APPLICATION_STATUS.REJECTED]: '已拒絕',
  [APPLICATION_STATUS.CANCELLED]: '已取消'
}

// 申請狀態顏色
export const APPLICATION_STATUS_COLOR = {
  [APPLICATION_STATUS.DRAFT]: 'gray',
  [APPLICATION_STATUS.SUBMITTED]: 'blue',
  [APPLICATION_STATUS.REVIEWING]: 'orange',
  [APPLICATION_STATUS.APPROVED]: 'green',
  [APPLICATION_STATUS.REJECTED]: 'red',
  [APPLICATION_STATUS.CANCELLED]: 'gray'
}

export class RestaurantApplication {
  constructor(data = {}) {
    // 基本資訊
    this.id = data.id || null
    this.applicantId = data.applicantId || null
    this.status = data.status || APPLICATION_STATUS.DRAFT
    
    // 餐廳基本資訊
    this.restaurantName = data.restaurantName || ''
    this.description = data.description || ''
    this.cuisine = data.cuisine || []
    this.priceRange = data.priceRange || ''
    
    // 聯絡資訊
    this.contactPerson = data.contactPerson || ''
    this.contactPhone = data.contactPhone || ''
    this.contactEmail = data.contactEmail || ''
    
    // 地址資訊
    this.address = {
      street: data.address?.street || '',
      city: data.address?.city || '',
      district: data.address?.district || '',
      postalCode: data.address?.postalCode || '',
      coordinates: data.address?.coordinates || null
    }
    
    // 營業資訊
    this.businessHours = data.businessHours || {
      monday: { open: '', close: '', closed: false },
      tuesday: { open: '', close: '', closed: false },
      wednesday: { open: '', close: '', closed: false },
      thursday: { open: '', close: '', closed: false },
      friday: { open: '', close: '', closed: false },
      saturday: { open: '', close: '', closed: false },
      sunday: { open: '', close: '', closed: false }
    }
    
    // 設施資訊
    this.facilities = data.facilities || []
    this.capacity = data.capacity || 0
    this.tableCount = data.tableCount || 0
    
    // 證照和文件
    this.documents = data.documents || {
      businessLicense: null,
      foodSafetyLicense: null,
      identityDocument: null,
      photos: []
    }
    
    // 網站和社群媒體
    this.website = data.website || ''
    this.socialMedia = data.socialMedia || {
      facebook: '',
      instagram: '',
      line: ''
    }
    
    // 審核相關
    this.reviewerId = data.reviewerId || null
    this.reviewerNotes = data.reviewerNotes || ''
    this.rejectionReason = data.rejectionReason || ''
    this.reviewedAt = data.reviewedAt || null
    
    // 時間戳記
    this.submittedAt = data.submittedAt || null
    this.createdAt = data.createdAt || null
    this.updatedAt = data.updatedAt || null
  }

  /**
   * 驗證申請資料
   */
  validate() {
    const errors = {}

    // 基本資訊驗證
    if (!validateRequired(this.restaurantName)) {
      errors.restaurantName = '餐廳名稱為必填項目'
    }

    if (!validateRequired(this.description)) {
      errors.description = '餐廳描述為必填項目'
    }

    if (!this.cuisine || this.cuisine.length === 0) {
      errors.cuisine = '請至少選擇一種料理類型'
    }

    if (!validateRequired(this.priceRange)) {
      errors.priceRange = '價格範圍為必填項目'
    }

    // 聯絡資訊驗證
    if (!validateRequired(this.contactPerson)) {
      errors.contactPerson = '聯絡人姓名為必填項目'
    }

    if (!validateRequired(this.contactPhone)) {
      errors.contactPhone = '聯絡電話為必填項目'
    } else if (!validatePhone(this.contactPhone)) {
      errors.contactPhone = '聯絡電話格式不正確'
    }

    if (!validateRequired(this.contactEmail)) {
      errors.contactEmail = '聯絡信箱為必填項目'
    } else if (!validateEmail(this.contactEmail)) {
      errors.contactEmail = '聯絡信箱格式不正確'
    }

    // 地址驗證
    if (!validateRequired(this.address.street)) {
      errors['address.street'] = '街道地址為必填項目'
    }

    if (!validateRequired(this.address.city)) {
      errors['address.city'] = '城市為必填項目'
    }

    if (!validateRequired(this.address.district)) {
      errors['address.district'] = '區域為必填項目'
    }

    // 營業時間驗證
    const hasOpenHours = Object.values(this.businessHours).some(day => 
      !day.closed && day.open && day.close
    )
    if (!hasOpenHours) {
      errors.businessHours = '請至少設定一天的營業時間'
    }

    // 容量驗證
    if (!this.capacity || this.capacity <= 0) {
      errors.capacity = '請輸入有效的容納人數'
    }

    if (!this.tableCount || this.tableCount <= 0) {
      errors.tableCount = '請輸入有效的桌數'
    }

    // 網站驗證（如果有填寫）
    if (this.website && !validateUrl(this.website)) {
      errors.website = '網站網址格式不正確'
    }

    // 必要文件驗證
    if (!this.documents.businessLicense) {
      errors['documents.businessLicense'] = '營業執照為必要文件'
    }

    if (!this.documents.foodSafetyLicense) {
      errors['documents.foodSafetyLicense'] = '食品安全許可證為必要文件'
    }

    if (!this.documents.identityDocument) {
      errors['documents.identityDocument'] = '身分證明文件為必要文件'
    }

    return {
      isValid: Object.keys(errors).length === 0,
      errors
    }
  }

  /**
   * 檢查是否可以提交
   */
  canSubmit() {
    return this.status === APPLICATION_STATUS.DRAFT && this.validate().isValid
  }

  /**
   * 檢查是否可以編輯
   */
  canEdit() {
    return [APPLICATION_STATUS.DRAFT, APPLICATION_STATUS.REJECTED].includes(this.status)
  }

  /**
   * 檢查是否可以取消
   */
  canCancel() {
    return [APPLICATION_STATUS.DRAFT, APPLICATION_STATUS.SUBMITTED].includes(this.status)
  }

  /**
   * 提交申請
   */
  submit() {
    if (!this.canSubmit()) {
      throw new Error('申請無法提交')
    }
    
    this.status = APPLICATION_STATUS.SUBMITTED
    this.submittedAt = new Date().toISOString()
    this.updatedAt = new Date().toISOString()
    
    return this
  }

  /**
   * 開始審核
   */
  startReview(reviewerId) {
    if (this.status !== APPLICATION_STATUS.SUBMITTED) {
      throw new Error('只能審核已提交的申請')
    }
    
    this.status = APPLICATION_STATUS.REVIEWING
    this.reviewerId = reviewerId
    this.updatedAt = new Date().toISOString()
    
    return this
  }

  /**
   * 通過申請
   */
  approve(reviewerId, notes = '') {
    if (this.status !== APPLICATION_STATUS.REVIEWING) {
      throw new Error('只能通過審核中的申請')
    }
    
    this.status = APPLICATION_STATUS.APPROVED
    this.reviewerId = reviewerId
    this.reviewerNotes = notes
    this.reviewedAt = new Date().toISOString()
    this.updatedAt = new Date().toISOString()
    
    return this
  }

  /**
   * 拒絕申請
   */
  reject(reviewerId, reason, notes = '') {
    if (this.status !== APPLICATION_STATUS.REVIEWING) {
      throw new Error('只能拒絕審核中的申請')
    }
    
    this.status = APPLICATION_STATUS.REJECTED
    this.reviewerId = reviewerId
    this.rejectionReason = reason
    this.reviewerNotes = notes
    this.reviewedAt = new Date().toISOString()
    this.updatedAt = new Date().toISOString()
    
    return this
  }

  /**
   * 取消申請
   */
  cancel() {
    if (!this.canCancel()) {
      throw new Error('申請無法取消')
    }
    
    this.status = APPLICATION_STATUS.CANCELLED
    this.updatedAt = new Date().toISOString()
    
    return this
  }

  /**
   * 獲取狀態顯示文字
   */
  getStatusText() {
    return APPLICATION_STATUS_TEXT[this.status] || '未知狀態'
  }

  /**
   * 獲取狀態顏色
   */
  getStatusColor() {
    return APPLICATION_STATUS_COLOR[this.status] || 'gray'
  }

  /**
   * 獲取完整地址
   */
  getFullAddress() {
    const { city, district, street } = this.address
    return [city, district, street].filter(Boolean).join('')
  }

  /**
   * 獲取營業時間摘要
   */
  getBusinessHoursSummary() {
    const openDays = Object.entries(this.businessHours)
      .filter(([, hours]) => !hours.closed && hours.open && hours.close)
      .map(([day]) => day)
    
    if (openDays.length === 0) return '未設定'
    if (openDays.length === 7) return '每日營業'
    
    return `${openDays.length}天營業`
  }

  /**
   * 序列化為API格式
   */
  toApiFormat() {
    return {
      id: this.id,
      applicantId: this.applicantId,
      restaurantName: this.restaurantName,
      description: this.description,
      cuisine: this.cuisine,
      priceRange: this.priceRange,
      contactPerson: this.contactPerson,
      contactPhone: this.contactPhone,
      contactEmail: this.contactEmail,
      address: this.address,
      businessHours: this.businessHours,
      facilities: this.facilities,
      capacity: this.capacity,
      tableCount: this.tableCount,
      documents: this.documents,
      website: this.website,
      socialMedia: this.socialMedia
    }
  }

  /**
   * 從API回應建立實例
   */
  static fromApiResponse(data) {
    return new RestaurantApplication(data)
  }

  /**
   * 更新申請資料
   */
  update(data) {
    if (!this.canEdit()) {
      throw new Error('申請目前無法編輯')
    }
    
    Object.keys(data).forEach(key => {
      if (key === 'address' && typeof data.address === 'object') {
        this.address = { ...this.address, ...data.address }
      } else if (key === 'businessHours' && typeof data.businessHours === 'object') {
        this.businessHours = { ...this.businessHours, ...data.businessHours }
      } else if (key === 'documents' && typeof data.documents === 'object') {
        this.documents = { ...this.documents, ...data.documents }
      } else if (key === 'socialMedia' && typeof data.socialMedia === 'object') {
        this.socialMedia = { ...this.socialMedia, ...data.socialMedia }
      } else if (this.hasOwnProperty(key)) {
        this[key] = data[key]
      }
    })
    
    this.updatedAt = new Date().toISOString()
    return this
  }

  /**
   * 複製申請實例
   */
  clone() {
    return new RestaurantApplication(JSON.parse(JSON.stringify(this)))
  }

  /**
   * 獲取申請進度百分比
   */
  getProgress() {
    const validation = this.validate()
    if (validation.isValid) return 100
    
    const totalFields = 15 // 大概的必填欄位數量
    const errorCount = Object.keys(validation.errors).length
    return Math.max(0, Math.round(((totalFields - errorCount) / totalFields) * 100))
  }
}

export default RestaurantApplication