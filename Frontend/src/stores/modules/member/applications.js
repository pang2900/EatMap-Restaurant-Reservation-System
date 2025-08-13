import { defineStore } from 'pinia'

export const useMemberApplicationsStore = defineStore('memberApplications', {
  state: () => ({
    applications: [],
    currentApplication: null,
    loading: false,
    error: null,
    applicationForm: {
      restaurantName: '',
      businessLicense: '',
      address: '',
      phone: '',
      email: '',
      description: '',
      cuisineType: '',
      operatingHours: {
        monday: { open: '', close: '', closed: false },
        tuesday: { open: '', close: '', closed: false },
        wednesday: { open: '', close: '', closed: false },
        thursday: { open: '', close: '', closed: false },
        friday: { open: '', close: '', closed: false },
        saturday: { open: '', close: '', closed: false },
        sunday: { open: '', close: '', closed: false }
      },
      documents: []
    }
  }),

  getters: {
    latestApplication: (state) => {
      return state.applications.length > 0 
        ? state.applications.sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt))[0]
        : null
    },

    pendingApplications: (state) => {
      return state.applications.filter(app => app.status === 'PENDING')
    },

    approvedApplications: (state) => {
      return state.applications.filter(app => app.status === 'APPROVED')
    },

    rejectedApplications: (state) => {
      return state.applications.filter(app => app.status === 'REJECTED')
    },

    canApply: (state) => {
      // 檢查是否可以申請（沒有待審核的申請）
      return !state.applications.some(app => app.status === 'PENDING')
    },

    applicationProgress: (state) => {
      if (!state.currentApplication) return 0
      
      const requiredFields = [
        'restaurantName', 'businessLicense', 'address', 
        'phone', 'email', 'description', 'cuisineType'
      ]
      
      const completedFields = requiredFields.filter(field => 
        state.applicationForm[field] && state.applicationForm[field].trim() !== ''
      )
      
      return Math.round((completedFields.length / requiredFields.length) * 100)
    }
  },

  actions: {
    async fetchApplications() {
      this.loading = true
      try {
        const response = await fetch('/api/member/restaurant-applications')
        if (response.ok) {
          const data = await response.json()
          this.applications = data
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async submitApplication(applicationData) {
      this.loading = true
      try {
        const response = await fetch('/api/member/restaurant-applications', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(applicationData)
        })
        
        if (response.ok) {
          const newApplication = await response.json()
          this.applications.push(newApplication)
          this.resetApplicationForm()
          return newApplication
        } else {
          const errorData = await response.json()
          throw new Error(errorData.message || '申請提交失敗')
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async updateApplication(applicationId, updateData) {
      this.loading = true
      try {
        const response = await fetch(`/api/member/restaurant-applications/${applicationId}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(updateData)
        })
        
        if (response.ok) {
          const updatedApplication = await response.json()
          const index = this.applications.findIndex(app => app.id === applicationId)
          if (index !== -1) {
            this.applications[index] = updatedApplication
          }
          return updatedApplication
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async uploadDocument(file, documentType) {
      this.loading = true
      try {
        const formData = new FormData()
        formData.append('file', file)
        formData.append('type', documentType)
        
        const response = await fetch('/api/member/restaurant-applications/documents', {
          method: 'POST',
          body: formData
        })
        
        if (response.ok) {
          const document = await response.json()
          this.applicationForm.documents.push(document)
          return document
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async deleteDocument(documentId) {
      try {
        const response = await fetch(`/api/member/restaurant-applications/documents/${documentId}`, {
          method: 'DELETE'
        })
        
        if (response.ok) {
          this.applicationForm.documents = this.applicationForm.documents.filter(
            doc => doc.id !== documentId
          )
        }
      } catch (error) {
        this.error = error.message
        throw error
      }
    },

    updateApplicationForm(field, value) {
      if (field.includes('.')) {
        // 處理嵌套欄位，如 operatingHours.monday.open
        const keys = field.split('.')
        let current = this.applicationForm
        
        for (let i = 0; i < keys.length - 1; i++) {
          current = current[keys[i]]
        }
        
        current[keys[keys.length - 1]] = value
      } else {
        this.applicationForm[field] = value
      }
    },

    validateApplicationForm() {
      const errors = {}
      
      if (!this.applicationForm.restaurantName.trim()) {
        errors.restaurantName = '請輸入餐廳名稱'
      }
      
      if (!this.applicationForm.businessLicense.trim()) {
        errors.businessLicense = '請輸入營業執照號碼'
      }
      
      if (!this.applicationForm.address.trim()) {
        errors.address = '請輸入餐廳地址'
      }
      
      if (!this.applicationForm.phone.trim()) {
        errors.phone = '請輸入聯絡電話'
      }
      
      if (!this.applicationForm.email.trim()) {
        errors.email = '請輸入電子郵件'
      } else if (!/\S+@\S+\.\S+/.test(this.applicationForm.email)) {
        errors.email = '請輸入有效的電子郵件格式'
      }
      
      if (!this.applicationForm.description.trim()) {
        errors.description = '請輸入餐廳描述'
      }
      
      if (!this.applicationForm.cuisineType.trim()) {
        errors.cuisineType = '請選擇料理類型'
      }
      
      return errors
    },

    resetApplicationForm() {
      this.applicationForm = {
        restaurantName: '',
        businessLicense: '',
        address: '',
        phone: '',
        email: '',
        description: '',
        cuisineType: '',
        operatingHours: {
          monday: { open: '', close: '', closed: false },
          tuesday: { open: '', close: '', closed: false },
          wednesday: { open: '', close: '', closed: false },
          thursday: { open: '', close: '', closed: false },
          friday: { open: '', close: '', closed: false },
          saturday: { open: '', close: '', closed: false },
          sunday: { open: '', close: '', closed: false }
        },
        documents: []
      }
    },

    setCurrentApplication(application) {
      this.currentApplication = application
    },

    clearError() {
      this.error = null
    }
  }
})