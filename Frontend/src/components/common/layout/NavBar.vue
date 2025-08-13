<template>
  <nav class="navbar navbar-expand-lg navbar-dark mb-3 shadow p-2 fixed-top bg-opacity-75 text-white"
    :class="{ hide: isHidden }">
    <div class="container">
      <router-link to="/" class="navbar-brand">EatMap 🍴</router-link>
      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarSupportedContent">
        <span class="navbar-toggler-icon"></span>
      </button>

      <div class="collapse navbar-collapse" id="navbarSupportedContent">
        <ul class="navbar-nav me-auto mb-2 mb-lg-0">
          <!-- 動態導覽項目 -->
          <template v-if="authStore.isAuthenticated">
            <li class="nav-item" v-for="item in navigationItems" :key="item.name">
              <router-link :to="item.to" class="nav-link">{{ item.name }}</router-link>
            </li>
          </template>
        </ul>

        <!-- 右側按鈕區域 -->
        <div class="d-flex align-items-center gap-2">
          <template v-if="authStore.isAuthenticated">
            <!-- 通知按鈕 -->
            <NotificationButton />

            <!-- 角色及登出下拉選單 -->
            <div class="dropdown">
              <button class="btn btn-outline-light dropdown-toggle" type="button" :aria-expanded="isDropdownOpen"
                @click="toggleDropdown">
                {{ authStore.user?.nickname || '會員' }} ({{ currentRoleText }})
              </button>
              <ul class="dropdown-menu dropdown-menu-end" :class="{ show: isDropdownOpen }">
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
            <router-link to="/login" class="btn btn-outline-light me-2">登入</router-link>
            <router-link to="/register" class="btn btn-primary">註冊</router-link>
          </template>
        </div>
      </div>
    </div>
  </nav>
</template>

<script setup>
import { ref, computed, onMounted, onUnmounted } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { ROLES } from '@/utils/permissions';
import NotificationButton from '@/components/common/notifications/NotificationButton.vue';

const router = useRouter();
const authStore = useAuthStore();

const isHidden = ref(false);
const isDropdownOpen = ref(false);
let lastScrollY = 0;

// 可用角色配置
const roleConfig = {
  [ROLES.ADMIN]: {
    label: '系統管理員',
    icon: 'fas fa-crown',
    route: '/admin'
  },
  [ROLES.RESTAURANT_ADMIN]: {
    label: '餐廳管理者',
    icon: 'fas fa-store',
    route: '/restaurant-admin'
  },
  [ROLES.MEMBER]: {
    label: '會員中心',
    icon: 'fas fa-user',
    route: '/member'
  },
  [ROLES.CUSTOMER]: {
    label: '瀏覽模式',
    icon: 'fas fa-search',
    route: '/browse'
  }
};

// 計算可用角色
const availableRoles = computed(() => {
  if (!authStore.isAuthenticated) return [];
  
  return authStore.accessibleRoles.map(role => ({
    value: role,
    label: roleConfig[role]?.label || role,
    icon: roleConfig[role]?.icon || 'fas fa-user'
  }));
});

// 當前角色文字
const currentRoleText = computed(() => {
  const userRoles = authStore.userRoles;
  if (!userRoles || userRoles.length === 0) return '訪客';
  
  // 顯示最高權限角色
  const highestRole = authStore.normalizedRoles.find(role => 
    Object.values(ROLES).includes(role)
  );
  
  return roleConfig[highestRole]?.label || '會員';
});

// 導航項目
const navigationItems = computed(() => {
  const items = [
    { name: '餐廳地圖', to: '/restaurantsMap' },
    { name: '餐廳列表', to: '/restaurants' }
  ];

  if (authStore.isMember) {
    items.push({ name: '我的預約', to: '/member/reservations' });
  }

  if (authStore.isRestaurantAdmin) {
    items.push({ name: '餐廳管理', to: '/restaurant-admin' });
  }

  if (authStore.isSystemAdmin) {
    items.push({ name: '系統管理', to: '/admin' });
  }

  return items;
});

// 切換下拉選單
const toggleDropdown = () => {
  isDropdownOpen.value = !isDropdownOpen.value;
};

// 選擇角色
const selectRole = (role) => {
  const route = roleConfig[role]?.route;
  if (route) {
    router.push(route);
  }
  isDropdownOpen.value = false;
};

// 處理登出
const handleLogout = () => {
  authStore.logout();
  router.push('/');
  isDropdownOpen.value = false;
};

// 滾動隱藏導航欄
const handleScroll = () => {
  const currentScrollY = window.scrollY;
  
  if (currentScrollY > lastScrollY && currentScrollY > 100) {
    isHidden.value = true;
  } else {
    isHidden.value = false;
  }
  
  lastScrollY = currentScrollY;
};

// 點擊外部關閉下拉選單
const handleClickOutside = (event) => {
  if (!event.target.closest('.dropdown')) {
    isDropdownOpen.value = false;
  }
};

onMounted(() => {
  window.addEventListener('scroll', handleScroll);
  document.addEventListener('click', handleClickOutside);
});

onUnmounted(() => {
  window.removeEventListener('scroll', handleScroll);
  document.removeEventListener('click', handleClickOutside);
});
</script>

<style scoped>
.navbar {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%) !important;
  backdrop-filter: blur(10px);
  transition: transform 0.3s ease-in-out;
}

.navbar.hide {
  transform: translateY(-100%);
}

.navbar-brand {
  font-weight: bold;
  font-size: 1.5rem;
}

.nav-link {
  font-weight: 500;
  transition: color 0.2s ease;
}

.nav-link:hover {
  color: #ffd700 !important;
}

.dropdown-menu {
  border: none;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.1);
  border-radius: 8px;
  margin-top: 8px;
}

.dropdown-item {
  padding: 8px 16px;
  transition: background-color 0.2s ease;
}

.dropdown-item:hover {
  background-color: #f8f9fa;
}

.dropdown-header {
  color: #6c757d;
  font-size: 0.875rem;
  font-weight: 600;
}

.btn-outline-light:hover {
  background-color: rgba(255, 255, 255, 0.1);
  border-color: rgba(255, 255, 255, 0.5);
}

@media (max-width: 768px) {
  .navbar-nav {
    text-align: center;
  }
  
  .d-flex.align-items-center {
    flex-direction: column;
    gap: 8px;
    width: 100%;
  }
}
</style>