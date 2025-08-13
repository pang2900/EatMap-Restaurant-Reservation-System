import { defineStore } from 'pinia'

export const useCustomerBookingStore = defineStore('customerBooking', {
  state: () => ({
    availableTimeSlots: [],
    selectedTimeSlot: null,
    bookingForm: {
      restaurantId: null,
      date: '',
      time: '',
      partySize: 2,
      customerName: '',
      customerPhone: '',
      customerEmail: '',
      specialRequests: ''
    },
    currentBooking: null,
    loading: false,
    error: null,
    step: 1, // 預約流程步驟: 1-選擇時間, 2-填寫資訊, 3-確認預約
    validationErrors: {}
  }),

  getters: {
    isFormValid: (state) => {
      return state.bookingForm.restaurantId &&
             state.bookingForm.date &&
             state.bookingForm.time &&
             state.bookingForm.partySize > 0 &&
             state.bookingForm.customerName.trim() &&
             state.bookingForm.customerPhone.trim() &&
             state.bookingForm.customerEmail.trim() &&
             /\S+@\S+\.\S+/.test(state.bookingForm.customerEmail)
    },

    selectedDateTime: (state) => {
      if (state.bookingForm.date && state.bookingForm.time) {
        return new Date(`${state.bookingForm.date}T${state.bookingForm.time}`)
      }
      return null
    },

    bookingSummary: (state) => {
      return {
        date: state.bookingForm.date,
        time: state.bookingForm.time,
        partySize: state.bookingForm.partySize,
        customerName: state.bookingForm.customerName,
        customerPhone: state.bookingForm.customerPhone,
        customerEmail: state.bookingForm.customerEmail,
        specialRequests: state.bookingForm.specialRequests
      }
    }
  },

  actions: {
    async fetchAvailableTimeSlots(restaurantId, date) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurants/${restaurantId}/available-slots?date=${date}`)
        if (response.ok) {
          const data = await response.json()
          this.availableTimeSlots = data
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async submitBooking() {
      this.loading = true
      try {
        // 驗證表單
        const errors = this.validateBookingForm()
        if (Object.keys(errors).length > 0) {
          this.validationErrors = errors
          throw new Error('請檢查表單資料')
        }

        const response = await fetch('/api/bookings', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(this.bookingForm)
        })
        
        if (response.ok) {
          const booking = await response.json()
          this.currentBooking = booking
          this.resetBookingForm()
          return booking
        } else {
          const errorData = await response.json()
          throw new Error(errorData.message || '預約失敗')
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async checkAvailability(restaurantId, date, time, partySize) {
      try {
        const response = await fetch('/api/restaurants/check-availability', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({
            restaurantId,
            date,
            time,
            partySize
          })
        })
        
        if (response.ok) {
          const result = await response.json()
          return result.available
        }
        return false
      } catch (error) {
        this.error = error.message
        return false
      }
    },

    setBookingForm(field, value) {
      this.bookingForm[field] = value
      
      // 清除該欄位的驗證錯誤
      if (this.validationErrors[field]) {
        delete this.validationErrors[field]
      }
    },

    setSelectedTimeSlot(timeSlot) {
      this.selectedTimeSlot = timeSlot
      this.bookingForm.time = timeSlot.time
    },

    validateBookingForm() {
      const errors = {}
      
      if (!this.bookingForm.restaurantId) {
        errors.restaurantId = '請選擇餐廳'
      }
      
      if (!this.bookingForm.date) {
        errors.date = '請選擇日期'
      }
      
      if (!this.bookingForm.time) {
        errors.time = '請選擇時間'
      }
      
      if (!this.bookingForm.partySize || this.bookingForm.partySize < 1) {
        errors.partySize = '請輸入用餐人數'
      }
      
      if (!this.bookingForm.customerName.trim()) {
        errors.customerName = '請輸入姓名'
      }
      
      if (!this.bookingForm.customerPhone.trim()) {
        errors.customerPhone = '請輸入電話號碼'
      } else if (!/^[0-9-+\s()]+$/.test(this.bookingForm.customerPhone)) {
        errors.customerPhone = '請輸入有效的電話號碼'
      }
      
      if (!this.bookingForm.customerEmail.trim()) {
        errors.customerEmail = '請輸入電子郵件'
      } else if (!/\S+@\S+\.\S+/.test(this.bookingForm.customerEmail)) {
        errors.customerEmail = '請輸入有效的電子郵件格式'
      }
      
      return errors
    },

    resetBookingForm() {
      this.bookingForm = {
        restaurantId: null,
        date: '',
        time: '',
        partySize: 2,
        customerName: '',
        customerPhone: '',
        customerEmail: '',
        specialRequests: ''
      }
      this.selectedTimeSlot = null
      this.step = 1
      this.validationErrors = {}
    },

    setStep(step) {
      this.step = step
    },

    nextStep() {
      if (this.step < 3) {
        this.step += 1
      }
    },

    previousStep() {
      if (this.step > 1) {
        this.step -= 1
      }
    },

    initializeBooking(restaurantId) {
      this.bookingForm.restaurantId = restaurantId
      this.step = 1
    },

    clearError() {
      this.error = null
    },

    clearValidationErrors() {
      this.validationErrors = {}
    }
  }
})