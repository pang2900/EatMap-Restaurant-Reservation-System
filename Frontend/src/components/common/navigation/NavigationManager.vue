<template>
  <div class="navigation-manager">
    <!-- 主導航 -->
    <nav class="main-navigation" v-if="!hideNavigation">
      <div class="nav-container">
        <!-- Logo 和品牌 -->
        <div class="nav-brand">
          <router-link to="/" class="brand-link">
            <img src="/logo.png" alt="EatMap" class="brand-logo" />
            <span class="brand-text">EatMap</span>
          </router-link>
        </div>

        <!-- 主選單 -->
        <div class="nav-menu" :class="{ 'mobile-open': mobileMenuOpen }">
          <div class="nav-items">
            <!-- 公開選單項目 -->
            <template v-for="item in publicMenuItems" :key="item.name">
              <div class="nav-item" v-if="isItemVisible(item)">
                <router-link 
                  :to="item.to" 
                  class="nav-link"
                  :class="{ 'active': isActiveRoute(item) }"
                  @click="closeMobileMenu"
                >
                  <i :class="item.icon" v-if="item.icon"></i>
                  <span>{{ item.label }}</span>
                </router-link>
                
                <!-- 下拉選單 -->
                <div class="dropdown-menu" v-if="item.children">
                  <div 
                    v-for="child in item.children" 
                    :key="child.name"
                    class="dropdown-item"
                  >
                    <router-link 
                      :to="child.to" 
                      class="dropdown-link"
                      @click="closeMobileMenu"
                    >
                      <i :class="child.icon" v-if="child.icon"></i>
                      <span>{{ child.label }}</span>
                    </router-link>
                  </div>
                </div>
              </div>
            </template>
          </div>

          <!-- 用戶選單 -->
          <div class="nav-user">
            <!-- 未登入狀態 -->
            <div class="auth-buttons" v-if="!isAuthenticated">
              <router-link to="/login" class="btn btn-outline" @click="closeMobileMenu">
                登入
              </router-link>
              <router-link to="/register" class="btn btn-primary" @click="closeMobileMenu">
                註冊
              </router-link>
            </div>

            <!-- 已登入狀態 -->
            <div class="user-menu" v-else>
              <div class="user-info" @click="toggleUserDropdown">
                <img 
                  :src="user.avatar || '/default-avatar.png'" 
                  :alt="user.nickname"
                  class="user-avatar"
                />
                <span class="user-name">{{ user.nickname }}</span>
                <i class="fas fa-chevron-down dropdown-arrow" :class="{ 'rotated': userDropdownOpen }"></i>
              </div>

              <!-- 用戶下拉選單 -->
              <div class="user-dropdown" v-if="userDropdownOpen">
                <!-- 角色切換 -->
                <div class="role-switcher" v-if="availableRoles.length > 1">
                  <div class="dropdown-header">切換角色</div>
                  <div 
                    v-for="role in availableRoles" 
                    :key="role.value"
                    class="role-item"
                    :class="{ 'active': activeRole === role.value }"
                    @click="switchRole(role.value)"
                  >
                    <i :class="role.icon"></i>
                    <span>{{ role.label }}</span>
                  </div>
                  <div class="dropdown-divider"></div>
                </div>

                <!-- 用戶選單項目 -->
                <template v-for="item in userMenuItems" :key="item.name">
                  <div class="dropdown-item" v-if="isItemVisible(item)">
                    <router-link 
                      :to="item.to" 
                      class="dropdown-link"
                      @click="closeUserDropdown"
                    >
                      <i :class="item.icon" v-if="item.icon"></i>
                      <span>{{ item.label }}</span>
                    </router-link>
                  </div>
                </template>

                <div class="dropdown-divider"></div>
                
                <!-- 登出 -->
                <div class="dropdown-item">
                  <button class="dropdown-link logout-btn" @click="handleLogout">
                    <i class="fas fa-sign-out-alt"></i>
                    <span>登出</span>
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 手機選單按鈕 -->
        <button 
          class="mobile-menu-btn"
          @click="toggleMobileMenu"
          :class="{ 'active': mobileMenuOpen }"
        >
          <span class="hamburger-line"></span>
          <span class="hamburger-line"></span>
          <span class="hamburger-line"></span>
        </button>
      </div>
    </nav>

    <!-- 麵包屑導航 -->
    <div class="breadcrumb-nav" v-if="showBreadcrumb && breadcrumbItems.length > 0">
      <div class="breadcrumb-container">
        <nav class="breadcrumb">
          <span 
            v-for="(item, index) in breadcrumbItems" 
            :key="index"
            class="breadcrumb-item"
            :class="{ 'active': index === breadcrumbItems.length - 1 }"
          >
            <router-link 
              v-if="item.to && index < breadcrumbItems.length - 1" 
              :to="item.to"
              class="breadcrumb-link"
            >
              {{ item.label }}
            </router-link>
            <span v-else class="breadcrumb-text">{{ item.label }}</span>
            <i class="fas fa-chevron-right breadcrumb-separator" v-if="index < breadcrumbItems.length - 1"></i>
          </span>
        </nav>
      </div>
    </div>

    <!-- 側邊導航 (管理後台) -->
    <aside class="sidebar-nav" v-if="showSidebar">
      <div class="sidebar-header">
        <h3 class="sidebar-title">{{ sidebarTitle }}</h3>
      </div>
      
      <nav class="sidebar-menu">
        <template v-for="item in sidebarMenuItems" :key="item.name">
          <div class="sidebar-item" v-if="isItemVisible(item)">
            <router-link 
              :to="item.to" 
              class="sidebar-link"
              :class="{ 'active': isActiveRoute(item) }"
            >
              <i :class="item.icon" v-if="item.icon"></i>
              <span>{{ item.label }}</span>
            </router-link>
            
            <!-- 子選單 -->
            <div class="sidebar-submenu" v-if="item.children && isActiveParent(item)">
              <router-link 
                v-for="child in item.children" 
                :key="child.name"
                :to="child.to" 
                class="sidebar-sublink"
                :class="{ 'active': isActiveRoute(child) }"
              >
                <i :class="child.icon" v-if="child.icon"></i>
                <span>{{ child.label }}</span>
              </router-link>
            </div>
          </div>
        </template>
      </nav>
    </aside>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onUnmounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { ROLES, PermissionChecker } from '@/utils/permissions'
import { getAccessibleRoutes } from '@/router/guards'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

// 響應式資料
const mobileMenuOpen = ref(false)
const userDropdownOpen = ref(false)

// 計算屬性
const isAuthenticated = computed(() => authStore.isAuthenticated)
const user = computed(() => authStore.user)
const userRoles = computed(() => authStore.userRoles || [])
const activeRole = computed(() => authStore.activeRole)
const hideNavigation = computed(() => route.meta?.hideNavigation)
const showBreadcrumb = computed(() => !route.meta?.hideBreadcrumb)
const showSidebar = computed(() => {
  const path = route.path
  return path.startsWith('/admin') || path.startsWith('/restaurant-admin')
})

// 可用角色
const availableRoles = computed(() => {
  const roles = []
  
  if (userRoles.value.includes(ROLES.ADMIN)) {
    roles.push({ value: ROLES.ADMIN, label: '系統管理員', icon: 'fas fa-cogs' })
  }
  if (userRoles.value.includes(ROLES.RESTAURANT_ADMIN)) {
    roles.push({ value: ROLES.RESTAURANT_ADMIN, label: '餐廳管理者', icon: 'fas fa-store' })
  }
  if (userRoles.value.includes(ROLES.MEMBER)) {
    roles.push({ value: ROLES.MEMBER, label: '會員', icon: 'fas fa-user' })
  }
  
  return roles
})

// 公開選單項目
const publicMenuItems = computed(() => {
  const items = [
    {
      name: 'home',
      label: '首頁',
      to: '/',
      icon: 'fas fa-home'
    },
    {
      name: 'restaurants',
      label: '餐廳',
      to: '/restaurants',
      icon: 'fas fa-utensils',
      children: [
        { name: 'restaurant-list', label: '餐廳列表', to: '/restaurants', icon: 'fas fa-list' },
        { name: 'restaurant-map', label: '地圖搜尋', to: '/restaurants/map', icon: 'fas fa-map' }
      ]
    },
    {
      name: 'search',
      label: '搜尋',
      to: '/search',
      icon: 'fas fa-search'
    }
  ]
  
  return getAccessibleRoutes(items, userRoles.value)
})

// 用戶選單項目
const userMenuItems = computed(() => {
  const items = []
  
  if (userRoles.value.includes(ROLES.MEMBER)) {
    items.push(
      { name: 'member-dashboard', label: '會員中心', to: '/member/dashboard', icon: 'fas fa-tachometer-alt' },
      { name: 'member-profile', label: '個人資料', to: '/member/profile', icon: 'fas fa-user-edit' },
      { name: 'member-reservations', label: '我的預約', to: '/member/reservations', icon: 'fas fa-calendar-alt' },
      // { name: 'member-points', label: '我的積分', to: '/member/points', icon: 'fas fa-coins' }
    )
  }
  
  if (userRoles.value.includes(ROLES.RESTAURANT_ADMIN)) {
    items.push(
      { name: 'restaurant-dashboard', label: '餐廳管理', to: '/restaurant-admin/dashboard', icon: 'fas fa-store' }
    )
  }
  
  if (userRoles.value.includes(ROLES.ADMIN)) {
    items.push(
      { name: 'admin-dashboard', label: '系統管理', to: '/admin/dashboard', icon: 'fas fa-cogs' }
    )
  }
  
  return getAccessibleRoutes(items, userRoles.value)
})

// 側邊選單項目
const sidebarMenuItems = computed(() => {
  const path = route.path
  
  if (path.startsWith('/admin')) {
    return [
      { name: 'admin-dashboard', label: '儀表板', to: '/admin/dashboard', icon: 'fas fa-tachometer-alt' },
      { name: 'admin-users', label: '用戶管理', to: '/admin/users', icon: 'fas fa-users' },
      { name: 'admin-restaurants', label: '餐廳管理', to: '/admin/restaurants', icon: 'fas fa-utensils' },
      { name: 'admin-system', label: '系統管理', to: '/admin/system/settings', icon: 'fas fa-server' },
      { name: 'admin-reports', label: '報表統計', to: '/admin/reports/users', icon: 'fas fa-chart-bar' }
    ]
  }
  
  if (path.startsWith('/restaurant-admin')) {
    return [
      { name: 'restaurant-dashboard', label: '儀表板', to: '/restaurant-admin/dashboard', icon: 'fas fa-tachometer-alt' },
      { name: 'restaurant-reservations', label: '預約管理', to: '/restaurant-admin/reservations', icon: 'fas fa-calendar-alt' },
      { name: 'restaurant-tables', label: '桌位管理', to: '/restaurant-admin/tables', icon: 'fas fa-chair' },
      { name: 'restaurant-menu', label: '菜單管理', to: '/restaurant-admin/menu', icon: 'fas fa-utensils' },
      { name: 'restaurant-staff', label: '員工管理', to: '/restaurant-admin/staff', icon: 'fas fa-users' },
      { name: 'restaurant-analytics', label: '營運分析', to: '/restaurant-admin/analytics', icon: 'fas fa-chart-line' },
      { name: 'restaurant-settings', label: '餐廳設定', to: '/restaurant-admin/settings', icon: 'fas fa-cog' }
    ]
  }
  
  return []
})

// 側邊欄標題
const sidebarTitle = computed(() => {
  const path = route.path
  
  if (path.startsWith('/admin')) {
    return '系統管理'
  }
  if (path.startsWith('/restaurant-admin')) {
    return '餐廳管理'
  }
  
  return ''
})

// 麵包屑項目
const breadcrumbItems = computed(() => {
  if (!route.meta?.breadcrumb) return []
  
  return route.meta.breadcrumb.map((label, index) => ({
    label,
    to: index === 0 ? '/' : null // 只有第一個項目可以點擊回首頁
  }))
})

// 方法
const toggleMobileMenu = () => {
  mobileMenuOpen.value = !mobileMenuOpen.value
}

const closeMobileMenu = () => {
  mobileMenuOpen.value = false
}

const toggleUserDropdown = () => {
  userDropdownOpen.value = !userDropdownOpen.value
}

const closeUserDropdown = () => {
  userDropdownOpen.value = false
}

const isItemVisible = (item) => {
  if (!item.role) return true
  return PermissionChecker.hasPermission(userRoles.value, item.role)
}

const isActiveRoute = (item) => {
  if (item.exact) {
    return route.path === item.to
  }
  return route.path.startsWith(item.to)
}

const isActiveParent = (item) => {
  if (!item.children) return false
  return item.children.some(child => isActiveRoute(child))
}

const switchRole = (role) => {
  authStore.setActiveRole(role)
  closeUserDropdown()
  
  // 根據角色重定向到適當的儀表板
  switch (role) {
    case ROLES.ADMIN:
      router.push('/admin/dashboard')
      break
    case ROLES.RESTAURANT_ADMIN:
      router.push('/restaurant-admin/dashboard')
      break
    case ROLES.MEMBER:
      router.push('/member/dashboard')
      break
    default:
      router.push('/')
  }
}

const handleLogout = async () => {
  try {
    await authStore.logout()
    closeUserDropdown()
    router.push('/')
  } catch (error) {
    console.error('登出失敗:', error)
  }
}

// 點擊外部關閉下拉選單
const handleClickOutside = (event) => {
  if (!event.target.closest('.user-menu')) {
    userDropdownOpen.value = false
  }
  if (!event.target.closest('.nav-menu')) {
    mobileMenuOpen.value = false
  }
}

// 監聽路由變化
watch(route, () => {
  closeMobileMenu()
  closeUserDropdown()
})

// 生命週期
onMounted(() => {
  document.addEventListener('click', handleClickOutside)
})

onUnmounted(() => {
  document.removeEventListener('click', handleClickOutside)
})
</script>

<style scoped>
.navigation-manager {
  position: relative;
}

/* 主導航 */
.main-navigation {
  background: white;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  position: sticky;
  top: 0;
  z-index: 1000;
}

.nav-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 20px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 64px;
}

.nav-brand {
  display: flex;
  align-items: center;
}

.brand-link {
  display: flex;
  align-items: center;
  gap: 12px;
  text-decoration: none;
  color: #333;
}

.brand-logo {
  height: 32px;
  width: auto;
}

.brand-text {
  font-size: 24px;
  font-weight: 700;
  color: #409EFF;
}

.nav-menu {
  display: flex;
  align-items: center;
  gap: 32px;
}

.nav-items {
  display: flex;
  align-items: center;
  gap: 24px;
}

.nav-item {
  position: relative;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 16px;
  text-decoration: none;
  color: #666;
  border-radius: 6px;
  transition: all 0.2s ease;
}

.nav-link:hover,
.nav-link.active {
  color: #409EFF;
  background: rgba(64, 158, 255, 0.1);
}

.dropdown-menu {
  position: absolute;
  top: 100%;
  left: 0;
  background: white;
  border-radius: 8px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
  padding: 8px 0;
  min-width: 200px;
  opacity: 0;
  visibility: hidden;
  transform: translateY(-10px);
  transition: all 0.2s ease;
}

.nav-item:hover .dropdown-menu {
  opacity: 1;
  visibility: visible;
  transform: translateY(0);
}

.dropdown-item {
  padding: 0;
}

.dropdown-link {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  text-decoration: none;
  color: #666;
  transition: all 0.2s ease;
}

.dropdown-link:hover {
  background: #f8f9fa;
  color: #409EFF;
}

/* 用戶選單 */
.nav-user {
  display: flex;
  align-items: center;
  gap: 16px;
}

.auth-buttons {
  display: flex;
  gap: 12px;
}

.btn {
  padding: 8px 16px;
  border-radius: 6px;
  text-decoration: none;
  font-weight: 500;
  transition: all 0.2s ease;
  border: 1px solid transparent;
}

.btn-outline {
  color: #409EFF;
  border-color: #409EFF;
}

.btn-outline:hover {
  background: #409EFF;
  color: white;
}

.btn-primary {
  background: #409EFF;
  color: white;
}

.btn-primary:hover {
  background: #337ab7;
}

.user-menu {
  position: relative;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 12px;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.user-info:hover {
  background: #f8f9fa;
}

.user-avatar {
  width: 32px;
  height: 32px;
  border-radius: 50%;
  object-fit: cover;
}

.user-name {
  font-weight: 500;
  color: #333;
}

.dropdown-arrow {
  font-size: 12px;
  color: #666;
  transition: transform 0.2s ease;
}

.dropdown-arrow.rotated {
  transform: rotate(180deg);
}

.user-dropdown {
  position: absolute;
  top: 100%;
  right: 0;
  background: white;
  border-radius: 8px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
  padding: 8px 0;
  min-width: 220px;
  z-index: 1001;
}

.role-switcher {
  padding: 8px 0;
}

.dropdown-header {
  padding: 8px 16px;
  font-size: 12px;
  font-weight: 600;
  color: #999;
  text-transform: uppercase;
}

.role-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 16px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.role-item:hover {
  background: #f8f9fa;
}

.role-item.active {
  background: rgba(64, 158, 255, 0.1);
  color: #409EFF;
}

.dropdown-divider {
  height: 1px;
  background: #eee;
  margin: 8px 0;
}

.logout-btn {
  width: 100%;
  background: none;
  border: none;
  text-align: left;
  cursor: pointer;
}

/* 手機選單 */
.mobile-menu-btn {
  display: none;
  flex-direction: column;
  gap: 4px;
  background: none;
  border: none;
  padding: 8px;
  cursor: pointer;
}

.hamburger-line {
  width: 24px;
  height: 2px;
  background: #333;
  transition: all 0.2s ease;
}

.mobile-menu-btn.active .hamburger-line:nth-child(1) {
  transform: rotate(45deg) translate(6px, 6px);
}

.mobile-menu-btn.active .hamburger-line:nth-child(2) {
  opacity: 0;
}

.mobile-menu-btn.active .hamburger-line:nth-child(3) {
  transform: rotate(-45deg) translate(6px, -6px);
}

/* 麵包屑 */
.breadcrumb-nav {
  background: #f8f9fa;
  border-bottom: 1px solid #eee;
}

.breadcrumb-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 12px 20px;
}

.breadcrumb {
  display: flex;
  align-items: center;
  gap: 8px;
}

.breadcrumb-item {
  display: flex;
  align-items: center;
  gap: 8px;
}

.breadcrumb-link {
  color: #409EFF;
  text-decoration: none;
}

.breadcrumb-link:hover {
  text-decoration: underline;
}

.breadcrumb-text {
  color: #666;
}

.breadcrumb-item.active .breadcrumb-text {
  color: #333;
  font-weight: 500;
}

.breadcrumb-separator {
  font-size: 12px;
  color: #ccc;
}

/* 側邊導航 */
.sidebar-nav {
  position: fixed;
  left: 0;
  top: 64px;
  width: 250px;
  height: calc(100vh - 64px);
  background: white;
  border-right: 1px solid #eee;
  overflow-y: auto;
  z-index: 999;
}

.sidebar-header {
  padding: 20px;
  border-bottom: 1px solid #eee;
}

.sidebar-title {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin: 0;
}

.sidebar-menu {
  padding: 16px 0;
}

.sidebar-item {
  margin-bottom: 4px;
}

.sidebar-link {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 20px;
  text-decoration: none;
  color: #666;
  transition: all 0.2s ease;
}

.sidebar-link:hover,
.sidebar-link.active {
  background: rgba(64, 158, 255, 0.1);
  color: #409EFF;
}

.sidebar-submenu {
  background: #f8f9fa;
}

.sidebar-sublink {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 8px 20px 8px 52px;
  text-decoration: none;
  color: #666;
  font-size: 14px;
  transition: all 0.2s ease;
}

.sidebar-sublink:hover,
.sidebar-sublink.active {
  background: rgba(64, 158, 255, 0.1);
  color: #409EFF;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .mobile-menu-btn {
    display: flex;
  }
  
  .nav-menu {
    position: fixed;
    top: 64px;
    left: 0;
    right: 0;
    background: white;
    flex-direction: column;
    align-items: stretch;
    padding: 20px;
    box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
    transform: translateY(-100%);
    opacity: 0;
    visibility: hidden;
    transition: all 0.3s ease;
  }
  
  .nav-menu.mobile-open {
    transform: translateY(0);
    opacity: 1;
    visibility: visible;
  }
  
  .nav-items {
    flex-direction: column;
    align-items: stretch;
    gap: 8px;
    margin-bottom: 20px;
  }
  
  .nav-link {
    padding: 12px 16px;
  }
  
  .dropdown-menu {
    position: static;
    opacity: 1;
    visibility: visible;
    transform: none;
    box-shadow: none;
    background: #f8f9fa;
    margin-top: 8px;
  }
  
  .sidebar-nav {
    display: none;
  }
}
</style>