<template>
  <div class="user-permissions">
    <!-- 頁面標題 -->
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">用戶權限管理</h1>
        <p class="page-description">管理系統中的用戶角色和權限設定</p>
      </div>
      <div class="header-actions">
        <el-button @click="showCreateRoleDialog = true">
          <i class="fas fa-plus me-2"></i>
          新增角色
        </el-button>
        <el-button @click="exportPermissions">
          <i class="fas fa-download me-2"></i>
          匯出權限
        </el-button>
      </div>
    </div>

    <!-- 權限概覽 -->
    <div class="permissions-overview">
      <div class="overview-card" v-for="role in roleStats" :key="role.key">
        <div class="card-icon" :style="{ backgroundColor: role.color }">
          <i :class="role.icon"></i>
        </div>
        <div class="card-content">
          <div class="card-number">{{ role.count }}</div>
          <div class="card-label">{{ role.label }}</div>
        </div>
      </div>
    </div>

    <!-- 權限管理標籤頁 -->
    <div class="permissions-tabs">
      <el-tabs v-model="activeTab" type="card">
        <!-- 角色管理 -->
        <el-tab-pane label="角色管理" name="roles">
          <div class="roles-section">
            <div class="roles-grid">
              <div 
                v-for="role in systemRoles" 
                :key="role.key"
                class="role-card"
              >
                <div class="role-header">
                  <div class="role-info">
                    <h4 class="role-name">{{ role.name }}</h4>
                    <p class="role-description">{{ role.description }}</p>
                  </div>
                  <div class="role-actions">
                    <el-button 
                      link
                      @click="editRole(role)"
                      :disabled="role.isSystem"
                    >
                      編輯
                    </el-button>
                    <el-button 
                      link
                      @click="deleteRole(role)"
                      :disabled="role.isSystem"
                      class="delete-btn"
                    >
                      刪除
                    </el-button>
                  </div>
                </div>
                
                <div class="role-permissions">
                  <div class="permissions-title">權限列表</div>
                  <div class="permissions-list">
                    <el-tag 
                      v-for="permission in role.permissions" 
                      :key="permission"
                      size="small"
                      class="permission-tag"
                    >
                      {{ getPermissionText(permission) }}
                    </el-tag>
                  </div>
                </div>
                
                <div class="role-users">
                  <div class="users-count">
                    <i class="fas fa-users"></i>
                    {{ role.userCount }} 個用戶
                  </div>
                  <el-button 
                    link
                    size="small"
                    @click="viewRoleUsers(role)"
                  >
                    查看用戶
                  </el-button>
                </div>
              </div>
            </div>
          </div>
        </el-tab-pane>

        <!-- 權限矩陣 -->
        <el-tab-pane label="權限矩陣" name="matrix">
          <div class="matrix-section">
            <div class="matrix-controls">
              <el-input
                v-model="matrixSearch"
                placeholder="搜尋權限..."
                prefix-icon="el-icon-search"
                style="width: 300px"
              />
              <el-select v-model="matrixFilter" placeholder="篩選分類">
                <el-option label="全部" value="" />
                <el-option label="用戶管理" value="user" />
                <el-option label="餐廳管理" value="restaurant" />
                <el-option label="系統管理" value="system" />
                <el-option label="報表查看" value="report" />
              </el-select>
            </div>

            <div class="permissions-matrix">
              <table class="matrix-table">
                <thead>
                  <tr>
                    <th class="permission-name">權限名稱</th>
                    <th v-for="role in systemRoles" :key="role.key" class="role-column">
                      {{ role.name }}
                    </th>
                  </tr>
                </thead>
                <tbody>
                  <tr v-for="permission in filteredPermissions" :key="permission.key">
                    <td class="permission-name">
                      <div class="permission-info">
                        <span class="permission-title">{{ permission.name }}</span>
                        <small class="permission-desc">{{ permission.description }}</small>
                      </div>
                    </td>
                    <td 
                      v-for="role in systemRoles" 
                      :key="role.key"
                      class="permission-cell"
                    >
                      <el-checkbox
                        :model-value="hasPermission(role, permission.key)"
                        @change="togglePermission(role, permission.key, $event)"
                        :disabled="role.isSystem"
                      />
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </el-tab-pane>

        <!-- 用戶角色分配 -->
        <el-tab-pane label="用戶角色" name="assignments">
          <div class="assignments-section">
            <div class="assignment-controls">
              <el-input
                v-model="userSearch"
                placeholder="搜尋用戶..."
                prefix-icon="el-icon-search"
                style="width: 300px"
              />
              <el-select v-model="roleFilter" placeholder="篩選角色">
                <el-option label="全部角色" value="" />
                <el-option 
                  v-for="role in systemRoles" 
                  :key="role.key"
                  :label="role.name" 
                  :value="role.key" 
                />
              </el-select>
            </div>

            <div class="users-table">
              <el-table :data="filteredUsers" style="width: 100%">
                <el-table-column prop="nickname" label="用戶名稱" width="150" />
                <el-table-column prop="email" label="電子郵件" width="200" />
                <el-table-column label="當前角色" width="200">
                  <template #default="scope">
                    <el-tag 
                      v-for="role in scope.row.roles" 
                      :key="role"
                      :type="getRoleTagType(role)"
                      size="small"
                      class="role-tag"
                    >
                      {{ getRoleText(role) }}
                    </el-tag>
                  </template>
                </el-table-column>
                <el-table-column prop="lastLoginAt" label="最後登入" width="150">
                  <template #default="scope">
                    {{ formatDate(scope.row.lastLoginAt) }}
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="200">
                  <template #default="scope">
                    <el-button 
                      link
                      size="small"
                      @click="editUserRoles(scope.row)"
                    >
                      編輯角色
                    </el-button>
                    <el-button 
                      link
                      size="small"
                      @click="viewUserDetail(scope.row)"
                    >
                      查看詳情
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>

    <!-- 新增角色對話框 -->
    <el-dialog
      v-model="showCreateRoleDialog"
      title="新增角色"
      width="600px"
    >
      <el-form :model="newRoleForm" :rules="roleRules" ref="roleFormRef" label-width="100px">
        <el-form-item label="角色名稱" prop="name">
          <el-input v-model="newRoleForm.name" placeholder="輸入角色名稱" />
        </el-form-item>
        <el-form-item label="角色描述" prop="description">
          <el-input 
            v-model="newRoleForm.description" 
            type="textarea" 
            rows="3"
            placeholder="輸入角色描述"
          />
        </el-form-item>
        <el-form-item label="權限設定">
          <div class="permission-checkboxes">
            <el-checkbox-group v-model="newRoleForm.permissions">
              <div v-for="category in permissionCategories" :key="category.key">
                <h5 class="category-title">{{ category.name }}</h5>
                <div class="category-permissions">
                  <el-checkbox 
                    v-for="permission in category.permissions" 
                    :key="permission.key"
                    :label="permission.key"
                  >
                    {{ permission.name }}
                  </el-checkbox>
                </div>
              </div>
            </el-checkbox-group>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCreateRoleDialog = false">取消</el-button>
        <el-button type="primary" @click="createRole">建立角色</el-button>
      </template>
    </el-dialog>

    <!-- 編輯用戶角色對話框 -->
    <el-dialog
      v-model="showEditUserRolesDialog"
      title="編輯用戶角色"
      width="500px"
    >
      <div class="user-role-edit">
        <div class="user-info">
          <h4>{{ editingUser?.nickname }}</h4>
          <p>{{ editingUser?.email }}</p>
        </div>
        
        <div class="role-assignment">
          <h5>角色分配</h5>
          <el-checkbox-group v-model="editingUserRoles">
            <el-checkbox 
              v-for="role in systemRoles" 
              :key="role.key"
              :label="role.key"
            >
              {{ role.name }}
            </el-checkbox>
          </el-checkbox-group>
        </div>
      </div>
      <template #footer>
        <el-button @click="showEditUserRolesDialog = false">取消</el-button>
        <el-button type="primary" @click="saveUserRoles">儲存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { ElButton, ElTabs, ElTabPane, ElTag, ElInput, ElSelect, ElOption, ElTable, ElTableColumn, ElDialog, ElForm, ElFormItem, ElCheckbox, ElCheckboxGroup, ElMessage } from 'element-plus';
import { ROLES } from '@/utils/permissions';

const router = useRouter();

// 響應式資料
const activeTab = ref('roles');
const showCreateRoleDialog = ref(false);
const showEditUserRolesDialog = ref(false);
const matrixSearch = ref('');
const matrixFilter = ref('');
const userSearch = ref('');
const roleFilter = ref('');
const editingUser = ref(null);
const editingUserRoles = ref([]);

const roleStats = ref([
  { key: 'admin', label: '系統管理員', count: 3, color: '#F56C6C', icon: 'fas fa-crown' },
  { key: 'restaurant_admin', label: '餐廳管理者', count: 45, color: '#E6A23C', icon: 'fas fa-store' },
  { key: 'member', label: '註冊會員', count: 1250, color: '#67C23A', icon: 'fas fa-user' },
  { key: 'customer', label: '訪客用戶', count: 5420, color: '#409EFF', icon: 'fas fa-users' }
]);

const systemRoles = ref([
  {
    key: 'ADMIN',
    name: '系統管理員',
    description: '擁有系統最高權限，可管理所有功能',
    permissions: ['user_manage', 'restaurant_manage', 'system_manage', 'report_view'],
    userCount: 3,
    isSystem: true
  },
  {
    key: 'RESTAURANT_ADMIN',
    name: '餐廳管理者',
    description: '管理餐廳相關功能和預約',
    permissions: ['restaurant_manage', 'reservation_manage', 'menu_manage'],
    userCount: 45,
    isSystem: true
  },
  {
    key: 'MEMBER',
    name: '註冊會員',
    description: '可進行預約和管理個人資料',
    permissions: ['reservation_create', 'profile_manage'],
    userCount: 1250,
    isSystem: true
  },
  {
    key: 'CUSTOMER',
    name: '訪客用戶',
    description: '可瀏覽餐廳資訊',
    permissions: ['restaurant_view'],
    userCount: 5420,
    isSystem: true
  }
]);

const allPermissions = ref([
  { key: 'user_manage', name: '用戶管理', description: '管理系統用戶', category: 'user' },
  { key: 'user_create', name: '建立用戶', description: '建立新用戶帳戶', category: 'user' },
  { key: 'user_edit', name: '編輯用戶', description: '編輯用戶資料', category: 'user' },
  { key: 'user_delete', name: '刪除用戶', description: '刪除用戶帳戶', category: 'user' },
  
  { key: 'restaurant_manage', name: '餐廳管理', description: '管理餐廳資訊', category: 'restaurant' },
  { key: 'restaurant_create', name: '建立餐廳', description: '建立新餐廳', category: 'restaurant' },
  { key: 'restaurant_edit', name: '編輯餐廳', description: '編輯餐廳資料', category: 'restaurant' },
  { key: 'restaurant_view', name: '瀏覽餐廳', description: '查看餐廳資訊', category: 'restaurant' },
  
  { key: 'reservation_manage', name: '預約管理', description: '管理預約記錄', category: 'reservation' },
  { key: 'reservation_create', name: '建立預約', description: '建立新預約', category: 'reservation' },
  { key: 'reservation_edit', name: '編輯預約', description: '編輯預約資料', category: 'reservation' },
  
  { key: 'system_manage', name: '系統管理', description: '管理系統設定', category: 'system' },
  { key: 'system_config', name: '系統配置', description: '配置系統參數', category: 'system' },
  { key: 'system_logs', name: '會員操作日誌', description: '查看會員操作日誌', category: 'system' },
  
  { key: 'report_view', name: '報表查看', description: '查看系統報表', category: 'report' },
  { key: 'report_export', name: '報表匯出', description: '匯出報表資料', category: 'report' }
]);

const users = ref([
  {
    id: 1,
    nickname: '張小明',
    email: 'zhang@example.com',
    roles: ['MEMBER'],
    lastLoginAt: new Date('2024-12-20')
  },
  {
    id: 2,
    nickname: '李小華',
    email: 'li@example.com',
    roles: ['RESTAURANT_ADMIN'],
    lastLoginAt: new Date('2024-12-19')
  }
]);

const newRoleForm = reactive({
  name: '',
  description: '',
  permissions: []
});

const roleRules = {
  name: [
    { required: true, message: '請輸入角色名稱', trigger: 'blur' }
  ],
  description: [
    { required: true, message: '請輸入角色描述', trigger: 'blur' }
  ]
};

// 計算屬性
const permissionCategories = computed(() => {
  const categories = {};
  
  allPermissions.value.forEach(permission => {
    if (!categories[permission.category]) {
      categories[permission.category] = {
        key: permission.category,
        name: getCategoryName(permission.category),
        permissions: []
      };
    }
    categories[permission.category].permissions.push(permission);
  });
  
  return Object.values(categories);
});

const filteredPermissions = computed(() => {
  let filtered = allPermissions.value;
  
  if (matrixSearch.value) {
    filtered = filtered.filter(p => 
      p.name.includes(matrixSearch.value) || 
      p.description.includes(matrixSearch.value)
    );
  }
  
  if (matrixFilter.value) {
    filtered = filtered.filter(p => p.category === matrixFilter.value);
  }
  
  return filtered;
});

const filteredUsers = computed(() => {
  let filtered = users.value;
  
  if (userSearch.value) {
    filtered = filtered.filter(u => 
      u.nickname.includes(userSearch.value) || 
      u.email.includes(userSearch.value)
    );
  }
  
  if (roleFilter.value) {
    filtered = filtered.filter(u => u.roles.includes(roleFilter.value));
  }
  
  return filtered;
});

// 方法
const getCategoryName = (category) => {
  const categoryMap = {
    user: '用戶管理',
    restaurant: '餐廳管理',
    reservation: '預約管理',
    system: '系統管理',
    report: '報表管理'
  };
  return categoryMap[category] || category;
};

const getPermissionText = (permission) => {
  const found = allPermissions.value.find(p => p.key === permission);
  return found ? found.name : permission;
};

const getRoleText = (role) => {
  const roleMap = {
    ADMIN: '系統管理員',
    RESTAURANT_ADMIN: '餐廳管理者',
    MEMBER: '會員',
    CUSTOMER: '訪客'
  };
  return roleMap[role] || role;
};

const getRoleTagType = (role) => {
  const typeMap = {
    ADMIN: 'danger',
    RESTAURANT_ADMIN: 'warning',
    MEMBER: 'success',
    CUSTOMER: 'info'
  };
  return typeMap[role] || 'info';
};

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('zh-TW');
};

const hasPermission = (role, permission) => {
  return role.permissions.includes(permission);
};

const togglePermission = (role, permission, hasPermission) => {
  if (role.isSystem) return;
  
  if (hasPermission) {
    role.permissions.push(permission);
  } else {
    role.permissions = role.permissions.filter(p => p !== permission);
  }
};

const editRole = (role) => {
  if (role.isSystem) {
    ElMessage.warning('系統預設角色無法編輯');
    return;
  }
  // 實作編輯角色邏輯
};

const deleteRole = (role) => {
  if (role.isSystem) {
    ElMessage.warning('系統預設角色無法刪除');
    return;
  }
  // 實作刪除角色邏輯
};

const viewRoleUsers = (role) => {
  router.push(`/admin/users?role=${role.key}`);
};

const editUserRoles = (user) => {
  editingUser.value = user;
  editingUserRoles.value = [...user.roles];
  showEditUserRolesDialog.value = true;
};

const viewUserDetail = (user) => {
  router.push(`/admin/users/${user.id}`);
};

const createRole = async () => {
  try {
    // 模擬 API 調用
    const newRole = {
      key: newRoleForm.name.toUpperCase().replace(/\s+/g, '_'),
      name: newRoleForm.name,
      description: newRoleForm.description,
      permissions: newRoleForm.permissions,
      userCount: 0,
      isSystem: false
    };
    
    systemRoles.value.push(newRole);
    showCreateRoleDialog.value = false;
    
    // 重置表單
    Object.assign(newRoleForm, {
      name: '',
      description: '',
      permissions: []
    });
    
    ElMessage.success('角色建立成功');
  } catch (error) {
    ElMessage.error('建立失敗');
  }
};

const saveUserRoles = async () => {
  try {
    // 模擬 API 調用
    editingUser.value.roles = [...editingUserRoles.value];
    showEditUserRolesDialog.value = false;
    ElMessage.success('用戶角色已更新');
  } catch (error) {
    ElMessage.error('更新失敗');
  }
};

const exportPermissions = () => {
  // 實作匯出權限邏輯
  ElMessage.info('匯出功能開發中');
};

// 生命週期
onMounted(() => {
  // 初始化數據
});
</script>

<style scoped>
.user-permissions {
  padding: 24px;
  background-color: #f5f7fa;
  min-height: 100vh;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
}

.page-title {
  font-size: 28px;
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.page-description {
  color: #666;
  margin: 0;
}

.header-actions {
  display: flex;
  gap: 12px;
}

.permissions-overview {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.overview-card {
  background: white;
  padding: 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  gap: 16px;
}

.card-icon {
  width: 60px;
  height: 60px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 24px;
}

.card-content {
  flex: 1;
}

.card-number {
  font-size: 32px;
  font-weight: 700;
  color: #333;
  margin-bottom: 4px;
}

.card-label {
  font-size: 14px;
  color: #666;
}

.permissions-tabs {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.roles-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(400px, 1fr));
  gap: 20px;
  padding: 24px;
}

.role-card {
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  padding: 20px;
  background: #fafafa;
}

.role-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 16px;
}

.role-name {
  font-size: 18px;
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.role-description {
  color: #666;
  font-size: 14px;
  margin: 0;
}

.role-actions {
  display: flex;
  gap: 8px;
}

.delete-btn {
  color: #f56c6c;
}

.permissions-title {
  font-weight: 600;
  color: #333;
  margin-bottom: 8px;
}

.permissions-list {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  margin-bottom: 16px;
}

.permission-tag {
  margin: 2px;
}

.role-users {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-top: 16px;
  border-top: 1px solid #e0e0e0;
}

.users-count {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #666;
  font-size: 14px;
}

.matrix-section {
  padding: 24px;
}

.matrix-controls {
  display: flex;
  gap: 16px;
  margin-bottom: 24px;
}

.permissions-matrix {
  overflow-x: auto;
}

.matrix-table {
  width: 100%;
  border-collapse: collapse;
  background: white;
  border-radius: 8px;
  overflow: hidden;
}

.matrix-table th,
.matrix-table td {
  padding: 12px;
  text-align: left;
  border-bottom: 1px solid #f0f0f0;
}

.matrix-table th {
  background: #f8f9fa;
  font-weight: 600;
  color: #333;
}

.permission-name {
  min-width: 200px;
}

.role-column {
  min-width: 120px;
  text-align: center;
}

.permission-cell {
  text-align: center;
}

.permission-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.permission-title {
  font-weight: 500;
  color: #333;
}

.permission-desc {
  color: #666;
  font-size: 12px;
}

.assignments-section {
  padding: 24px;
}

.assignment-controls {
  display: flex;
  gap: 16px;
  margin-bottom: 24px;
}

.role-tag {
  margin: 2px;
}

.permission-checkboxes {
  max-height: 300px;
  overflow-y: auto;
  border: 1px solid #e0e0e0;
  border-radius: 4px;
  padding: 16px;
}

.category-title {
  color: #333;
  font-weight: 600;
  margin-bottom: 8px;
  margin-top: 16px;
}

.category-title:first-child {
  margin-top: 0;
}

.category-permissions {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 8px;
  margin-bottom: 16px;
}

.user-role-edit {
  padding: 16px 0;
}

.user-info {
  margin-bottom: 24px;
  padding-bottom: 16px;
  border-bottom: 1px solid #f0f0f0;
}

.user-info h4 {
  color: #333;
  margin-bottom: 4px;
}

.user-info p {
  color: #666;
  margin: 0;
}

.role-assignment h5 {
  color: #333;
  margin-bottom: 16px;
}

@media (max-width: 768px) {
  .user-permissions {
    padding: 16px;
  }
  
  .page-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 16px;
  }
  
  .permissions-overview {
    grid-template-columns: 1fr;
  }
  
  .roles-grid {
    grid-template-columns: 1fr;
    padding: 16px;
  }
  
  .matrix-controls,
  .assignment-controls {
    flex-direction: column;
  }
  
  .category-permissions {
    grid-template-columns: 1fr;
  }
}
</style>