<template>
  <div class="nav-item-wrapper">
    <!-- 主導覽項目 -->
    <router-link 
      :to="{ name: item.name }" 
      class="nav-link"
      :class="navLinkClasses"
      :title="sidebarCollapsed ? item.title : ''"
      @click="handleClick"
    >
      <i :class="item.icon" class="nav-icon"></i>
      <span v-if="!sidebarCollapsed" class="nav-text">{{ item.title }}</span>
      
      <!-- 徽章 -->
      <span 
        v-if="showBadge && !sidebarCollapsed" 
        class="nav-badge"
        :class="badgeClasses"
      >
        {{ item.badge }}
      </span>
      
      <!-- 狀態指示器 -->
      <span 
        v-if="item.status === PageStatus.DEVELOPMENT && !sidebarCollapsed"
        class="nav-status-indicator development"
        title="開發中"
      >
        <i class="fas fa-code"></i>
      </span>
      
      <!-- 子項目展開圖示 -->
      <i 
        v-if="hasChildren && !sidebarCollapsed"
        class="nav-expand-icon"
        :class="childrenExpanded ? 'fas fa-chevron-up' : 'fas fa-chevron-down'"
      ></i>
    </router-link>
    
    <!-- 子項目 -->
    <transition name="children-collapse">
      <div 
        v-if="hasChildren && childrenExpanded && !sidebarCollapsed"
        class="nav-children"
      >
        <NavItem
          v-for="child in visibleChildren"
          :key="child.name"
          :item="child"
          :sidebar-collapsed="sidebarCollapsed"
          :is-child="true"
          @click="handleChildClick"
        />
      </div>
    </transition>
  </div>
</template>

<script setup>
import { computed, ref } from 'vue';
import { useRoute } from 'vue-router';
import { useNavigationStore } from '@/stores/navigation';
import { PageStatus } from '@/config/navigation';

const props = defineProps({
  /** @type {import('@/types/navigation').NavItem} */
  item: {
    type: Object,
    required: true
  },
  sidebarCollapsed: {
    type: Boolean,
    default: false
  },
  isChild: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['click']);

const route = useRoute();
const navigationStore = useNavigationStore();

// 本地狀態
const childrenExpanded = ref(false);

// 計算屬性
const isActive = computed(() => {
  return navigationStore.isNavItemActive(props.item.name);
});

const hasChildren = computed(() => {
  return props.item.children && props.item.children.length > 0;
});

const visibleChildren = computed(() => {
  if (!props.item.children) return [];
  return props.item.children.filter(child => child.status !== PageStatus.HIDDEN);
});

const showBadge = computed(() => {
  return props.item.badge && props.item.badge > 0;
});

const navLinkClasses = computed(() => {
  return {
    'router-link-exact-active': isActive.value,
    'nav-link-child': props.isChild,
    'nav-link-development': props.item.status === PageStatus.DEVELOPMENT,
    'nav-link-has-children': hasChildren.value
  };
});

const badgeClasses = computed(() => {
  return {
    'badge-high': props.item.badge > 10,
    'badge-urgent': props.item.badge > 50
  };
});

// 方法
const handleClick = (event) => {
  // 如果有子項目，切換展開狀態
  if (hasChildren.value && !props.sidebarCollapsed) {
    event.preventDefault();
    childrenExpanded.value = !childrenExpanded.value;
    return;
  }
  
  // 發送點擊事件
  emit('click', props.item);
  
  // 如果是開發中的功能，顯示提示
  if (props.item.status === PageStatus.DEVELOPMENT) {
    // 這裡可以顯示開發中的提示
    console.info(`功能 "${props.item.title}" 正在開發中`);
  }
};

const handleChildClick = (child) => {
  emit('click', child);
};

// 監聽路由變化，自動展開包含當前路由的子項目
const checkAutoExpand = () => {
  if (hasChildren.value && visibleChildren.value.some(child => 
    navigationStore.isNavItemActive(child.name)
  )) {
    childrenExpanded.value = true;
  }
};

// 初始化時檢查是否需要自動展開
checkAutoExpand();
</script>

<style scoped lang="scss">
.nav-item-wrapper {
  position: relative;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  color: var(--dashboard-admin-sidebar-link, #bdc3c7);
  text-decoration: none;
  border-radius: 8px;
  margin-bottom: 4px;
  transition: all 0.2s ease;
  position: relative;
  
  &:hover {
    background-color: var(--dashboard-admin-sidebar-hover-bg, rgba(255, 255, 255, 0.1));
    color: var(--dashboard-admin-sidebar-text, #ecf0f1);
    transform: translateX(4px);
  }
  
  &.router-link-exact-active {
    background: var(--dashboard-admin-sidebar-active-bg, linear-gradient(45deg, #3498db, #2980b9));
    color: var(--dashboard-admin-sidebar-active-text, #ffffff);
    box-shadow: 0 2px 8px rgba(52, 152, 219, 0.3);
    
    &:hover {
      transform: none;
    }
  }
  
  &.nav-link-child {
    padding-left: 44px;
    font-size: 13px;
    
    .nav-icon {
      font-size: 14px;
    }
  }
  
  &.nav-link-development {
    position: relative;
    
    &::after {
      content: '';
      position: absolute;
      top: 8px;
      right: 8px;
      width: 6px;
      height: 6px;
      background-color: var(--dashboard-warning-color, #f39c12);
      border-radius: 50%;
    }
  }
  
  &.nav-link-has-children {
    cursor: pointer;
  }
}

.nav-icon {
  width: 18px;
  text-align: center;
  font-size: 16px;
  flex-shrink: 0;
}

.nav-text {
  flex: 1;
  font-size: 14px;
  font-weight: 500;
}

.nav-badge {
  background-color: var(--dashboard-danger-color, #e74c3c);
  color: #ffffff;
  font-size: 11px;
  font-weight: 600;
  padding: 2px 6px;
  border-radius: 10px;
  min-width: 18px;
  text-align: center;
  flex-shrink: 0;
  
  &.badge-high {
    background-color: var(--dashboard-warning-color, #f39c12);
  }
  
  &.badge-urgent {
    background-color: var(--dashboard-danger-color, #e74c3c);
    animation: pulse 2s infinite;
  }
}

.nav-status-indicator {
  font-size: 10px;
  opacity: 0.7;
  flex-shrink: 0;
  
  &.development {
    color: var(--dashboard-warning-color, #f39c12);
  }
}

.nav-expand-icon {
  font-size: 10px;
  opacity: 0.7;
  transition: transform 0.2s ease;
  flex-shrink: 0;
}

.nav-children {
  overflow: hidden;
}

// 子項目折疊動畫
.children-collapse-enter-active,
.children-collapse-leave-active {
  transition: all 0.3s ease;
}

.children-collapse-enter-from,
.children-collapse-leave-to {
  opacity: 0;
  max-height: 0;
  transform: translateY(-5px);
}

.children-collapse-enter-to,
.children-collapse-leave-from {
  opacity: 1;
  max-height: 300px;
  transform: translateY(0);
}

// 徽章脈衝動畫
@keyframes pulse {
  0% {
    box-shadow: 0 0 0 0 rgba(231, 76, 60, 0.7);
  }
  70% {
    box-shadow: 0 0 0 10px rgba(231, 76, 60, 0);
  }
  100% {
    box-shadow: 0 0 0 0 rgba(231, 76, 60, 0);
  }
}
</style>