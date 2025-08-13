import { defineStore } from 'pinia'

export const useAdminUsersStore = defineStore('adminUsers', {
  state: () => ({
    users: [],
    currentUser: null,
    loading: false,
    error: null,
    pagination: {
      page: 1,
      limit: 10,
      total: 0
    },
    filters: {
      role: '',
      status: '',
      search: ''
    }
  }),

  getters: {
    filteredUsers: (state) => {
      let filtered = state.users
      
      if (state.filters.role) {
        filtered = filtered.filter(user => user.roles.includes(state.filters.role))
      }
      
      if (state.filters.status) {
        filtered = filtered.filter(user => user.status === state.filters.status)
      }
      
      if (state.filters.search) {
        const search = state.filters.search.toLowerCase()
        filtered = filtered.filter(user => 
          user.name.toLowerCase().includes(search) ||
          user.email.toLowerCase().includes(search)
        )
      }
      
      return filtered
    },

    totalPages: (state) => {
      return Math.ceil(state.pagination.total / state.pagination.limit)
    }
  },

  actions: {
    async fetchUsers() {
      this.loading = true
      try {
        // API 調用邏輯
        const response = await fetch('/api/admin/users', {
          method: 'GET',
          headers: {
            'Content-Type': 'application/json'
          }
        })
        
        if (response.ok) {
          const data = await response.json()
          this.users = data.users
          this.pagination.total = data.total
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async createUser(userData) {
      this.loading = true
      try {
        const response = await fetch('/api/admin/users', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(userData)
        })
        
        if (response.ok) {
          const newUser = await response.json()
          this.users.push(newUser)
          return newUser
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async updateUser(userId, userData) {
      this.loading = true
      try {
        const response = await fetch(`/api/admin/users/${userId}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(userData)
        })
        
        if (response.ok) {
          const updatedUser = await response.json()
          const index = this.users.findIndex(user => user.id === userId)
          if (index !== -1) {
            this.users[index] = updatedUser
          }
          return updatedUser
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async deleteUser(userId) {
      this.loading = true
      try {
        const response = await fetch(`/api/admin/users/${userId}`, {
          method: 'DELETE'
        })
        
        if (response.ok) {
          this.users = this.users.filter(user => user.id !== userId)
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    setFilters(filters) {
      this.filters = { ...this.filters, ...filters }
    },

    setPagination(pagination) {
      this.pagination = { ...this.pagination, ...pagination }
    },

    clearError() {
      this.error = null
    }
  }
})