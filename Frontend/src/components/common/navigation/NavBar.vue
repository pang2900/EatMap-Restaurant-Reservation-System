<template>
  <nav class="navbar navbar-expand-lg navbar-dark mb-3 shadow p-2 fixed-top bg-opacity-75 text-white"
    :class="{ hide: isHidden }">
    <div class="container">
      <router-link to="/" class="navbar-brand">EatMap 🍴</router-link>
      <button class="navbar-toggler" type="button" @click="toggleMobileMenu" :aria-expanded="isMobileMenuOpen">
        <span class="navbar-toggler-icon"></span>
      </button>

      <div class="collapse navbar-collapse" :class="{ show: isMobileMenuOpen }" id="navbarSupportedContent">
        <ul class="navbar-nav me-auto mb-2 mb-lg-0">
          <!-- 動態導覽項目 -->
          <template v-if="authStore.isAuthenticated">
            <li class="nav-item" v-for="item in navigationItems" :key="item.name">
              <router-link :to="item.to" class="nav-link" @click="closeMobileMenu">
                <i :class="item.icon" class="me-2"></i>{{ item.name }}
              </router-link>
            </li>
          </template>
        </ul>

        <!-- 右側按鈕區域 -->
        <div class="d-flex align-items-center gap-2">
          <!-- 筷子游標切換按鈕 -->
          <CursorToggle />
          
          <template v-if="authStore.isAuthenticated">
            <!-- 通知按鈕 -->
            <NotificationButton />

            <!-- 角色及登出下拉選單 -->
            <div class="dropdown">
              <button class="btn btn-outline-light dropdown-toggle" type="button" :aria-expanded="isDropdownOpen"
                @click="toggleDropdown">
                {{ currentRoleText }}
              </button>
              <ul class="dropdown-menu dropdown-menu-end" :class="{ show: isDropdownOpen }">
                <li><h5 class="dropdown-header user-name-header"><i class="fas fa-user me-2"></i>{{ authStore.user?.name || '用戶' }}</h5></li>
                <li><hr class="dropdown-divider"></li>
                <li><h6 class="dropdown-header"><i class="fas fa-user-tag me-2"></i>切換角色</h6></li>
                <li v-for="role in availableRoles" :key="role.value">
                  <a href="#" class="dropdown-item" @click.prevent="selectRole(role.value)">
                    <i :class="role.icon" class="me-2"></i>{{ role.label }}
                  </a>
                </li>
                <li><hr class="dropdown-divider"></li>
                <li>
                  <a href="#" @click.prevent="handleLogout" class="dropdown-item" style="cursor: pointer;">
                    <i class="fas fa-sign-out-alt me-2"></i>登出
                  </a>
                </li>
              </ul>
            </div>
          </template>

          <template v-else>
            <!-- 未登入時顯示登入註冊按鈕 -->
            <router-link :to="{ name: 'Login' }" style="color:inherit;text-decoration:none;"
              class="btn btn-outline-light me-2" @click="closeMobileMenu">
              <i class="fas fa-sign-in-alt me-1"></i>登入
            </router-link>
            <router-link :to="{ name: 'Register' }" style="color:inherit;text-decoration:none;" class="btn btn-light" @click="closeMobileMenu">
              <i class="fas fa-user-plus me-1"></i>註冊
            </router-link>
          </template>
        </div>
      </div>
    </div>
  </nav>
</template>

<script setup>
import { useAuthStore } from '@/stores/auth';
import { computed, ref, onMounted, onUnmounted, watchEffect } from 'vue';
import { useRouter } from 'vue-router';
import { ROLES } from '@/utils/permissions';
import NotificationButton from '@/components/common/notifications/NotificationButton.vue';
import CursorToggle from '@/components/CursorToggle.vue';

const router = useRouter();
const authStore = useAuthStore();

// 可用角色清單
const availableRoles = computed(() => {
  const roles = [
    { value: 'member', label: '會員', icon: 'fas fa-user' }
  ];
  // Add a guard to ensure user and roles exist
  if (authStore.user && authStore.user.roles) {
    if (authStore.user.roles.includes(ROLES.RESTAURANT_ADMIN)) {
      roles.push({ value: ROLES.RESTAURANT_ADMIN, label: '餐廳管理員', icon: 'fas fa-store' });
    }
    if (authStore.user.roles.includes('admin')) {
      roles.push({ value: 'admin', label: '系統管理員', icon: 'fas fa-cog' });
    }
  }
  return roles;
});

// 使用 auth store 中的 activeRole，不再使用 localStorage
const currentRole = computed(() => authStore.activeRole || ROLES.MEMBER);

// 導覽項目 - 根據當前活動角色顯示對應的 dashboard
const navigationItems = computed(() => {
  const role = currentRole.value;
  if (role === ROLES.MEMBER || role === 'member') {
    return [
      { name: '會員中心', to: { name: 'MemberDashboard' }, icon: 'fas fa-user' },
      { name: '我的網誌', to: { name: 'MemberBlogList' }, icon: 'fas fa-blog' }
    ];
  }
  if (role === ROLES.RESTAURANT_ADMIN) {
    return [
      { name: '餐廳管理', to: { name: 'RestaurantDashboard' }, icon: 'fas fa-store' }
    ];
  }
  if (role === ROLES.ADMIN || role === 'admin') {
    return [
      { name: '系統管理', to: { name: 'AdminDashboard' }, icon: 'fas fa-cogs' }
    ];
  }
  return [];
});

// 選擇角色 - 使用 auth store 的方法
const selectRole = async (role) => {
  try {
    const success = await authStore.setActiveRole(role);
    if (success) {
      closeDropdown();
      
      // 自動導航到對應的 dashboard
      if (role === ROLES.MEMBER || role === 'member') {
        router.push({ name: 'MemberDashboard' });
      } else if (role === ROLES.RESTAURANT_ADMIN) {
        router.push({ name: 'RestaurantDashboard' });
      } else if (role === ROLES.ADMIN || role === 'admin') {
        router.push({ name: 'AdminDashboard' });
      }
    } else {
      console.error('角色切換失敗：沒有權限切換到', role);
    }
  } catch (error) {
    console.error('角色切換錯誤：', error);
  }
};

// 計算當前角色顯示文字
const currentRoleText = computed(() => {
  const roleMap = {
    [ROLES.MEMBER]: '會員',
    'member': '會員',
    [ROLES.RESTAURANT_ADMIN]: '餐廳管理員',
    [ROLES.ADMIN]: '系統管理員',
    'admin': '系統管理員'
  };
  return roleMap[currentRole.value] || '會員';
});

const handleLogout = async () => {
  try {
    await authStore.logout();
    router.push('/login');
  } catch (error) {
    console.error('登出失敗:', error);
    // 即使登出失敗，也要導向登入頁面
    router.push('/login');
  }
};

// 控制下拉選單
const isDropdownOpen = ref(false);
// 控制手機版選單
const isMobileMenuOpen = ref(false);

const toggleDropdown = (event) => {
  event.preventDefault();
  event.stopPropagation();
  isDropdownOpen.value = !isDropdownOpen.value;
};

const closeDropdown = () => {
  isDropdownOpen.value = false;
};

const toggleMobileMenu = () => {
  isMobileMenuOpen.value = !isMobileMenuOpen.value;
};

const closeMobileMenu = () => {
  isMobileMenuOpen.value = false;
};

// 導航欄隱藏邏輯
const isHidden = ref(false);
let lastScrollY = window.scrollY;

const handleScroll = () => {
  const currentScrollY = window.scrollY;
  isHidden.value = currentScrollY > lastScrollY && currentScrollY > 10;
  lastScrollY = currentScrollY;
};

// 點擊外部關閉下拉選單和手機選單
const handleClickOutside = (event) => {
  // 關閉下拉選單
  const dropdown = document.querySelector('.d-flex .dropdown');
  if (dropdown && !dropdown.contains(event.target)) {
    isDropdownOpen.value = false;
  }
  
  // 關閉手機選單
  const navbar = document.querySelector('.navbar-collapse');
  const toggler = document.querySelector('.navbar-toggler');
  if (navbar && !navbar.contains(event.target) && !toggler?.contains(event.target)) {
    isMobileMenuOpen.value = false;
  }
};

// 鍵盤事件處理
const handleKeydown = (event) => {
  if (event.key === 'Escape') {
    isDropdownOpen.value = false;
    isMobileMenuOpen.value = false;
  }
};

watchEffect(() => {
  console.log('user roles:', authStore.user?.roles);
  console.log('availableRoles:', availableRoles.value);
  console.log('currentRole:', currentRole.value);
  console.log('authStore.activeRole:', authStore.activeRole);
});

onMounted(() => {
  window.addEventListener('scroll', handleScroll);
  document.addEventListener('click', handleClickOutside);
  document.addEventListener('keydown', handleKeydown);
  
  // 確保用戶有有效的活動角色，如果沒有則設定為最高權限角色
  if (!authStore.activeRole && availableRoles.value.length > 0) {
    const highestRole = availableRoles.value.find(r => r.value === ROLES.ADMIN) ||
                       availableRoles.value.find(r => r.value === ROLES.RESTAURANT_ADMIN) ||
                       availableRoles.value.find(r => r.value === ROLES.MEMBER) ||
                       availableRoles.value[0];
    
    if (highestRole) {
      authStore.setActiveRole(highestRole.value);
    }
  }
});

onUnmounted(() => {
  window.removeEventListener('scroll', handleScroll);
  document.removeEventListener('click', handleClickOutside);
  document.removeEventListener('keydown', handleKeydown);
});
</script>

<style scoped>
nav {
  background-color: rgb(12, 46, 100);
  transition: transform 0.3s ease;
}

.navbar-toggler {
  border: 1px solid rgba(255, 255, 255, 0.3);
  padding: 4px 8px;
  border-radius: 6px;
  transition: all 0.3s ease;
}

.navbar-toggler:hover {
  border-color: rgba(255, 255, 255, 0.5);
  background-color: rgba(255, 255, 255, 0.1);
}

.navbar-toggler:focus {
  box-shadow: 0 0 0 0.2rem rgba(255, 255, 255, 0.25);
}

.navbar-toggler-icon {
  background-image: url("data:image/svg+xml,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 30 30'%3e%3cpath stroke='rgba%28255, 255, 255, 0.8%29' stroke-linecap='round' stroke-miterlimit='10' stroke-width='2' d='M4 7h22M4 15h22M4 23h22'/%3e%3c/svg%3e");
}

.nav-link.router-link-exact-active {
  font-weight: bold;
  text-decoration: underline;
  background-color: rgba(255, 255, 255, 0.1);
  border-radius: 6px;
}

.nav-link {
  padding: 8px 16px !important;
  border-radius: 6px;
  transition: all 0.3s ease;
}

.nav-link:hover {
  background-color: rgba(255, 255, 255, 0.1);
  transform: translateY(-1px);
}

.nav-item:hover {
  font-weight: bolder;
  text-shadow:
    0 0 2px #ffffff6c,
    0 0 8px #ffffffa8,
    0 0 12px #ff0,
    0 0 16px #f0f,
    0 0 20px #0ff;
}

.hide {
  transform: translateY(-120%);
}

.btn {
  border: 1px solid rgba(255, 255, 255, 0.3);
  transition: all 0.3s ease;
  border-radius: 25px;
  padding: 8px 16px;
}

.btn:hover {
  background-color: rgba(255, 255, 255, 0.1);
  border-color: rgba(255, 255, 255, 0.5);
  transform: translateY(-1px);
}

.btn-light {
  background: linear-gradient(45deg, #ffd700, #ffed4e);
  border: none;
  color: #333;
  font-weight: 600;
}

.btn-light:hover {
  background: linear-gradient(45deg, #ffed4e, #ffd700);
  transform: translateY(-2px);
  box-shadow: 0 4px 12px rgba(255, 215, 0, 0.4);
}

.dropdown-menu {
  border: none;
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
  border-radius: 10px;
  backdrop-filter: blur(10px);
  background: rgba(255, 255, 255, 0.95);
  min-width: 250px;
  max-height: 500px;
  overflow-y: auto;
}

.dropdown-header {
  color: #6c757d;
  font-weight: 600;
  font-size: 0.875rem;
  padding: 8px 20px 4px;
  margin-bottom: 0;
}

.user-name-header {
  color: #2c3e50 !important;
  font-weight: 700 !important;
  font-size: 1.1rem !important;
  padding: 12px 20px 8px !important;
  margin-bottom: 0 !important;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  text-shadow: none;
}

.user-name-header i {
  color: #667eea !important;
  -webkit-text-fill-color: #667eea !important;
}

.dropdown-divider {
  margin: 8px 0;
  border-color: rgba(0, 0, 0, 0.1);
}

.dropdown-item {
  padding: 10px 20px;
  transition: all 0.3s ease;
  border-radius: 8px;
  margin: 2px 8px;
  cursor: pointer;
  border: none;
  background: none;
  width: 100%;
  text-align: left;
}

.dropdown-item:hover {
  background: linear-gradient(45deg, #409eff, #67c23a);
  color: white;
  transform: translateX(5px);
}

.dropdown-item i {
  width: 16px;
  text-align: center;
}

/* 手機版響應式設計 */
@media (max-width: 991.98px) {
  .navbar-collapse {
    transition: all 0.3s ease-in-out;
    max-height: 0;
    overflow: hidden;
  }
  
  .navbar-collapse.show {
    max-height: 500px;
    overflow: visible;
  }
  
  .d-flex.align-items-center {
    flex-direction: column;
    align-items: stretch !important;
    gap: 10px;
    margin-top: 15px;
  }

  .d-flex.align-items-center .btn {
    width: 100%;
    justify-content: center;
  }

  .dropdown {
    width: 100%;
  }

  .dropdown .btn {
    width: 100%;
  }
  
  .navbar-nav {
    padding: 10px 0;
  }
  
  .nav-item {
    margin: 2px 0;
  }
  
  .nav-link {
    padding: 12px 16px !important;
    border-radius: 8px;
    margin: 2px 0;
  }
  
  /* 手機版下拉選單調整 */
  .dropdown-menu {
    position: static !important;
    transform: none !important;
    box-shadow: none;
    border: 1px solid rgba(255, 255, 255, 0.2);
    background: rgba(255, 255, 255, 0.1);
    backdrop-filter: blur(5px);
    margin-top: 8px;
  }
  
  .dropdown-item {
    color: white !important;
    margin: 1px 4px;
  }
  
  .dropdown-item:hover {
    background: rgba(255, 255, 255, 0.2) !important;
    color: white !important;
  }
  
  .dropdown-header {
    color: rgba(255, 255, 255, 0.8) !important;
  }
  
  .user-name-header {
    color: white !important;
    -webkit-text-fill-color: white !important;
    background: none !important;
  }
  
  .user-name-header i {
    color: white !important;
    -webkit-text-fill-color: white !important;
  }
}

.gap-2 {
  gap: 0.5rem !important;
}

@media (min-width: 768px) {
  .gap-2 {
    gap: 0.75rem !important;
  }
}

@media (min-width: 992px) {
  .gap-2 {
    gap: 1rem !important;
  }
}
</style>