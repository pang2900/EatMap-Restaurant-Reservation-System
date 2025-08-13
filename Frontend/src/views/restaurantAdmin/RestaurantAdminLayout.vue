<template>
  <div class="restaurant-admin-layout">
    <NavBarRestaurantAdmin :is-collapse="isCollapse" @toggle-collapse="toggleCollapse" />
    <div class="content-area" :class="{ 'collapsed': isCollapse }">
      <router-view />
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue';
import NavBarRestaurantAdmin from '@/components/restaurantAdmin/NavBarRestaurantAdmin.vue';

const isCollapse = ref(false);

const toggleCollapse = () => {
  isCollapse.value = !isCollapse.value;
};
</script>

<style scoped>
.restaurant-admin-layout {
  padding-top: 70px;
  /* 為頂部 NavBar 預留空間 */
  margin-top: 0;
  /* 確保不會有額外的頂部間距 */
}

.content-area {
  padding: 20px;
  background-color: #f0f2f5;
  min-height: calc(100vh - 70px);
  /* 確保內容區域至少填滿剩餘視窗高度 */
  margin-left: 200px;
  /* 為展開的側邊欄留出空間 */
  transition: margin-left 0.3s ease;
}

.content-area.collapsed {
  margin-left: 64px;
  /* 為折疊的側邊欄留出空間 */
}
</style>