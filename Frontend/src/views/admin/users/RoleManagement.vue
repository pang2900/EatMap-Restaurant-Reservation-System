<template>
  <div class="role-management">
    <div class="page-header">
      <h2>角色權限管理</h2>
      <div class="header-actions">
        <el-button type="primary" @click="showCreateRoleDialog">
          <i class="fas fa-plus"></i>
          新增角色
        </el-button>
        <el-button @click="refreshData">
          <i class="fas fa-sync-alt"></i>
          重新整理
        </el-button>
      </div>
    </div>

    <!-- 功能選項卡 -->
    <el-tabs v-model="activeTab" @tab-change="handleTabChange">
      <!-- 角色列表 -->
      <el-tab-pane label="角色管理" name="roles">
        <div class="tab-content">
          <div class="filter-bar">
            <el-select v-model="statusFilter" placeholder="篩選狀態" style="width: 150px">
              <el-option label="全部" value=""></el-option>
              <el-option label="啟用" value="Active"></el-option>
              <el-option label="停用" value="Inactive"></el-option>
            </el-select>
            <el-switch
              v-model="includeInactive"
              active-text="包含停用角色"
              style="margin-left: 20px"
            />
          </div>

          <el-table :data="roles" v-loading="loading" style="width: 100%">
            <el-table-column prop="roleId" label="ID" width="80"></el-table-column>
            <el-table-column prop="roleName" label="角色名稱" width="150"></el-table-column>
            <el-table-column prop="roleCode" label="RoleCode" width="120"></el-table-column>
            <el-table-column prop="level" label="等級" width="80">
              <template #default="{ row }">
                <el-tag :type="getLevelTagType(row.level)">{{ row.level }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="狀態" width="100">
              <template #default="{ row }">
                <el-tag :type="row.status === 'Active' ? 'success' : 'danger'">
                  {{ row.status === 'Active' ? '啟用' : '停用' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="description" label="描述" show-overflow-tooltip></el-table-column>
            <el-table-column label="會員數量" width="100">
              <template #default="{ row }">
                <span>{{ getMemberCount(row.roleId) }}</span>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="300">
              <template #default="{ row }">
                <el-button size="small" @click="viewRoleDetail(row)">
                  詳情
                </el-button>
                <el-button size="small" type="primary" @click="editRole(row)">
                  編輯
                </el-button>
                <el-button size="small" type="warning" @click="managePermissions(row)">
                  權限
                </el-button>
                <el-button 
                  size="small" 
                  :type="row.status === 'Active' ? 'danger' : 'success'"
                  @click="toggleRoleStatus(row)"
                >
                  {{ row.status === 'Active' ? '停用' : '啟用' }}
                </el-button>
                <el-dropdown @command="(command) => handleRoleAction(command, row)">
                  <el-button size="small">
                    更多<i class="el-icon-arrow-down el-icon--right"></i>
                  </el-button>
                  <template #dropdown>
                    <el-dropdown-menu>
                      <el-dropdown-item command="copy">複製角色</el-dropdown-item>
                      <el-dropdown-item command="assign">批量分配</el-dropdown-item>
                      <el-dropdown-item command="delete" divided>刪除角色</el-dropdown-item>
                    </el-dropdown-menu>
                  </template>
                </el-dropdown>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </el-tab-pane>

      <!-- 角色層級 -->
      <el-tab-pane label="角色層級" name="hierarchy">
        <div class="tab-content">
          <div class="hierarchy-container">
            <div v-for="levelGroup in roleHierarchy" :key="levelGroup.level" class="level-group">
              <h3>等級 {{ levelGroup.level }}</h3>
              <div class="role-cards">
                <div v-for="role in levelGroup.roles" :key="role.roleId" class="role-card">
                  <div class="role-header">
                    <h4>{{ role.roleName }}</h4>
                    <el-tag :type="(role.Status || role.status) === 'Active' ? 'success' : 'danger'" size="small">
                      {{ (role.Status || role.status) === 'Active' ? '啟用' : '停用' }}
                    </el-tag>
                  </div>
                  <p class="role-description">{{ role.description }}</p>
                  <div class="role-stats">
                    <span>會員數量: {{ role.memberCount }}</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </el-tab-pane>

      <!-- 角色統計 -->
      <el-tab-pane label="使用統計" name="statistics">
        <div class="tab-content">
          <div class="stats-cards">
            <div class="stat-card">
              <h3>{{ roleStatistics.summary?.totalRoles || 0 }}</h3>
              <p>總角色數</p>
            </div>
            <div class="stat-card">
              <h3>{{ roleStatistics.summary?.activeRoles || 0 }}</h3>
              <p>啟用角色</p>
            </div>
            <div class="stat-card">
              <h3>{{ roleStatistics.summary?.totalAssignments || 0 }}</h3>
              <p>總分配數</p>
            </div>
          </div>

          <div class="charts-container">
            <div class="chart-section">
              <h4>角色使用排行</h4>
              <el-table :data="roleStatistics.roleUsage" style="width: 100%">
                <el-table-column prop="roleName" label="角色名稱"></el-table-column>
                <el-table-column prop="level" label="等級" width="80"></el-table-column>
                <el-table-column prop="memberCount" label="當前會員數" width="120"></el-table-column>
                <el-table-column prop="totalAssigned" label="總分配數" width="120"></el-table-column>
              </el-table>
            </div>
          </div>
        </div>
      </el-tab-pane>
    </el-tabs>

    <!-- 創建/編輯角色對話框 -->
    <el-dialog v-model="roleDialogVisible" :title="isEditMode ? '編輯角色' : '新增角色'" width="600px">
      <el-form :model="roleForm" :rules="roleRules" ref="roleFormRef" label-width="100px">
        <el-form-item label="角色名稱" prop="roleName">
          <el-input v-model="roleForm.roleName" placeholder="請輸入角色名稱"></el-input>
        </el-form-item>
        <el-form-item label="RoleCode" prop="roleCode">
          <el-input v-model="roleForm.roleCode" placeholder="請輸入角色代碼"></el-input>
        </el-form-item>
        <el-form-item label="等級" prop="level">
          <el-input-number v-model="roleForm.level" :min="1" :max="10"></el-input-number>
        </el-form-item>
        <el-form-item label="描述">
          <el-input
            v-model="roleForm.description"
            type="textarea"
            :rows="3"
            placeholder="請輸入角色描述"
          ></el-input>
        </el-form-item>
        <el-form-item label="狀態">
          <el-switch
            v-model="roleForm.isActive"
            active-text="啟用"
            inactive-text="停用"
          ></el-switch>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="roleDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="saveRole" :loading="saving">
          {{ isEditMode ? '更新' : '創建' }}
        </el-button>
      </template>
    </el-dialog>

    <!-- 權限管理對話框 -->
    <el-dialog v-model="permissionDialogVisible" title="權限管理" width="800px">
      <div class="permission-management">
        <div class="role-info">
          <h4>{{ currentRole?.roleName }} (等級: {{ currentRole?.level }})</h4>
          <p>{{ currentRole?.description }}</p>
        </div>
        
        <el-tabs v-model="permissionTab">
          <el-tab-pane label="當前權限" name="current">
            <div class="permission-section">
              <h5>直接權限</h5>
              <el-tag
                v-for="permission in rolePermissions.currentPermissions"
                :key="permission"
                closable
                @close="removePermission(permission)"
                style="margin: 5px"
              >
                {{ permission }}
              </el-tag>
            </div>
            
            <div class="permission-section" v-if="rolePermissions.inheritedPermissions?.length">
              <h5>繼承權限</h5>
              <el-tag
                v-for="permission in rolePermissions.inheritedPermissions"
                :key="permission"
                type="info"
                style="margin: 5px"
              >
                {{ permission }} (繼承)
              </el-tag>
            </div>
          </el-tab-pane>
          
          <el-tab-pane label="添加權限" name="add">
            <div class="add-permission-section">
              <div v-for="category in availablePermissions" :key="category.category" class="permission-category">
                <h5>{{ category.category }}</h5>
                <el-checkbox-group v-model="selectedPermissions">
                  <el-checkbox
                    v-for="permission in category.permissions"
                    :key="permission"
                    :label="permission"
                    :disabled="rolePermissions.allPermissions?.includes(permission)"
                  >
                    {{ permission }}
                  </el-checkbox>
                </el-checkbox-group>
              </div>
            </div>
          </el-tab-pane>
        </el-tabs>
      </div>
      <template #footer>
        <el-button @click="permissionDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="savePermissions" :loading="saving">
          保存權限
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import api from '@/api/api';

// 響應式資料
const activeTab = ref('roles');
const loading = ref(false);
const saving = ref(false);
const statusFilter = ref('');
const includeInactive = ref(false);

const roles = ref([]);
const roleHierarchy = ref([]);
const roleStatistics = ref({});
const availablePermissions = ref([]);
const rolePermissions = ref({});
const currentRole = ref(null);

// 對話框狀態
const roleDialogVisible = ref(false);
const permissionDialogVisible = ref(false);
const isEditMode = ref(false);
const permissionTab = ref('current');
const selectedPermissions = ref([]);

// 表單資料
const roleForm = reactive({
  roleName: '',
  roleCode: '',
  level: 1,
  description: '',
  isActive: true
});

const roleRules = {
  roleName: [
    { required: true, message: '請輸入角色名稱', trigger: 'blur' }
  ],
  roleCode: [
    { required: true, message: '請輸入RoleCode', trigger: 'blur' }
  ],
  level: [
    { required: true, message: '請選擇等級', trigger: 'change' }
  ]
};

// 方法
const refreshData = async () => {
  if (activeTab.value === 'roles') {
    await fetchRoles();
  } else if (activeTab.value === 'hierarchy') {
    await fetchRoleHierarchy();
  } else if (activeTab.value === 'statistics') {
    await fetchRoleStatistics();
  }
};

const handleTabChange = (tabName) => {
  if (tabName === 'hierarchy') {
    fetchRoleHierarchy();
  } else if (tabName === 'statistics') {
    fetchRoleStatistics();
  } else {
    fetchRoles();
  }
};

const fetchRoles = async () => {
  loading.value = true;
  try {
    const response = await api.get('/admin/roles', {
      params: {
        status: statusFilter.value,
        includeInactive: includeInactive.value
      }
    });
    
    if (response.data && response.data.success) {
      roles.value = response.data.data || [];
    } else {
      roles.value = [];
    }
  } catch (error) {
    console.error('獲取角色列表失敗:', error);
    ElMessage.error(`獲取角色列表失敗: ${error.response?.data?.message || error.message}`);
    roles.value = [];
  } finally {
    loading.value = false;
  }
};

const fetchRoleHierarchy = async () => {
  loading.value = true;
  try {
    const response = await api.get('/admin/roles/hierarchy');
    
    if (response.data.success) {
      roleHierarchy.value = response.data.data || [];
    }
  } catch (error) {
    console.error('獲取角色層級失敗:', error);
    ElMessage.error('獲取角色層級失敗');
  } finally {
    loading.value = false;
  }
};

const fetchRoleStatistics = async () => {
  loading.value = true;
  try {
    const response = await api.get('/admin/roles/statistics');
    
    if (response.data.success) {
      roleStatistics.value = response.data.data || {};
    }
  } catch (error) {
    console.error('獲取角色統計失敗:', error);
    ElMessage.error('獲取角色統計失敗');
  } finally {
    loading.value = false;
  }
};

const fetchAvailablePermissions = async () => {
  try {
    const response = await api.get('/admin/roles/available-permissions');
    
    if (response.data && response.data.success) {
      availablePermissions.value = response.data.data || [];
    } else {
      // 如果 API 不存在，使用默認權限
      availablePermissions.value = [
        { category: "會員管理", permissions: ["member.view", "member.create", "member.edit", "member.delete", "member.ban"] },
        { category: "餐廳管理", permissions: ["restaurant.view", "restaurant.create", "restaurant.edit", "restaurant.delete", "restaurant.approve"] },
        { category: "預約管理", permissions: ["reservation.view", "reservation.create", "reservation.edit", "reservation.cancel", "reservation.confirm"] },
        { category: "評論管理", permissions: ["comment.view", "comment.edit", "comment.delete", "comment.moderate"] },
        { category: "通知管理", permissions: ["notification.view", "notification.send", "notification.template"] },
        { category: "報表分析", permissions: ["report.view", "report.export", "analytics.view"] },
        { category: "系統管理", permissions: ["system.settings", "system.logs", "system.backup", "role.manage"] }
      ];
    }
  } catch (error) {
    console.error('獲取可用權限失敗:', error);
    // 使用默認權限作為後備
    availablePermissions.value = [
      { category: "會員管理", permissions: ["member.view", "member.create", "member.edit", "member.delete", "member.ban"] },
      { category: "餐廳管理", permissions: ["restaurant.view", "restaurant.create", "restaurant.edit", "restaurant.delete", "restaurant.approve"] },
      { category: "預約管理", permissions: ["reservation.view", "reservation.create", "reservation.edit", "reservation.cancel", "reservation.confirm"] },
      { category: "評論管理", permissions: ["comment.view", "comment.edit", "comment.delete", "comment.moderate"] },
      { category: "通知管理", permissions: ["notification.view", "notification.send", "notification.template"] },
      { category: "報表分析", permissions: ["report.view", "report.export", "analytics.view"] },
      { category: "系統管理", permissions: ["system.settings", "system.logs", "system.backup", "role.manage"] }
    ];
  }
};

const showCreateRoleDialog = () => {
  isEditMode.value = false;
  Object.assign(roleForm, {
    roleName: '',
    roleCode: '',
    level: 1,
    description: '',
    isActive: true
  });
  roleDialogVisible.value = true;
};

const editRole = (role) => {
  isEditMode.value = true;
  Object.assign(roleForm, {
    roleId: role.roleId,
    roleName: role.roleName,
    roleCode: role.roleCode,
    level: role.level,
    description: role.description,
    isActive: role.status === 'Active'
  });
  roleDialogVisible.value = true;
};

const saveRole = async () => {
  saving.value = true;
  try {
    const data = {
      roleName: roleForm.roleName,
      roleCode: roleForm.roleCode,
      permissions: roleForm.roleCode, // Use roleCode as permissions for now
      level: roleForm.level,
      description: roleForm.description,
      status: roleForm.isActive ? 'Active' : 'Inactive'
    };

    let response;
    if (isEditMode.value) {
      response = await api.put(`/admin/roles/${roleForm.roleId}`, data);
    } else {
      response = await api.post('/admin/roles', data);
    }
    
    if (response.data.success) {
      ElMessage.success(isEditMode.value ? '角色更新成功' : '角色創建成功');
      roleDialogVisible.value = false;
      await fetchRoles();
    }
  } catch (error) {
    console.error('保存角色失敗:', error);
    ElMessage.error('保存角色失敗');
  } finally {
    saving.value = false;
  }
};

const toggleRoleStatus = async (role) => {
  try {
    const response = await api.put(`/admin/roles/${role.roleId}/toggle-status`);
    
    if (response.data.success) {
      ElMessage.success(response.data.message);
      await fetchRoles();
    }
  } catch (error) {
    console.error('切換角色狀態失敗:', error);
    ElMessage.error('切換角色狀態失敗');
  }
};

const managePermissions = async (role) => {
  currentRole.value = role;
  
  try {
    const response = await api.get(`/admin/roles/${role.roleId}/permissions`);
    
    if (response.data.success) {
      rolePermissions.value = response.data.data || {};
      selectedPermissions.value = [...(rolePermissions.value.currentPermissions || [])];
      permissionDialogVisible.value = true;
    }
  } catch (error) {
    console.error('獲取角色權限失敗:', error);
    ElMessage.error('獲取角色權限失敗');
  }
};

const removePermission = (permission) => {
  const index = selectedPermissions.value.indexOf(permission);
  if (index > -1) {
    selectedPermissions.value.splice(index, 1);
  }
};

const savePermissions = async () => {
  saving.value = true;
  try {
    const response = await api.put(`/admin/roles/${currentRole.value.roleId}/permissions`, {
      permissions: selectedPermissions.value
    });
    
    if (response.data.success) {
      ElMessage.success('權限更新成功');
      permissionDialogVisible.value = false;
      await fetchRoles();
    }
  } catch (error) {
    console.error('更新權限失敗:', error);
    ElMessage.error('更新權限失敗');
  } finally {
    saving.value = false;
  }
};

const handleRoleAction = async (command, role) => {
  switch (command) {
    case 'copy':
      // 複製角色邏輯
      break;
    case 'assign':
      // 批量分配邏輯
      break;
    case 'delete':
      await deleteRole(role);
      break;
  }
};

const deleteRole = async (role) => {
  try {
    await ElMessageBox.confirm(
      `確定要刪除角色 "${role.roleName}" 嗎？此操作不可恢復。`,
      '確認刪除',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    );
    
    const response = await api.delete(`/admin/roles/${role.roleId}`);
    
    if (response.data.success) {
      ElMessage.success('角色刪除成功');
      await fetchRoles();
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('刪除角色失敗:', error);
      ElMessage.error('刪除角色失敗');
    }
  }
};

// 輔助方法
const getLevelTagType = (level) => {
  if (level >= 8) return 'danger';
  if (level >= 5) return 'warning';
  if (level >= 3) return 'primary';
  return 'success';
};

const getMemberCount = (roleId) => {
  const usage = roleStatistics.value.roleUsage?.find(r => r.roleId === roleId);
  return usage?.memberCount || 0;
};

// 生命週期
onMounted(() => {
  fetchRoles();
  fetchAvailablePermissions();
});
</script>

<style scoped>
.role-management {
  padding: 20px;
}

.page-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.page-header h2 {
  margin: 0;
  color: #2c3e50;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.tab-content {
  padding: 20px 0;
}

.filter-bar {
  margin-bottom: 20px;
  display: flex;
  align-items: center;
}

.hierarchy-container {
  max-height: 600px;
  overflow-y: auto;
}

.level-group {
  margin-bottom: 30px;
}

.level-group h3 {
  color: #2c3e50;
  border-bottom: 2px solid #3498db;
  padding-bottom: 10px;
}

.role-cards {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
  margin-top: 20px;
}

.role-card {
  border: 1px solid #e9ecef;
  border-radius: 8px;
  padding: 20px;
  background: white;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.role-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}

.role-header h4 {
  margin: 0;
  color: #2c3e50;
}

.role-description {
  color: #6c757d;
  margin-bottom: 15px;
}

.role-stats {
  font-size: 14px;
  color: #495057;
}

.stats-cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
  margin-bottom: 30px;
}

.stat-card {
  background: white;
  padding: 20px;
  border-radius: 8px;
  text-align: center;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.stat-card h3 {
  margin: 0 0 10px 0;
  font-size: 2em;
  color: #3498db;
}

.stat-card p {
  margin: 0;
  color: #6c757d;
}

.charts-container {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.chart-section h4 {
  margin-bottom: 20px;
  color: #2c3e50;
}

.permission-management {
  max-height: 500px;
  overflow-y: auto;
}

.role-info {
  margin-bottom: 20px;
  padding: 15px;
  background: #f8f9fa;
  border-radius: 5px;
}

.role-info h4 {
  margin: 0 0 5px 0;
  color: #2c3e50;
}

.role-info p {
  margin: 0;
  color: #6c757d;
}

.permission-section {
  margin-bottom: 20px;
}

.permission-section h5 {
  margin-bottom: 10px;
  color: #495057;
}

.permission-category {
  margin-bottom: 20px;
}

.permission-category h5 {
  margin-bottom: 10px;
  color: #2c3e50;
  border-bottom: 1px solid #dee2e6;
  padding-bottom: 5px;
}

.add-permission-section {
  max-height: 300px;
  overflow-y: auto;
}

@media (max-width: 768px) {
  .role-management {
    padding: 10px;
  }
  
  .page-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 10px;
  }
  
  .role-cards {
    grid-template-columns: 1fr;
  }
  
  .stats-cards {
    grid-template-columns: 1fr;
  }
}
</style>