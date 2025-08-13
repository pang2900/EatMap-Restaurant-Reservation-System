<template>
  <div class="user-detail">
    <!-- 返回按鈕 -->
    <div class="page-header">
      <el-button @click="goBack" class="back-btn">
        <i class="fas fa-arrow-left me-2"></i>
        返回用戶列表
      </el-button>
      <div class="header-actions">
        <el-button @click="refreshUserData">
          <i class="fas fa-sync-alt me-2"></i>
          刷新
        </el-button>
        <el-button type="primary" @click="showEditDialog = true">
          <i class="fas fa-edit me-2"></i>
          編輯用戶
        </el-button>
      </div>
    </div>

    <!-- 用戶基本資訊 -->
    <div class="user-info-card">
      <div class="user-avatar-section">
        <div class="user-avatar">
          <img 
            v-if="user.avatar" 
            :src="user.avatar" 
            :alt="user.nickname"
            @error="handleAvatarError"
          />
          <i v-else class="fas fa-user default-avatar"></i>
        </div>
        <div class="user-status">
          <el-tag 
            :type="user.status === 'active' ? 'success' : user.status === 'suspended' ? 'danger' : 'warning'"
            size="large"
          >
            {{ getStatusText(user.status) }}
          </el-tag>
        </div>
      </div>

      <div class="user-basic-info">
        <h2 class="user-name">{{ user.nickname || '未設定暱稱' }}</h2>
        <div class="user-meta">
          <div class="meta-item">
            <i class="fas fa-envelope"></i>
            <span>{{ user.email || '未設定' }}</span>
          </div>
          <div class="meta-item">
            <i class="fas fa-phone"></i>
            <span>{{ user.phone || '未設定' }}</span>
          </div>
          <div class="meta-item">
            <i class="fas fa-calendar-alt"></i>
            <span>註冊於 {{ formatDate(user.createdAt) }}</span>
          </div>
          <div class="meta-item">
            <i class="fas fa-clock"></i>
            <span>最後登入 {{ formatDate(user.lastLoginAt) }}</span>
          </div>
        </div>

        <div class="user-roles">
          <span class="roles-label">角色：</span>
          <el-tag 
            v-for="role in user.roles" 
            :key="role"
            :type="getRoleTagType(role)"
            class="role-tag"
          >
            {{ getRoleText(role) }}
          </el-tag>
        </div>
      </div>
    </div>

    <!-- 詳細資訊標籤頁 -->
    <div class="detail-tabs">
      <el-tabs v-model="activeTab" type="card">
        <!-- 個人資料 -->
        <el-tab-pane label="個人資料" name="profile">
          <div class="tab-content">
            <div class="info-grid">
              <div class="info-item">
                <label>用戶 ID</label>
                <span>{{ user.id }}</span>
              </div>
              <div class="info-item">
                <label>暱稱</label>
                <span>{{ user.nickname || '未設定' }}</span>
              </div>
              <div class="info-item">
                <label>真實姓名</label>
                <span>{{ user.realName || '未設定' }}</span>
              </div>
              <div class="info-item">
                <label>性別</label>
                <span>{{ getGenderText(user.gender) }}</span>
              </div>
              <div class="info-item">
                <label>生日</label>
                <span>{{ formatDate(user.birthDate) || '未設定' }}</span>
              </div>
              <div class="info-item">
                <label>地址</label>
                <span>{{ user.address || '未設定' }}</span>
              </div>
              <div class="info-item">
                <label>會員等級</label>
                <span>{{ user.memberLevel || 'Bronze' }}</span>
              </div>
              <div class="info-item">
                <label>積分</label>
                <span>{{ user.points || 0 }} 點</span>
              </div>
            </div>
          </div>
        </el-tab-pane>

        <!-- 預約記錄 -->
        <el-tab-pane label="預約記錄" name="reservations">
          <div class="tab-content">
            <div class="reservations-stats">
              <div class="stat-item">
                <div class="stat-number">{{ reservationStats.total }}</div>
                <div class="stat-label">總預約數</div>
              </div>
              <div class="stat-item">
                <div class="stat-number">{{ reservationStats.completed }}</div>
                <div class="stat-label">已完成</div>
              </div>
              <div class="stat-item">
                <div class="stat-number">{{ reservationStats.cancelled }}</div>
                <div class="stat-label">已取消</div>
              </div>
              <div class="stat-item">
                <div class="stat-number">{{ reservationStats.noShow }}</div>
                <div class="stat-label">未到場</div>
              </div>
            </div>

            <div class="reservations-table">
              <el-table :data="userReservations" style="width: 100%">
                <el-table-column prop="id" label="預約編號" width="120" />
                <el-table-column prop="restaurantName" label="餐廳" />
                <el-table-column prop="reservationTime" label="預約時間" width="180">
                  <template #default="scope">
                    {{ formatDateTime(scope.row.reservationTime) }}
                  </template>
                </el-table-column>
                <el-table-column prop="partySize" label="人數" width="80" />
                <el-table-column prop="status" label="狀態" width="100">
                  <template #default="scope">
                    <el-tag :type="getReservationStatusType(scope.row.status)">
                      {{ getReservationStatusText(scope.row.status) }}
                    </el-tag>
                  </template>
                </el-table-column>
                <el-table-column label="操作" width="120">
                  <template #default="scope">
                    <el-button 
                      type="text" 
                      size="small"
                      @click="viewReservation(scope.row)"
                    >
                      查看
                    </el-button>
                  </template>
                </el-table-column>
              </el-table>
            </div>
          </div>
        </el-tab-pane>

        <!-- 活動日誌 -->
        <el-tab-pane label="活動日誌" name="logs">
          <div class="tab-content">
            <div class="activity-timeline">
              <div 
                v-for="log in activityLogs" 
                :key="log.id"
                class="timeline-item"
              >
                <div class="timeline-marker" :class="log.type">
                  <i :class="getLogIcon(log.type)"></i>
                </div>
                <div class="timeline-content">
                  <div class="timeline-time">{{ formatDateTime(log.timestamp) }}</div>
                  <div class="timeline-title">{{ log.action }}</div>
                  <div class="timeline-description">{{ log.description }}</div>
                  <div class="timeline-meta">
                    <span>IP: {{ log.ipAddress }}</span>
                    <span>設備: {{ log.userAgent }}</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </el-tab-pane>

        <!-- 權限設定 -->
        <el-tab-pane label="權限設定" name="permissions">
          <div class="tab-content">
            <div class="permissions-section">
              <h4>角色管理</h4>
              <div class="role-management">
                <div class="current-roles">
                  <span class="section-label">當前角色：</span>
                  <el-tag 
                    v-for="role in user.roles" 
                    :key="role"
                    :type="getRoleTagType(role)"
                    closable
                    @close="removeRole(role)"
                    class="role-tag"
                  >
                    {{ getRoleText(role) }}
                  </el-tag>
                </div>
                
                <div class="add-role">
                  <span class="section-label">添加角色：</span>
                  <el-select 
                    v-model="selectedRole" 
                    placeholder="選擇角色"
                    style="width: 200px"
                  >
                    <el-option 
                      v-for="role in availableRoles"
                      :key="role.value"
                      :label="role.label"
                      :value="role.value"
                    />
                  </el-select>
                  <el-button 
                    type="primary" 
                    @click="addRole"
                    :disabled="!selectedRole"
                  >
                    添加
                  </el-button>
                </div>
              </div>

              <h4>特殊權限</h4>
              <div class="special-permissions">
                <el-checkbox-group v-model="user.permissions">
                  <el-checkbox label="can_manage_all_restaurants">管理所有餐廳</el-checkbox>
                  <el-checkbox label="can_view_financial_reports">查看財務報表</el-checkbox>
                  <el-checkbox label="can_manage_system_settings">管理系統設定</el-checkbox>
                  <el-checkbox label="can_export_user_data">匯出用戶資料</el-checkbox>
                </el-checkbox-group>
              </div>

              <div class="permission-actions">
                <el-button type="primary" @click="savePermissions">
                  儲存權限設定
                </el-button>
              </div>
            </div>
          </div>
        </el-tab-pane>
      </el-tabs>
    </div>

    <!-- 編輯用戶對話框 -->
    <el-dialog
      v-model="showEditDialog"
      title="編輯用戶資料"
      width="600px"
    >
      <el-form :model="editForm" :rules="editRules" ref="editFormRef" label-width="100px">
        <el-form-item label="暱稱" prop="nickname">
          <el-input v-model="editForm.nickname" />
        </el-form-item>
        <el-form-item label="電子郵件" prop="email">
          <el-input v-model="editForm.email" />
        </el-form-item>
        <el-form-item label="手機號碼" prop="phone">
          <el-input v-model="editForm.phone" />
        </el-form-item>
        <el-form-item label="狀態" prop="status">
          <el-select v-model="editForm.status">
            <el-option label="正常" value="active" />
            <el-option label="停用" value="suspended" />
            <el-option label="待驗證" value="pending" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showEditDialog = false">取消</el-button>
        <el-button type="primary" @click="saveUserEdit">儲存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { ElButton, ElTag, ElTabs, ElTabPane, ElTable, ElTableColumn, ElDialog, ElForm, ElFormItem, ElInput, ElSelect, ElOption, ElCheckbox, ElCheckboxGroup, ElMessage } from 'element-plus';
import { ROLES } from '@/utils/permissions';

const route = useRoute();
const router = useRouter();

// 響應式資料
const activeTab = ref('profile');
const showEditDialog = ref(false);
const selectedRole = ref('');

const user = ref({
  id: route.params.id,
  nickname: '張小明',
  email: 'zhang@example.com',
  phone: '0912345678',
  status: 'active',
  roles: ['MEMBER'],
  permissions: [],
  createdAt: new Date('2024-01-15'),
  lastLoginAt: new Date('2024-12-20'),
  avatar: null,
  realName: '張小明',
  gender: 'male',
  birthDate: new Date('1990-05-15'),
  address: '台北市信義區',
  memberLevel: 'Gold',
  points: 1250
});

const editForm = reactive({
  nickname: '',
  email: '',
  phone: '',
  status: ''
});

const editRules = {
  nickname: [
    { required: true, message: '請輸入暱稱', trigger: 'blur' }
  ],
  email: [
    { required: true, message: '請輸入電子郵件', trigger: 'blur' },
    { type: 'email', message: '請輸入有效的電子郵件', trigger: 'blur' }
  ],
  phone: [
    { required: true, message: '請輸入手機號碼', trigger: 'blur' }
  ]
};

const reservationStats = ref({
  total: 45,
  completed: 38,
  cancelled: 5,
  noShow: 2
});

const userReservations = ref([
  {
    id: 'R001',
    restaurantName: '台北101美食廣場',
    reservationTime: new Date('2024-12-25 19:00'),
    partySize: 4,
    status: 'confirmed'
  },
  {
    id: 'R002',
    restaurantName: '鼎泰豐',
    reservationTime: new Date('2024-12-20 12:30'),
    partySize: 2,
    status: 'completed'
  }
]);

const activityLogs = ref([
  {
    id: 1,
    type: 'login',
    action: '用戶登入',
    description: '從網頁端登入系統',
    timestamp: new Date('2024-12-20 14:30'),
    ipAddress: '127.0.0.1',
    userAgent: 'Chrome 120.0'
  },
  {
    id: 2,
    type: 'reservation',
    action: '建立預約',
    description: '預約台北101美食廣場，4人，2024-12-25 19:00',
    timestamp: new Date('2024-12-20 14:25'),
    ipAddress: '127.0.0.1',
    userAgent: 'Chrome 120.0'
  }
]);

const availableRoles = [
  { label: '會員', value: 'MEMBER' },
  { label: '餐廳管理者', value: 'RESTAURANT_ADMIN' },
  { label: '系統管理員', value: 'ADMIN' }
];

// 方法
const goBack = () => {
  router.push('/admin/users');
};

const refreshUserData = async () => {
  try {
    // 模擬 API 調用
    ElMessage.success('用戶資料已更新');
  } catch (error) {
    ElMessage.error('更新失敗');
  }
};

const handleAvatarError = (event) => {
  event.target.style.display = 'none';
};

const getStatusText = (status) => {
  const statusMap = {
    active: '正常',
    suspended: '停用',
    pending: '待驗證'
  };
  return statusMap[status] || status;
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

const getGenderText = (gender) => {
  const genderMap = {
    male: '男',
    female: '女',
    other: '其他'
  };
  return genderMap[gender] || '未設定';
};

const formatDate = (date) => {
  if (!date) return '未設定';
  return new Date(date).toLocaleDateString('zh-TW');
};

const formatDateTime = (date) => {
  if (!date) return '未設定';
  return new Date(date).toLocaleString('zh-TW');
};

const getReservationStatusType = (status) => {
  const typeMap = {
    confirmed: 'success',
    completed: 'info',
    cancelled: 'danger',
    no_show: 'warning'
  };
  return typeMap[status] || 'info';
};

const getReservationStatusText = (status) => {
  const textMap = {
    confirmed: '已確認',
    completed: '已完成',
    cancelled: '已取消',
    no_show: '未到場'
  };
  return textMap[status] || status;
};

const getLogIcon = (type) => {
  const iconMap = {
    login: 'fas fa-sign-in-alt',
    logout: 'fas fa-sign-out-alt',
    reservation: 'fas fa-calendar-plus',
    profile: 'fas fa-user-edit',
    system: 'fas fa-cog'
  };
  return iconMap[type] || 'fas fa-info-circle';
};

const viewReservation = (reservation) => {
  router.push(`/admin/reservations/${reservation.id}`);
};

const removeRole = async (role) => {
  try {
    user.value.roles = user.value.roles.filter(r => r !== role);
    ElMessage.success('角色已移除');
  } catch (error) {
    ElMessage.error('移除失敗');
  }
};

const addRole = async () => {
  if (!selectedRole.value || user.value.roles.includes(selectedRole.value)) {
    return;
  }
  
  try {
    user.value.roles.push(selectedRole.value);
    selectedRole.value = '';
    ElMessage.success('角色已添加');
  } catch (error) {
    ElMessage.error('添加失敗');
  }
};

const savePermissions = async () => {
  try {
    // 模擬 API 調用
    ElMessage.success('權限設定已儲存');
  } catch (error) {
    ElMessage.error('儲存失敗');
  }
};

const saveUserEdit = async () => {
  try {
    // 模擬 API 調用
    Object.assign(user.value, editForm);
    showEditDialog.value = false;
    ElMessage.success('用戶資料已更新');
  } catch (error) {
    ElMessage.error('更新失敗');
  }
};

// 生命週期
onMounted(() => {
  // 初始化編輯表單
  Object.assign(editForm, {
    nickname: user.value.nickname,
    email: user.value.email,
    phone: user.value.phone,
    status: user.value.status
  });
});
</script>

<style scoped>
.user-detail {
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

.back-btn {
  color: #666;
}

.header-actions {
  display: flex;
  gap: 12px;
}

.user-info-card {
  background: white;
  border-radius: 12px;
  padding: 32px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
  display: flex;
  gap: 32px;
}

.user-avatar-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
}

.user-avatar {
  width: 120px;
  height: 120px;
  border-radius: 50%;
  overflow: hidden;
  background: #f0f0f0;
  display: flex;
  align-items: center;
  justify-content: center;
}

.user-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.default-avatar {
  font-size: 48px;
  color: #ccc;
}

.user-basic-info {
  flex: 1;
}

.user-name {
  font-size: 28px;
  font-weight: 600;
  color: #333;
  margin-bottom: 16px;
}

.user-meta {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 12px;
  margin-bottom: 20px;
}

.meta-item {
  display: flex;
  align-items: center;
  gap: 8px;
  color: #666;
}

.meta-item i {
  width: 16px;
  color: #409EFF;
}

.user-roles {
  display: flex;
  align-items: center;
  gap: 8px;
  flex-wrap: wrap;
}

.roles-label {
  font-weight: 600;
  color: #333;
}

.role-tag {
  margin: 2px;
}

.detail-tabs {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
}

.tab-content {
  padding: 24px;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 20px;
}

.info-item {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.info-item label {
  font-weight: 600;
  color: #666;
  font-size: 14px;
}

.info-item span {
  color: #333;
  font-size: 16px;
}

.reservations-stats {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.stat-item {
  text-align: center;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.stat-number {
  font-size: 32px;
  font-weight: 700;
  color: #409EFF;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 14px;
  color: #666;
}

.activity-timeline {
  position: relative;
}

.timeline-item {
  display: flex;
  gap: 16px;
  margin-bottom: 24px;
  position: relative;
}

.timeline-item:not(:last-child)::after {
  content: '';
  position: absolute;
  left: 20px;
  top: 40px;
  bottom: -24px;
  width: 2px;
  background: #e0e0e0;
}

.timeline-marker {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  flex-shrink: 0;
}

.timeline-marker.login {
  background: #67C23A;
}

.timeline-marker.reservation {
  background: #409EFF;
}

.timeline-marker.profile {
  background: #E6A23C;
}

.timeline-content {
  flex: 1;
}

.timeline-time {
  font-size: 12px;
  color: #999;
  margin-bottom: 4px;
}

.timeline-title {
  font-weight: 600;
  color: #333;
  margin-bottom: 4px;
}

.timeline-description {
  color: #666;
  margin-bottom: 8px;
}

.timeline-meta {
  font-size: 12px;
  color: #999;
  display: flex;
  gap: 16px;
}

.permissions-section h4 {
  color: #333;
  margin-bottom: 16px;
  font-size: 18px;
}

.role-management {
  margin-bottom: 32px;
}

.current-roles,
.add-role {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
}

.section-label {
  font-weight: 600;
  color: #666;
  min-width: 80px;
}

.special-permissions {
  margin-bottom: 24px;
}

.permission-actions {
  padding-top: 16px;
  border-top: 1px solid #f0f0f0;
}

@media (max-width: 768px) {
  .user-detail {
    padding: 16px;
  }
  
  .user-info-card {
    flex-direction: column;
    text-align: center;
    padding: 24px;
  }
  
  .user-meta {
    grid-template-columns: 1fr;
  }
  
  .info-grid {
    grid-template-columns: 1fr;
  }
  
  .reservations-stats {
    grid-template-columns: repeat(2, 1fr);
  }
}
</style>