import { defineStore } from 'pinia'

export const useRestaurantReservationsStore = defineStore('restaurantReservations', {
  state: () => ({
    reservations: [],
    timeSlots: [],
    currentReservation: null,
    loading: false,
    error: null,
    filters: {
      date: null,
      status: '',
      search: ''
    },
    settings: {
      maxAdvanceBookingDays: 30,
      minAdvanceBookingHours: 2,
      defaultReservationDuration: 120,
      autoConfirm: false
    }
  }),

  getters: {
    todayReservations: (state) => {
      const today = new Date().toDateString()
      return state.reservations.filter(reservation => 
        new Date(reservation.date).toDateString() === today
      )
    },

    upcomingReservations: (state) => {
      const now = new Date()
      return state.reservations.filter(reservation => 
        new Date(reservation.dateTime) > now
      ).sort((a, b) => new Date(a.dateTime) - new Date(b.dateTime))
    },

    pendingReservations: (state) => {
      return state.reservations.filter(reservation => 
        reservation.status === 'pending'
      )
    },

    reservationsByDate: (state) => {
      const grouped = {}
      state.reservations.forEach(reservation => {
        const date = new Date(reservation.date).toDateString()
        if (!grouped[date]) {
          grouped[date] = []
        }
        grouped[date].push(reservation)
      })
      return grouped
    },

    filteredReservations: (state) => {
      let filtered = state.reservations
      
      if (state.filters.date) {
        const filterDate = new Date(state.filters.date).toDateString()
        filtered = filtered.filter(reservation => 
          new Date(reservation.date).toDateString() === filterDate
        )
      }
      
      if (state.filters.status) {
        filtered = filtered.filter(reservation => 
          reservation.status === state.filters.status
        )
      }
      
      if (state.filters.search) {
        const search = state.filters.search.toLowerCase()
        filtered = filtered.filter(reservation => 
          reservation.customerName.toLowerCase().includes(search) ||
          reservation.customerPhone.includes(search) ||
          reservation.customerEmail.toLowerCase().includes(search)
        )
      }
      
      return filtered
    }
  },

  actions: {
    async fetchReservations(dateRange = null) {
      this.loading = true
      try {
        let url = '/api/restaurant-admin/reservations'
        if (dateRange) {
          const params = new URLSearchParams({
            startDate: dateRange.start,
            endDate: dateRange.end
          })
          url += `?${params}`
        }
        
        const response = await fetch(url)
        if (response.ok) {
          const data = await response.json()
          this.reservations = data
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async fetchTimeSlots(date) {
      try {
        const response = await fetch(`/api/restaurant-admin/time-slots?date=${date}`)
        if (response.ok) {
          const data = await response.json()
          this.timeSlots = data
        }
      } catch (error) {
        this.error = error.message
      }
    },

    async confirmReservation(reservationId) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurant-admin/reservations/${reservationId}/confirm`, {
          method: 'POST'
        })
        
        if (response.ok) {
          const updatedReservation = await response.json()
          const index = this.reservations.findIndex(r => r.id === reservationId)
          if (index !== -1) {
            this.reservations[index] = updatedReservation
          }
          return updatedReservation
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async cancelReservation(reservationId, reason = '') {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurant-admin/reservations/${reservationId}/cancel`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({ reason })
        })
        
        if (response.ok) {
          const updatedReservation = await response.json()
          const index = this.reservations.findIndex(r => r.id === reservationId)
          if (index !== -1) {
            this.reservations[index] = updatedReservation
          }
          return updatedReservation
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async updateReservation(reservationId, updateData) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurant-admin/reservations/${reservationId}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(updateData)
        })
        
        if (response.ok) {
          const updatedReservation = await response.json()
          const index = this.reservations.findIndex(r => r.id === reservationId)
          if (index !== -1) {
            this.reservations[index] = updatedReservation
          }
          return updatedReservation
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async updateReservationSettings(settings) {
      this.loading = true
      try {
        const response = await fetch('/api/restaurant-admin/reservation-settings', {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(settings)
        })
        
        if (response.ok) {
          const updatedSettings = await response.json()
          this.settings = updatedSettings
          return updatedSettings
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async createTimeSlot(timeSlotData) {
      this.loading = true
      try {
        const response = await fetch('/api/restaurant-admin/time-slots', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(timeSlotData)
        })
        
        if (response.ok) {
          const newTimeSlot = await response.json()
          this.timeSlots.push(newTimeSlot)
          return newTimeSlot
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    setCurrentReservation(reservation) {
      this.currentReservation = reservation
    },

    setFilters(filters) {
      this.filters = { ...this.filters, ...filters }
    },

    clearError() {
      this.error = null
    }
  }
})