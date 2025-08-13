<template>
  <div class="sidebar-wrapper">
    <el-menu default-active="/restaurant-admin/dashboard" class="el-menu-vertical-demo" :collapse="isCollapse"
      @open="handleOpen" @close="handleClose" router>
      <div class="logo-container">
        <img src="@/assets/logo.png" alt="Logo" class="logo" v-if="!isCollapse" />
        <h3 v-if="!isCollapse">餐廳管理</h3>
        <div v-else class="logo-collapsed">🍴</div>
      </div>

      <el-menu-item index="/restaurant-admin/dashboard">
        <el-icon>
          <House />
        </el-icon>
        <template #title>儀表板</template>
      </el-menu-item>

      <el-menu-item index="/restaurant-admin/settings">
        <el-icon>
          <Setting />
        </el-icon>
        餐廳設定
      </el-menu-item>
      <!-- <el-sub-menu index="settings">
        <template #title>
          <el-icon>
            <Setting />
          </el-icon>
          <span>餐廳設定</span>
        </template> -->
      <!-- <el-menu-item index="/restaurant-admin/settings/hours">營業時間</el-menu-item>
        <el-menu-item index="/restaurant-admin/settings/contact">聯絡資訊</el-menu-item> -->
      <!-- </el-sub-menu> -->

      <el-sub-menu index="menu">
        <template #title>
          <el-icon>
            <Dish />
          </el-icon>
          <span>菜單管理</span>
        </template>
        <el-menu-item index="/restaurant-admin/menu">菜單總覽</el-menu-item>
        <el-menu-item index="/restaurant-admin/menu/categories">分類管理</el-menu-item>
        <el-menu-item index="/restaurant-admin/menu/items">菜品管理</el-menu-item>
      </el-sub-menu>

      <el-sub-menu index="reservations">
        <template #title>
          <el-icon>
            <Calendar />
          </el-icon>
          <span>預約管理</span>
        </template>
        <el-menu-item index="/restaurant-admin/reservations">預約列表</el-menu-item>
        <el-menu-item index="/restaurant-admin/reservations/calendar">預約日曆</el-menu-item>
        <!-- <el-menu-item index="/restaurant-admin/reservations/settings">預約設定</el-menu-item> -->
      </el-sub-menu>

      <!-- <el-sub-menu index="tables">
        <template #title>
          <el-icon>
            <Grid />
          </el-icon>
          <span>桌位管理</span>
        </template>
        <el-menu-item index="/restaurant-admin/tables">桌位列表</el-menu-item>
        <el-menu-item index="/restaurant-admin/tables/layout">桌位配置</el-menu-item>
        <el-menu-item index="/restaurant-admin/tables/settings">桌位設定</el-menu-item>
      </el-sub-menu> -->

      <el-sub-menu index="staff">
        <template #title>
          <el-icon>
            <User />
          </el-icon>
          <span>員工管理</span>
        </template>
        <el-menu-item index="/restaurant-admin/staff">員工列表</el-menu-item>
        <el-menu-item index="/restaurant-admin/staff/schedule">排班管理</el-menu-item>
        <el-menu-item index="/restaurant-admin/staff/permissions">權限設定</el-menu-item>
      </el-sub-menu>

      <el-sub-menu index="analytics">
        <template #title>
          <el-icon>
            <TrendCharts />
          </el-icon>
          <span>營運分析</span>
        </template>
        <el-menu-item index="/restaurant-admin/analytics">營運總覽</el-menu-item>
        <el-menu-item index="/restaurant-admin/analytics/reservations">預約分析</el-menu-item>
        <el-menu-item index="/restaurant-admin/analytics/revenue">營收分析</el-menu-item>
      </el-sub-menu>

      <el-menu-item index="/member/dashboard">
        <el-icon>
          <Back />
        </el-icon>
        <template #title>返回會員中心</template>
      </el-menu-item>

      <el-menu-item index="logout" @click="handleLogout">
        <el-icon>
          <SwitchButton />
        </el-icon>
        <template #title>登出</template>
      </el-menu-item>

    </el-menu>

    <div class="collapse-button" @click="toggleCollapse">
      <el-icon v-if="isCollapse">
        <ArrowRight />
      </el-icon>
      <el-icon v-else>
        <ArrowLeft />
      </el-icon>
    </div>
  </div>
</template>

<script setup>
// import { defineProps, defineEmits } from 'vue';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import {
  House,
  Dish,
  Calendar,
  User,
  Grid,
  TrendCharts,
  Setting,
  Back,
  ArrowLeft,
  ArrowRight,
  SwitchButton,
} from '@element-plus/icons-vue';

const props = defineProps({
  isCollapse: Boolean,
});

const emit = defineEmits(['toggle-collapse']);

const router = useRouter();
const authStore = useAuthStore();

const handleOpen = (key, keyPath) => {
  console.log(key, keyPath);
};
const handleClose = (key, keyPath) => {
  console.log(key, keyPath);
};

const toggleCollapse = () => {
  emit('toggle-collapse');
};

const handleLogout = async () => {
  try {
    await authStore.logout();
    router.push({ name: 'Login' });
  } catch (error) {
    console.error('登出失敗:', error);
    // 即使登出失敗，也要導向登入頁面
    router.push({ name: 'Login' });
  }
};
</script>

<style scoped>
.sidebar-wrapper {
  position: fixed;
  top: 70px;
  left: 0;
  height: calc(100vh - 70px);
  z-index: 1000;
}

.el-menu-vertical-demo:not(.el-menu--collapse) {
  width: 200px;
}

.el-menu-vertical-demo {
  height: 100%;
  overflow-y: auto;
  overflow-x: hidden;
  border-right: 1px solid #e6e6e6;
}

.logo-container {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px 0;
  border-bottom: 1px solid #eee;
}

.logo {
  height: 40px;
  margin-right: 10px;
}

.logo-collapsed {
  font-size: 24px;
  text-align: center;
}

.collapse-button {
  position: absolute;
  bottom: 20px;
  left: 50%;
  transform: translateX(-50%);
  cursor: pointer;
  padding: 8px;
  border-radius: 50%;
  background-color: #f0f2f5;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  justify-content: center;
  width: 32px;
  height: 32px;
  z-index: 10;
  transition: all 0.3s ease;
}

.collapse-button:hover {
  background-color: #e0e2e5;
}

/* 自定義滾動條樣式 */
.el-menu-vertical-demo::-webkit-scrollbar {
  width: 6px;
}

.el-menu-vertical-demo::-webkit-scrollbar-track {
  background: #f1f1f1;
  border-radius: 3px;
}

.el-menu-vertical-demo::-webkit-scrollbar-thumb {
  background: #c1c1c1;
  border-radius: 3px;
}

.el-menu-vertical-demo::-webkit-scrollbar-thumb:hover {
  background: #a8a8a8;
}

/* 確保子選單項目有適當的間距 */
.el-menu .el-sub-menu .el-menu-item {
  padding-left: 40px !important;
  min-height: 40px;
}

/* 改善子選單的視覺效果 */
.el-menu .el-sub-menu .el-menu-item:hover {
  background-color: #ecf5ff;
}

/* 確保側邊欄在收合狀態下的寬度 */
.sidebar-wrapper .el-menu--collapse {
  width: 64px;
}

/* 為側邊欄添加平滑過渡效果 */
.sidebar-wrapper {
  transition: width 0.3s ease;
}

/* 改善 logo 區域的樣式 */
.logo-container h3 {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

/* 確保選單項目有適當的高度 */
.el-menu-item {
  min-height: 48px;
  line-height: 48px;
}

/* 改善子選單的縮進 */
.el-sub-menu .el-menu-item {
  padding-left: 48px !important;
}
</style>