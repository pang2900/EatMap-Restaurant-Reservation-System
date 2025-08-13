<template>
  <!-- 後台管理入口 -->
  <li class="nav-item">
    <router-link :to="{ name: 'AdminRestaurantManagement' }" style="color:inherit;text-decoration:none;" class="nav-link">餐廳管理</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminUserManagement' }" style="color:inherit;text-decoration:none;" class="nav-link">會員管理</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminCommentManagement' }" style="color:inherit;text-decoration:none;" class="nav-link">評論管理</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminReservationManagement' }" style="color:inherit;text-decoration:none;" class="nav-link">預約管理</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminOrderManagement' }" style="color:inherit;text-decoration:none;" class="nav-link">訂單管理</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminReportManagement' }" style="color:inherit;text-decoration:none;" class="nav-link">報表管理</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminLogMonitoring' }" style="color:inherit;text-decoration:none;" class="nav-link">日誌監控</router-link>
  </li>
  <li class="nav-item">
    <router-link :to="{ name: 'AdminRestaurantApproval' }" style="color:inherit;text-decoration:none;" class="nav-link">審核餐廳</router-link>
  </li>
</template>

<script setup>
// 這個組件不需要額外的 script 邏輯，因為 v-if 判斷在父組件處理
</script>