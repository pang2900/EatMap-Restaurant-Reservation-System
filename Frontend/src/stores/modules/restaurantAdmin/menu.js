import { defineStore } from 'pinia'

export const useRestaurantMenuStore = defineStore('restaurantMenu', {
  state: () => ({
    menuItems: [],
    categories: [],
    currentItem: null,
    loading: false,
    error: null,
    filters: {
      category: '',
      status: '',
      search: ''
    }
  }),

  getters: {
    activeMenuItems: (state) => {
      return state.menuItems.filter(item => item.status === 'active')
    },

    itemsByCategory: (state) => {
      const grouped = {}
      state.menuItems.forEach(item => {
        const categoryName = item.category?.name || '未分類'
        if (!grouped[categoryName]) {
          grouped[categoryName] = []
        }
        grouped[categoryName].push(item)
      })
      return grouped
    },

    filteredMenuItems: (state) => {
      let filtered = state.menuItems
      
      if (state.filters.category) {
        filtered = filtered.filter(item => item.categoryId === state.filters.category)
      }
      
      if (state.filters.status) {
        filtered = filtered.filter(item => item.status === state.filters.status)
      }
      
      if (state.filters.search) {
        const search = state.filters.search.toLowerCase()
        filtered = filtered.filter(item => 
          item.name.toLowerCase().includes(search) ||
          item.description.toLowerCase().includes(search)
        )
      }
      
      return filtered
    }
  },

  actions: {
    async fetchMenuItems() {
      this.loading = true
      try {
        const response = await fetch('/api/restaurant-admin/menu/items')
        if (response.ok) {
          const data = await response.json()
          this.menuItems = data
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async fetchCategories() {
      try {
        const response = await fetch('/api/restaurant-admin/menu/categories')
        if (response.ok) {
          const data = await response.json()
          this.categories = data
        }
      } catch (error) {
        this.error = error.message
      }
    },

    async createMenuItem(itemData) {
      this.loading = true
      try {
        const response = await fetch('/api/restaurant-admin/menu/items', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(itemData)
        })
        
        if (response.ok) {
          const newItem = await response.json()
          this.menuItems.push(newItem)
          return newItem
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async updateMenuItem(itemId, itemData) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurant-admin/menu/items/${itemId}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(itemData)
        })
        
        if (response.ok) {
          const updatedItem = await response.json()
          const index = this.menuItems.findIndex(item => item.id === itemId)
          if (index !== -1) {
            this.menuItems[index] = updatedItem
          }
          return updatedItem
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async deleteMenuItem(itemId) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurant-admin/menu/items/${itemId}`, {
          method: 'DELETE'
        })
        
        if (response.ok) {
          this.menuItems = this.menuItems.filter(item => item.id !== itemId)
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async createCategory(categoryData) {
      this.loading = true
      try {
        const response = await fetch('/api/restaurant-admin/menu/categories', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(categoryData)
        })
        
        if (response.ok) {
          const newCategory = await response.json()
          this.categories.push(newCategory)
          return newCategory
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async updateCategory(categoryId, categoryData) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurant-admin/menu/categories/${categoryId}`, {
          method: 'PUT',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify(categoryData)
        })
        
        if (response.ok) {
          const updatedCategory = await response.json()
          const index = this.categories.findIndex(cat => cat.id === categoryId)
          if (index !== -1) {
            this.categories[index] = updatedCategory
          }
          return updatedCategory
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async bulkUpdatePrices(action, value) {
      this.loading = true
      try {
        const response = await fetch('/api/restaurant-admin/menu/bulk-price-update', {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({ action, value })
        })
        
        if (response.ok) {
          const updatedItems = await response.json()
          // 更新本地狀態
          updatedItems.forEach(updatedItem => {
            const index = this.menuItems.findIndex(item => item.id === updatedItem.id)
            if (index !== -1) {
              this.menuItems[index] = updatedItem
            }
          })
          return updatedItems
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    setCurrentItem(item) {
      this.currentItem = item
    },

    setFilters(filters) {
      this.filters = { ...this.filters, ...filters }
    },

    clearError() {
      this.error = null
    }
  }
})