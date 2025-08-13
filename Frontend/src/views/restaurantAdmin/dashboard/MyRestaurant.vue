<template>
  <div class="management-page">
    <h2>我的餐廳</h2>

    <div v-if="restaurant">
      <h3>{{ restaurant.name }}</h3>
      <p><strong>地址:</strong> {{ restaurant.address }}</p>
      <p><strong>電話:</strong> {{ restaurant.phone }}</p>
      <p><strong>營業時間:</strong> {{ restaurant.openingHours }}</p>
      <p><strong>狀態:</strong> <span :class="`status status-${restaurant.status}`">{{ restaurant.status }}</span></p>

      <h4>員工列表</h4>
      <ul v-if="restaurant.staff && restaurant.staff.length > 0">
        <li v-for="staff in restaurant.staff" :key="staff.id">
          {{ staff.name }} ({{ staff.role }})
        </li>
      </ul>
      <p v-else>暫無員工信息。</p>

      <h4>菜單概覽</h4>
      <ul v-if="restaurant.menu && restaurant.menu.length > 0">
        <li v-for="item in restaurant.menu" :key="item.id">
          {{ item.name }} - ${{ item.price }}
        </li>
      </ul>
      <p v-else>暫無菜單信息。</p>

      <button class="action-btn">編輯餐廳資料</button>
      <button class="action-btn">管理菜單</button>
      <button class="action-btn">管理員工</button>
      <!-- TODO: 更多操作，如查看訂單、預約管理 -->
    </div>
    <div v-else>
      <p>您尚未綁定餐廳，請聯繫管理員。</p>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue';
import { useRestaurantStore } from '@/stores/restaurant';

const restaurantStore = useRestaurantStore();
const restaurant = restaurantStore.myRestaurant;

onMounted(async () => {
  if (!restaurantStore.hasRestaurantData) {
    await restaurantStore.fetchMyRestaurant();
  }
});
</script>

<style scoped>
/* 使用與 RestaurantManagement.vue 相同的樣式 */
.management-page {
  padding: 20px;
}

.status {
  padding: 4px 8px;
  border-radius: 12px;
  font-size: 0.9em;
  color: white;
}

.status-active {
  background-color: #28a745;
}

.status-inactive {
  background-color: #6c757d;
}

.action-btn {
  padding: 8px 15px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  margin-right: 10px;
  background-color: #007bff;
  color: white;
  margin-top: 10px;
}

.action-btn:hover {
  opacity: 0.9;
}

h4 {
  margin-top: 20px;
  margin-bottom: 10px;
}

ul {
  list-style: none;
  padding: 0;
}

li {
  margin-bottom: 5px;
}
</style>