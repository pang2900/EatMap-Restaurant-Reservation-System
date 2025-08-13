<template>
  <div class="nav-section" :class="{ 'section-collapsed': collapsed }">
    <!-- 分組標題 -->
    <div 
      v-if="!sidebarCollapsed && section.items.length > 0"
      class="nav-section-title"
      @click="toggleCollapsed"
      :class="{ 'collapsible': collapsible }"
    >
      <span>{{ section.title }}</span>
      <i 
        v-if="collapsible" 
        class="collapse-icon"
        :class="collapsed ? 'fas fa-chevron-right' : 'fas fa-chevron-down'"
      ></i>
    </div>

    <!-- 導覽項目 -->
    <transition name="section-collapse">
      <div v-show="!collapsed" class="nav-items">
        <NavItem
          v-for="item in visibleItems"
          :key="item.name"
          :item="item"
          :sidebar-collapsed="sidebarCollapsed"
          @click="handleItemClick"
        />
      </div>
    </transition>
  </div>
</template>

<script setup>
import { computed, ref } from 'vue';
import { useNavigationStore } from '@/stores/navigation';
import NavItem from './NavItem.vue';
import { PageStatus } from '@/config/navigation';

const props = defineProps({
  /** @type {import('@/types/navigation').NavSection} */
  section: {
    type: Object,
    required: true
  },
  sidebarCollapsed: {
    type: Boolean,
    default: false
  },
  collapsible: {
    type: Boolean,
    default: true
  }
});

const emit = defineEmits(['item-click', 'section-toggle']);

const navigationStore = useNavigationStore();

// 本地狀態
const localCollapsed = ref(false);

// 計算屬性
const collapsed = computed(() => {
  return props.sidebarCollapsed ? false : (
    navigationStore.isSectionCollapsed(props.section.id) || localCollapsed.value
  );
});

const visibleItems = computed(() => {
  return props.section.items.filter(item => item.status !== PageStatus.HIDDEN);
});

// 方法
const toggleCollapsed = () => {
  if (!props.collapsible) return;
  
  if (props.sidebarCollapsed) {
    // 側邊欄折疊時不處理分組折疊
    return;
  }
  
  navigationStore.toggleSectionCollapsed(props.section.id);
  emit('section-toggle', props.section.id, !collapsed.value);
};

const handleItemClick = (item) => {
  emit('item-click', item);
};
</script>

<style scoped lang="scss">
.nav-section {
  margin-bottom: 24px;
  
  &.section-collapsed {
    margin-bottom: 8px;
  }
}

.nav-section-title {
  font-size: 12px;
  font-weight: 600;
  color: var(--dashboard-admin-sidebar-section-title, #95a5a6);
  text-transform: uppercase;
  letter-spacing: 0.5px;
  padding: 0 16px 8px 16px;
  margin-bottom: 8px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  
  &.collapsible {
    cursor: pointer;
    transition: color 0.2s ease;
    
    &:hover {
      color: var(--dashboard-admin-sidebar-text, #ecf0f1);
    }
  }
}

.collapse-icon {
  font-size: 10px;
  transition: transform 0.2s ease;
}

.nav-items {
  overflow: hidden;
}

// 折疊動畫
.section-collapse-enter-active,
.section-collapse-leave-active {
  transition: all 0.3s ease;
}

.section-collapse-enter-from,
.section-collapse-leave-to {
  opacity: 0;
  max-height: 0;
  transform: translateY(-10px);
}

.section-collapse-enter-to,
.section-collapse-leave-from {
  opacity: 1;
  max-height: 500px;
  transform: translateY(0);
}
</style>