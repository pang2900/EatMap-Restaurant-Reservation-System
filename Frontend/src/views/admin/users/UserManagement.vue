<template>
  <div class="user-management">
    <!-- 頁面標題和操作 -->
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">用戶管理</h1>
        <p class="page-description">管理系統中的所有用戶帳戶</p>
      </div>
      <div class="header-actions">
        <el-button type="primary" @click="showCreateDialog = true">
          <i class="fas fa-plus me-2"></i>
          新增用戶
        </el-button>
        <el-button @click="exportUsers">
          <i class="fas fa-download me-2"></i>
          匯出資料
        </el-button>
      </div>
    </div>

    <!-- 統計卡片 -->
    <div class="stats-row">
      <div class="stat-card">
        <div class="stat-icon total">
          <i class="fas fa-users"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ userStats.total }}</div>
          <div class="stat-label">總用戶數</div>
        </div>
      </div>
      
      <div class="stat-card">
        <div class="stat-icon active">
          <i class="fas fa-user-check"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ userStats.active }}</div>
          <div class="stat-label">活躍用戶</div>
        </div>
      </div>
      
      <div class="stat-card">
        <div class="stat-icon new">
          <i class="fas fa-user-plus"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ userStats.newThisMonth }}</div>
          <div class="stat-label">本月新增</div>
        </div>
      </div>
      
      <div class="stat-card">
        <div class="stat-icon blocked">
          <i class="fas fa-user-slash"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ userStats.blocked }}</div>
          <div class="stat-label">已封鎖</div>
        </div>
      </div>
    </div>

    <!-- 搜尋和篩選 -->
    <div class="search-section">
      <div class="search-filters">
        <div class="filter-group">
          <el-input
            v-model="searchQuery"
            placeholder="搜尋用戶名稱、電子郵件或電話"
            class="search-input"
            @input="handleSearch"
          >
            <template #prefix>
              <i class="fas fa-search"></i>
            </template>
          </el-input>
        </div>
        
        <div class="filter-group">
          <el-select v-model="roleFilter" placeholder="會員角色篩選" @change="handleFilter">
            <el-option label="全部角色" value=""></el-option>
            <el-option
              v-for="role in roles"
              :key="role.roleId"
              :label="role.roleName"
              :value="role.roleCode"
            ></el-option>
          </el-select>
        </div>
        
        <div class="filter-group">
          <el-select v-model="statusFilter" placeholder="狀態篩選" @change="handleFilter">
            <el-option label="全部狀態" value=""></el-option>
            <el-option label="活躍" value="active"></el-option>
            <el-option label="停用" value="inactive"></el-option>
            <el-option label="封鎖" value="blocked"></el-option>
          </el-select>
        </div>
        
        <div class="filter-group">
          <el-date-picker
            v-model="dateRange"
            type="daterange"
            range-separator="至"
            start-placeholder="開始日期"
            end-placeholder="結束日期"
            @change="handleFilter"
          />
        </div>
        
        <el-button @click="resetFilters">
          <i class="fas fa-undo me-2"></i>
          重置
        </el-button>
      </div>
    </div>

    <!-- 用戶列表 -->
    <div class="users-table-container">
      <el-table
        :data="paginatedUsers"
        v-loading="loading"
        stripe
        class="users-table"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="55" />
        
        <el-table-column label="用戶資訊" min-width="100"> <!-- 保持 min-width=150 -->
          <template #default="{ row }">
            <div class="user-info">
              <el-avatar :size="40" class="user-avatar">
                <img v-if="row.avatar" :src="row.avatar" :alt="row.nickname" />
                <i v-else class="fas fa-user"></i>
              </el-avatar>
              <div class="user-details">
                <div class="user-name">{{ row.nickname }}</div>
                <div class="user-email">{{ row.email }}</div>
              </div>
            </div>
          </template>
        </el-table-column>
        
        <el-table-column label="角色" width="120">
          <template #default="{ row }">
            <el-tag :type="getRoleTagType(row.roles)" class="role-tag-custom">
              {{ getRoleText(row.roles) }}
            </el-tag>
          </template>
        </el-table-column>

        <el-table-column label="狀態" width="100">
          <template #default="{ row }">
            <el-tag :type="getStatusTagType(row.status)" size="small">
              {{ getStatusText(row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        
        <el-table-column label="電話" width="130">
          <template #default="{ row }">
            {{ row.phone || '-' }}
          </template>
        </el-table-column>
        
        <el-table-column label="註冊時間" width="150">
          <template #default="{ row }">
            {{ formatDate(row.createdAt) }}
          </template>
        </el-table-column>
        
        <el-table-column label="最後登入" width="150">
          <template #default="{ row }">
            {{ formatDate(row.lastLoginAt) }}
          </template>
        </el-table-column>
        
        <el-table-column label="操作" width="220" fixed="right">
          <template #default="{ row }">
            <div class="action-buttons">
              <el-button link size="small" @click="viewUser(row)">
                <i class="fas fa-eye"></i>
                查看
              </el-button>
              <el-button link size="small" @click="editUser(row)">
                <i class="fas fa-edit"></i>
                編輯
              </el-button>
              <el-dropdown @command="handleCommand($event, row)">
                <el-button link size="small">
                  更多
                  <i class="fas fa-caret-down"></i>
                </el-button>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item command="view" :divided="true">
                      <i class="fas fa-eye"></i> 查看
                    </el-dropdown-item>
                    <el-dropdown-item command="edit">
                      <i class="fas fa-edit"></i> 編輯
                    </el-dropdown-item>
                    <el-dropdown-item command="toggleStatus" :divided="true">
                      <i :class="row.status === 'blocked' ? 'fas fa-unlock' : 'fas fa-ban'"></i>
                      {{ row.status === 'blocked' ? '解除封鎖' : '封鎖' }}
                    </el-dropdown-item>
                    <el-dropdown-item command="delete" divided>
                      <i class="fas fa-trash"></i> 刪除
                    </el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </div>
          </template>
        </el-table-column>
      </el-table>

      <!-- 分頁 -->
      <div class="pagination-container">
        <div class="pagination-info">
          顯示 {{ (currentPage - 1) * pageSize + 1 }} - {{ Math.min(currentPage * pageSize, totalUsers) }} 
          共 {{ totalUsers }} 筆資料
        </div>
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="totalUsers"
          layout="sizes, prev, pager, next, jumper"
          @size-change="handleSizeChange"
          @current-change="handleCurrentChange"
        />
      </div>
    </div>

    <!-- 批量操作 -->
    <div class="bulk-actions" v-if="selectedUsers.length > 0">
      <div class="bulk-info">
        已選擇 {{ selectedUsers.length }} 個用戶
      </div>
      <div class="bulk-buttons">
        <el-button @click="bulkAction('activate')">批量啟用</el-button>
        <el-button @click="bulkAction('deactivate')">批量停用</el-button>
        <el-button @click="bulkAction('delete')" type="danger">批量刪除</el-button>
      </div>
    </div>

    <!-- 新增/編輯用戶對話框 -->
    <el-dialog
      v-model="showCreateDialog"
      :title="editingUser ? '編輯用戶' : '新增用戶'"
      width="600px"
      @closed="resetForm"
    >
      <UserForm
        :user="editingUser"
        @submit="handleUserSubmit"
        @cancel="showCreateDialog = false"
      />
    </el-dialog>

    <!-- 用戶詳情對話框 -->
    <el-dialog
      v-model="showDetailDialog"
      title="用戶詳情"
      width="800px"
    >
      <UserDetail
        v-if="selectedUser"
        :user="selectedUser"
        @edit="editUser"
        @close="showDetailDialog = false"
      />
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, watch } from 'vue';
import { useRouter } from 'vue-router';
import UserForm from '@/components/admin/user-management/UserForm.vue';
import UserTable from '@/components/admin/user-management/UserTable.vue';
import UserDetail from './UserDetail.vue';
import { ROLES } from '@/utils/permissions';
import { getAllMembers, fetchAllRoles, assignRoleToMember, getMemberStatistics } from '@/api/member';

const router = useRouter();

// 響應式資料
const loading = ref(false);
const searchQuery = ref('');
const roleFilter = ref(''); // 將 levelFilter 改為 roleFilter
const statusFilter = ref('');
const dateRange = ref([]);
const currentPage = ref(1);
const pageSize = ref(20);
const selectedUsers = ref([]);
const showCreateDialog = ref(false);
const showDetailDialog = ref(false);
const editingUser = ref(null);
const selectedUser = ref(null);

// 用戶統計
const userStats = ref({
  total: 0,
  active: 0,
  newThisMonth: 0,
  blocked: 0
});

const roles = ref([]); // 角色資料
const users = ref([]); // 用戶資料
const totalUsers = ref(0); // 用戶總數

// 計算屬性
const paginatedUsers = computed(() => {
  return users.value;
});

// 取得用戶資料
const fetchUsers = async () => {
  loading.value = true;
  try {
    const params = {
      name: searchQuery.value,
      roleCode: roleFilter.value === '' ? undefined : roleFilter.value, // 使用 roleCode 篩選
      pageNumber: currentPage.value,
      pageSize: pageSize.value,
    };
    
    // 移除空值參數
    Object.keys(params).forEach(key => {
      if (params[key] === undefined || params[key] === '') {
        delete params[key];
      }
    });
    
    console.log('🔍 API 請求參數:', params);
    console.log('🌐 API 基礎 URL:', import.meta.env.VITE_API_BASEURL);
    console.log('📡 完整請求 URL: /api/AdminMember');
    
    const response = await getAllMembers(params);
    console.log('📥 API 回應:', response);
    console.log('📊 回應狀態:', response.status);
    console.log('📋 回應資料結構:', {
      hasData: !!response.data,
      hasSuccess: !!response.data?.success,
      hasDataData: !!response.data?.data,
      dataKeys: response.data ? Object.keys(response.data) : [],
      dataDataKeys: response.data?.data ? Object.keys(response.data.data) : []
    });
    
    // 適配新的統一 API 回應格式
    if (response.data && response.data.success && response.data.data) {
      const apiData = response.data.data;
      if (Array.isArray(apiData.items)) {
        users.value = apiData.items.map(member => ({
          ...member,
          id: member.memberId,
          nickname: member.nickname || '未設定',
          email: member.email || member.phone || '未設定',
          phone: member.phone || '未設定',
          roles: member.memberRoles ? member.memberRoles.map(mr => mr.role && mr.role.roleCode ? mr.role.roleCode : 'unknown') : [],
          status: getStatusFromStatusId(member.statusId),
          avatar: member.avatar,
          createdAt: member.registerDate,
          lastLoginAt: member.lastLoginDate
        }));
        totalUsers.value = apiData.totalCount || 0;
        // 更新統計資料中的總用戶數
        userStats.value.total = apiData.totalCount || 0;
      } else {
        console.error('API 回應格式錯誤 - items 不是陣列:', apiData);
        ElMessage.error('取得用戶資料失敗：資料格式不正確。');
        users.value = [];
        totalUsers.value = 0;
      }
    } else {
      console.error('API 回應格式錯誤:', response.data);
      ElMessage.error('取得用戶資料失敗：API 回應格式不正確。');
      users.value = [];
      totalUsers.value = 0;
    }
  } catch (err) {
    console.error('載入用戶資料失敗:', err);
    ElMessage.error(`載入用戶資料失敗：${err.message || '請稍後再試'}`);
    users.value = [];
    totalUsers.value = 0;
  } finally {
    loading.value = false;
  }
};

// 取得角色資料
const fetchRoles = async () => {
  try {
    const response = await fetchAllRoles();
    if (response.data && response.data.data && Array.isArray(response.data.data)) {
      roles.value = response.data.data; // 直接使用後端返回的角色資料
    } else {
      ElMessage.error('取得角色資料失敗：資料格式不正確。');
    }
  } catch (err) {
    console.error('載入角色資料失敗:', err);
    ElMessage.error('載入角色資料失敗，請稍後再試。');
  }
};

// 取得用戶統計資料
const fetchUserStatistics = async () => {
  try {
    const response = await getMemberStatistics();
    if (response.data && response.data.success && response.data.data) {
      const stats = response.data.data;
      userStats.value = {
        total: stats.totalMembers || 0,
        active: stats.activeMembers || 0,
        newThisMonth: stats.newMembersThisMonth || 0,
        blocked: stats.blacklistedMembers || 0
      };
    } else {
      console.warn('統計資料格式不正確:', response.data);
    }
  } catch (err) {
    console.error('載入統計資料失敗:', err);
    // 保持預設值，不顯示錯誤訊息以免影響用戶體驗
  }
};

onMounted(() => {
  fetchUsers();
  fetchRoles(); // 確保在組件掛載時獲取角色資料
  fetchUserStatistics();
});

// 分頁、查詢、篩選
const handleSearch = () => {
  currentPage.value = 1;
  fetchUsers();
};
const handleFilter = () => {
  currentPage.value = 1;
  fetchUsers();
};
const resetFilters = () => {
  searchQuery.value = '';
  roleFilter.value = ''; // 重置 roleFilter
  statusFilter.value = '';
  dateRange.value = [];
  currentPage.value = 1;
  fetchUsers();
};
const handleSizeChange = (size) => {
  pageSize.value = size;
  currentPage.value = 1;
  fetchUsers();
};
const handleCurrentChange = (page) => {
  currentPage.value = page;
  fetchUsers();
};

// 編輯/指派角色
const assignRole = async (userId, roleId) => {
  try {
    await assignRoleToMember({ memberId: userId, roleId });
    ElMessage.success('角色指派成功');
    fetchUsers();
  } catch (error) {
    ElMessage.error('角色指派失敗');
  }
};

// 狀態轉換函數
const getStatusFromStatusId = (statusId) => {
  const statusMap = {
    1: 'active',    // 活躍
    2: 'inactive',  // 停用
    3: 'blocked'    // 封鎖
  };
  return statusMap[statusId] || 'inactive';
};

// 方法
const getRoleText = (roles) => {
  const roleMap = {
    [ROLES.ADMIN]: '系統管理員',
    [ROLES.RESTAURANT_ADMIN]: '餐廳管理者',
    'Restaurant Owner': '餐廳管理者', // 保持兼容性，直到後端完全修正
    [ROLES.MEMBER]: '會員',
    [ROLES.CUSTOMER]: '訪客',
    [ROLES.SYSTEM_ADMIN]: '管理員' // 新增 SystemAdmin 顯示文本
  };
  
  // 優先判斷 SystemAdmin
  if (roles.includes(ROLES.SYSTEM_ADMIN)) return roleMap[ROLES.SYSTEM_ADMIN];
  if (roles.includes(ROLES.ADMIN)) return roleMap[ROLES.ADMIN];
  if (roles.includes(ROLES.RESTAURANT_ADMIN) || roles.includes('Restaurant Owner')) return roleMap[ROLES.RESTAURANT_ADMIN];
  if (roles.includes(ROLES.CUSTOMER)) return roleMap[ROLES.CUSTOMER];
  return roleMap[ROLES.MEMBER];
};

const getRoleTagType = (roles) => {
  // 優先判斷 SystemAdmin
  if (roles.includes(ROLES.SYSTEM_ADMIN)) return 'tag-system-admin'; // 使用自定義類別
  if (roles.includes(ROLES.ADMIN)) return 'danger';
  if (roles.includes(ROLES.RESTAURANT_ADMIN) || roles.includes('Restaurant Owner')) return 'warning';
  if (roles.includes(ROLES.MEMBER)) return 'success';
  return 'info';
};

const getStatusText = (status) => {
  const statusMap = {
    'active': '活躍',
    'inactive': '停用',
    'blocked': '封鎖'
  };
  return statusMap[status] || status;
};

const getStatusTagType = (status) => {
  const typeMap = {
    'active': 'success',
    'inactive': 'warning',
    'blocked': 'danger'
  };
  return typeMap[status] || 'info';
};

const formatDate = (date) => {
  if (!date) return '-';
  // 直接從 ISO 格式字串中提取日期部分，避免時區轉換問題
  return date.split('T')[0];
};

const handleSelectionChange = (selection) => {
  selectedUsers.value = selection;
};

const viewUser = (user) => {
  selectedUser.value = user;
  showDetailDialog.value = true;
};

const editUser = (user) => {
  editingUser.value = { ...user };
  showCreateDialog.value = true;
};

const toggleUserStatus = async (user) => {
  try {
    const newStatus = user.status === 'blocked' ? 'active' : 'blocked';
    const action = newStatus === 'blocked' ? '封鎖' : '解除封鎖';
    
    await ElMessageBox.confirm(
      `確定要${action}用戶 ${user.nickname} 嗎？`,
      '確認操作',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    );
    
    // 這裡應該調用 API
    user.status = newStatus;
    ElMessage.success(`${action}成功`);
    // 刷新統計資料
    await refreshStatistics();
  } catch (error) {
    // 用戶取消操作
  }
};

const deleteUser = async (user) => {
  try {
    await ElMessageBox.confirm(
      `確定要刪除用戶 ${user.nickname} 嗎？此操作無法復原。`,
      '確認刪除',
      {
        confirmButtonText: '刪除',
        cancelButtonText: '取消',
        type: 'error'
      }
    );
    
    // 這裡應該調用 API
    const index = users.value.findIndex(u => u.id === user.id);
    if (index > -1) {
      users.value.splice(index, 1);
    }
    
    ElMessage.success('刪除成功');
    // 刷新統計資料
    await refreshStatistics();
  } catch (error) {
    // 用戶取消操作
  }
};

const bulkAction = async (action) => {
  try {
    const actionText = {
      'activate': '啟用',
      'deactivate': '停用',
      'delete': '刪除'
    }[action];
    
    await ElMessageBox.confirm(
      `確定要${actionText} ${selectedUsers.value.length} 個用戶嗎？`,
      '批量操作確認',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: action === 'delete' ? 'error' : 'warning'
      }
    );
    
    // 這裡應該調用 API
    selectedUsers.value.forEach(user => {
      switch (action) {
        case 'activate':
          user.status = 'active';
          break;
        case 'deactivate':
          user.status = 'inactive';
          break;
        case 'delete':
          const index = users.value.findIndex(u => u.id === user.id);
          if (index > -1) {
            users.value.splice(index, 1);
          }
          break;
      }
    });
    
    selectedUsers.value = [];
    ElMessage.success(`批量${actionText}成功`);
    // 刷新統計資料
    await refreshStatistics();
  } catch (error) {
    // 用戶取消操作
  }
};

const handleUserSubmit = async (userData) => {
  try {
    if (editingUser.value) {
      // 編輯用戶
      const index = users.value.findIndex(u => u.id === editingUser.value.id);
      if (index > -1) {
        users.value[index] = { ...users.value[index], ...userData };
      }
      ElMessage.success('用戶更新成功');
    } else {
      // 新增用戶
      const newUser = {
        id: Date.now(),
        ...userData,
        createdAt: new Date(),
        lastLoginAt: null
      };
      users.value.unshift(newUser);
      ElMessage.success('用戶新增成功');
    }
    
    showCreateDialog.value = false;
    // 刷新統計資料
    await refreshStatistics();
  } catch (error) {
    ElMessage.error('操作失敗');
  }
};

const resetForm = () => {
  editingUser.value = null;
};

const exportUsers = () => {
  ElMessage.info('匯出功能開發中');
};

// 刷新統計資料
const refreshStatistics = async () => {
  await fetchUserStatistics();
};

// 生命週期
onMounted(() => {
  // 初始化資料
});
</script>

<style scoped>
.user-management {
  max-width: 1400px;
  margin: 0 auto;
}

/* 頁面標題 */
.page-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 24px;
}

.page-title {
  font-size: 28px;
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 8px;
}

.page-description {
  color: #7f8c8d;
  margin: 0;
}

.header-actions {
  display: flex;
  gap: 12px;
}

/* 統計卡片 */
.stats-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.stat-card {
  background: white;
  padding: 20px;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  display: flex;
  align-items: center;
  gap: 16px;
}

.stat-icon {
  width: 50px;
  height: 50px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 20px;
  color: white;
}

.stat-icon.total {
  background: linear-gradient(45deg, #3498db, #2980b9);
}

.stat-icon.active {
  background: linear-gradient(45deg, #2ecc71, #27ae60);
}

.stat-icon.new {
  background: linear-gradient(45deg, #f39c12, #e67e22);
}

.stat-icon.blocked {
  background: linear-gradient(45deg, #e74c3c, #c0392b);
}

.stat-number {
  font-size: 24px;
  font-weight: 700;
  color: #2c3e50;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 14px;
  color: #7f8c8d;
}

/* 搜尋區域 */
.search-section {
  background: white;
  padding: 20px;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  margin-bottom: 24px;
}

.search-filters {
  display: flex;
  gap: 16px;
  align-items: center;
  flex-wrap: wrap;
}

.filter-group {
  min-width: 200px;
}

.search-input {
  width: 300px;
}

/* 表格容器 */
.users-table-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  overflow: hidden;
}

.users-table {
  width: 100%;
}

.user-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.user-avatar {
  background: linear-gradient(45deg, #3498db, #2980b9);
}

.user-details {
  flex: 1;
  overflow: hidden; /* 確保內容超出時隱藏 */
  white-space: nowrap; /* 確保文本不換行 */
  text-overflow: ellipsis; /* 文本溢出時顯示省略號 */
}

.user-name {
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 4px;
  overflow: hidden; /* 確保內容超出時隱藏 */
  white-space: nowrap; /* 確保文本不換行 */
  text-overflow: ellipsis; /* 文本溢出時顯示省略號 */
}

.user-email {
  font-size: 14px;
  color: #7f8c8d;
  overflow: hidden; /* 確保內容超出時隱藏 */
  white-space: nowrap; /* 確保文本不換行 */
  text-overflow: ellipsis; /* 文本溢出時顯示省略號 */
}

.action-buttons {
  display: flex;
  gap: 8px;
}

.action-buttons .el-button {
  padding: 4px 8px;
}

.text-success {
  color: #27ae60 !important;
}

.text-warning {
  color: #f39c12 !important;
}

.text-danger {
  color: #e74c3c !important;
}

/* 分頁 */
.pagination-container {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 20px;
  border-top: 1px solid #f0f0f0;
}

.pagination-info {
  font-size: 14px;
  color: #7f8c8d;
}

/* 批量操作 */
.bulk-actions {
  position: fixed;
  bottom: 20px;
  left: 50%;
  transform: translateX(-50%);
  background: white;
  padding: 16px 24px;
  border-radius: 12px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.15);
  display: flex;
  align-items: center;
  gap: 16px;
  z-index: 1000;
}

.bulk-info {
  font-weight: 600;
  color: #2c3e50;
}

.bulk-buttons {
  display: flex;
  gap: 8px;
}

/* 響應式設計 */
@media (max-width: 1200px) {
  .search-filters {
    flex-direction: column;
    align-items: stretch;
  }
  
  .filter-group {
    min-width: auto;
  }
  
  .search-input {
    width: 100%;
  }
}

@media (max-width: 768px) {
  .page-header {
    flex-direction: column;
    gap: 16px;
  }
  
  .header-actions {
    width: 100%;
    justify-content: flex-start;
  }
  
  .stats-row {
    grid-template-columns: repeat(2, 1fr);
  }
  
  .users-table {
    font-size: 14px;
  }
  
  .pagination-container {
    flex-direction: column;
    gap: 16px;
  }
  
  .bulk-actions {
    position: relative;
    left: auto;
    bottom: auto;
    transform: none;
    margin-top: 20px;
    flex-direction: column;
    align-items: stretch;
  }
}

@media (max-width: 576px) {
  .stats-row {
    grid-template-columns: 1fr;
  }
  
  .stat-card {
    padding: 16px;
  }
  
  .stat-number {
    font-size: 20px;
  }
}

/* 自定義 SystemAdmin 標籤顏色 */
.el-tag.tag-system-admin {
  background-color: #6200EE; /* 深紫色 */
  color: white;
  border-color: #6200EE;
}

.el-tag.tag-system-admin .el-tag__close {
  color: white;
}

/* 自定義角色標籤樣式 */
.el-tag.role-tag-custom {
  font-size: 14px; /* Element UI 預設為 12px，增加 2px */
  height: auto; /* 讓內容撐開高度 */
  padding: 0 9px; /* 調整內邊距 */
  line-height: 22px; /* 調整行高 */
}
</style>