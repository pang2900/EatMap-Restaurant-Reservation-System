import { defineStore } from 'pinia'

export const useAdminRestaurantsStore = defineStore('adminRestaurants', {
  state: () => ({
    restaurants: [],
    applications: [],
    currentRestaurant: null,
    currentApplication: null,
    loading: false,
    error: null,
    filters: {
      status: '',
      search: '',
      dateRange: null
    }
  }),

  getters: {
    pendingApplications: (state) => {
      return state.applications.filter(app => app.status === 'PENDING')
    },

    approvedRestaurants: (state) => {
      return state.restaurants.filter(restaurant => restaurant.status === 'APPROVED')
    },

    filteredApplications: (state) => {
      let filtered = state.applications
      
      if (state.filters.status) {
        filtered = filtered.filter(app => app.status === state.filters.status)
      }
      
      if (state.filters.search) {
        const search = state.filters.search.toLowerCase()
        filtered = filtered.filter(app => 
          app.restaurantName.toLowerCase().includes(search) ||
          app.applicantName.toLowerCase().includes(search)
        )
      }
      
      return filtered
    }
  },

  actions: {
    async fetchRestaurants() {
      this.loading = true
      try {
        const response = await fetch('/api/admin/restaurants')
        if (response.ok) {
          const data = await response.json()
          this.restaurants = data
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async fetchApplications() {
      this.loading = true
      try {
        const response = await fetch('/api/admin/restaurant-applications')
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

    async approveApplication(applicationId, reviewNotes = '') {
      this.loading = true
      try {
        const response = await fetch(`/api/admin/restaurant-applications/${applicationId}/approve`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({ reviewNotes })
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

    async rejectApplication(applicationId, reviewNotes = '') {
      this.loading = true
      try {
        const response = await fetch(`/api/admin/restaurant-applications/${applicationId}/reject`, {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({ reviewNotes })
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

    async updateRestaurantStatus(restaurantId, status) {
      this.loading = true
      try {
        const response = await fetch(`/api/admin/restaurants/${restaurantId}/status`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({ status })
        })
        
        if (response.ok) {
          const updatedRestaurant = await response.json()
          const index = this.restaurants.findIndex(restaurant => restaurant.id === restaurantId)
          if (index !== -1) {
            this.restaurants[index] = updatedRestaurant
          }
          return updatedRestaurant
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    setCurrentApplication(application) {
      this.currentApplication = application
    },

    setCurrentRestaurant(restaurant) {
      this.currentRestaurant = restaurant
    },

    setFilters(filters) {
      this.filters = { ...this.filters, ...filters }
    },

    clearError() {
      this.error = null
    }
  }
})