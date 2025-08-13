<template>
  <div class="permission-test">
    <h3>權限系統測試</h3>
    
    <div class="user-info">
      <h4>當前用戶資訊</h4>
      <p><strong>登入狀態：</strong>{{ authStore.isAuthenticated ? '已登入' : '未登入' }}</p>
      <p><strong>用戶角色：</strong>{{ userRoles.join(', ') || '無' }}</p>
      <p><strong>標準化角色：</strong>{{ normalizedRoles.join(', ') || '無' }}</p>
      <p><strong>最高權限等級：</strong>{{ highestRoleLevel }}</p>
    </div>

    <div class="role-checks">
      <h4>角色檢查</h4>
      <div class="check-item">
        <span>是否為訪客：</span>
        <el-tag :type="authStore.isGuest ? 'success' : 'info'">
          {{ authStore.isGuest ? '是' : '否' }}
        </el-tag>
      </div>
      
      <div class="check-item">
        <span>是否為會員：</span>
        <el-tag :type="authStore.isMember ? 'success' : 'info'">
          {{ authStore.isMember ? '是' : '否' }}
        </el-tag>
      </div>
      
      <div class="check-item">
        <span>是否為餐廳管理者：</span>
        <el-tag :type="authStore.isRestaurantAdmin ? 'success' : 'info'">
          {{ authStore.isRestaurantAdmin ? '是' : '否' }}
        </el-tag>
      </div>
      
      <div class="check-item">
        <span>是否為系統管理員：</span>
        <el-tag :type="authStore.isSystemAdmin ? 'success' : 'info'">
          {{ authStore.isSystemAdmin ? '是' : '否' }}
        </el-tag>
      </div>
    </div>

    <div class="permission-checks">
      <h4>權限檢查</h4>
      <div class="check-item" v-for="role in allRoles" :key="role">
        <span>可訪問 {{ role }}：</span>
        <el-tag :type="authStore.canAccessRole(role) ? 'success' : 'danger'">
          {{ authStore.canAccessRole(role) ? '是' : '否' }}
        </el-tag>
      </div>
    </div>

    <div class="accessible-roles">
      <h4>可訪問的角色</h4>
      <div class="role-tags">
        <el-tag 
          v-for="role in accessibleRoles" 
          :key="role" 
          type="success"
          class="role-tag"
        >
          {{ role }}
        </el-tag>
      </div>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { useAuthStore } from '@/stores/auth';
import { ROLES } from '@/utils/permissions';
import { ElTag } from 'element-plus';

const authStore = useAuthStore();

const userRoles = computed(() => authStore.userRoles);
const normalizedRoles = computed(() => authStore.normalizedRoles);
const highestRoleLevel = computed(() => authStore.highestRoleLevel);
const accessibleRoles = computed(() => authStore.accessibleRoles);

const allRoles = Object.values(ROLES);
</script>

<style scoped>
.permission-test {
  padding: 20px;
  border: 1px solid #dcdfe6;
  border-radius: 8px;
  margin: 20px 0;
}

.user-info,
.role-checks,
.permission-checks,
.accessible-roles {
  margin-bottom: 20px;
}

.user-info h4,
.role-checks h4,
.permission-checks h4,
.accessible-roles h4 {
  margin-bottom: 10px;
  color: #303133;
}

.check-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
  padding: 8px;
  background: #f5f7fa;
  border-radius: 4px;
}

.role-tags {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.role-tag {
  margin: 2px;
}
</style>