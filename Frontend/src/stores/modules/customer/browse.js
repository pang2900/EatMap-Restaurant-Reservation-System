import { defineStore } from 'pinia'

export const useCustomerBrowseStore = defineStore('customerBrowse', {
  state: () => ({
    restaurants: [],
    featuredRestaurants: [],
    currentRestaurant: null,
    loading: false,
    error: null,
    filters: {
      location: null,
      cuisine: '',
      priceRange: '',
      rating: 0,
      openNow: false,
      hasAvailability: false
    },
    searchQuery: '',
    sortBy: 'rating', // rating, distance, price, name
    viewMode: 'grid', // grid, list, map
    pagination: {
      page: 1,
      limit: 12,
      total: 0
    }
  }),

  getters: {
    filteredRestaurants: (state) => {
      let filtered = state.restaurants
      
      // 搜尋查詢
      if (state.searchQuery) {
        const query = state.searchQuery.toLowerCase()
        filtered = filtered.filter(restaurant => 
          restaurant.name.toLowerCase().includes(query) ||
          restaurant.description.toLowerCase().includes(query) ||
          restaurant.cuisineType.toLowerCase().includes(query)
        )
      }
      
      // 料理類型篩選
      if (state.filters.cuisine) {
        filtered = filtered.filter(restaurant => 
          restaurant.cuisineType === state.filters.cuisine
        )
      }
      
      // 價格範圍篩選
      if (state.filters.priceRange) {
        filtered = filtered.filter(restaurant => 
          restaurant.priceRange === state.filters.priceRange
        )
      }
      
      // 評分篩選
      if (state.filters.rating > 0) {
        filtered = filtered.filter(restaurant => 
          restaurant.rating >= state.filters.rating
        )
      }
      
      // 營業中篩選
      if (state.filters.openNow) {
        const now = new Date()
        const currentTime = now.getHours() * 100 + now.getMinutes()
        const currentDay = ['sunday', 'monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday'][now.getDay()]
        
        filtered = filtered.filter(restaurant => {
          const hours = restaurant.operatingHours?.[currentDay]
          if (!hours || hours.closed) return false
          
          const openTime = parseInt(hours.open.replace(':', ''))
          const closeTime = parseInt(hours.close.replace(':', ''))
          
          return currentTime >= openTime && currentTime <= closeTime
        })
      }
      
      // 有空位篩選
      if (state.filters.hasAvailability) {
        filtered = filtered.filter(restaurant => 
          restaurant.hasAvailability === true
        )
      }
      
      return filtered
    },

    sortedRestaurants: (state) => {
      const filtered = state.filteredRestaurants
      
      return [...filtered].sort((a, b) => {
        switch (state.sortBy) {
          case 'rating':
            return (b.rating || 0) - (a.rating || 0)
          case 'distance':
            return (a.distance || 0) - (b.distance || 0)
          case 'price':
            const priceOrder = { '$': 1, '$$': 2, '$$$': 3, '$$$$': 4 }
            return (priceOrder[a.priceRange] || 0) - (priceOrder[b.priceRange] || 0)
          case 'name':
            return a.name.localeCompare(b.name)
          default:
            return 0
        }
      })
    },

    availableCuisines: (state) => {
      const cuisines = [...new Set(state.restaurants.map(r => r.cuisineType))]
      return cuisines.filter(Boolean).sort()
    },

    totalPages: (state) => {
      return Math.ceil(state.pagination.total / state.pagination.limit)
    }
  },

  actions: {
    async fetchRestaurants(params = {}) {
      this.loading = true
      try {
        const queryParams = new URLSearchParams({
          page: this.pagination.page,
          limit: this.pagination.limit,
          sortBy: this.sortBy,
          ...params
        })
        
        // 添加篩選參數
        if (this.filters.location) {
          queryParams.append('lat', this.filters.location.latitude)
          queryParams.append('lng', this.filters.location.longitude)
        }
        
        if (this.searchQuery) {
          queryParams.append('search', this.searchQuery)
        }
        
        Object.entries(this.filters).forEach(([key, value]) => {
          if (value && key !== 'location') {
            queryParams.append(key, value)
          }
        })
        
        const response = await fetch(`/api/restaurants?${queryParams}`)
        if (response.ok) {
          const data = await response.json()
          this.restaurants = data.restaurants
          this.pagination.total = data.total
        }
      } catch (error) {
        this.error = error.message
      } finally {
        this.loading = false
      }
    },

    async fetchFeaturedRestaurants() {
      try {
        const response = await fetch('/api/restaurants/featured')
        if (response.ok) {
          const data = await response.json()
          this.featuredRestaurants = data
        }
      } catch (error) {
        this.error = error.message
      }
    },

    async fetchRestaurantDetail(restaurantId) {
      this.loading = true
      try {
        const response = await fetch(`/api/restaurants/${restaurantId}`)
        if (response.ok) {
          const restaurant = await response.json()
          this.currentRestaurant = restaurant
          return restaurant
        }
      } catch (error) {
        this.error = error.message
        throw error
      } finally {
        this.loading = false
      }
    },

    async searchRestaurants(query) {
      this.searchQuery = query
      this.pagination.page = 1
      await this.fetchRestaurants()
    },

    setFilters(filters) {
      this.filters = { ...this.filters, ...filters }
      this.pagination.page = 1
    },

    setSortBy(sortBy) {
      this.sortBy = sortBy
      this.pagination.page = 1
    },

    setViewMode(mode) {
      this.viewMode = mode
    },

    setLocation(location) {
      this.filters.location = location
      this.pagination.page = 1
    },

    setPagination(pagination) {
      this.pagination = { ...this.pagination, ...pagination }
    },

    async loadMore() {
      if (this.pagination.page < this.totalPages) {
        this.pagination.page += 1
        await this.fetchRestaurants()
      }
    },

    clearFilters() {
      this.filters = {
        location: null,
        cuisine: '',
        priceRange: '',
        rating: 0,
        openNow: false,
        hasAvailability: false
      }
      this.searchQuery = ''
      this.pagination.page = 1
    },

    setCurrentRestaurant(restaurant) {
      this.currentRestaurant = restaurant
    },

    clearError() {
      this.error = null
    }
  }
})