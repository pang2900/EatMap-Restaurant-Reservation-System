<template>
  <div class="unified-user-management">
    <!-- 頁面標題和操作 -->
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">用戶管理</h1>
        <p class="page-description">統一管理系統中的所有用戶帳戶</p>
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
        <el-button @click="refreshData">
          <i class="fas fa-sync-alt me-2"></i>
          重新整理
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
        <div class="stat-icon temp">
          <i class="fas fa-user-clock"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ userStats.tempMembers }}</div>
          <div class="stat-label">臨時會員</div>
        </div>
      </div>
    </div>

    <!-- 功能選項卡 -->
    <div class="tabs-container">
      <el-tabs v-model="activeTab" @tab-change="handleTabChange">
        <!-- 用戶列表 -->
        <el-tab-pane label="用戶列表" name="users">
          <div class="tab-content">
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
                    <el-option label="活躍" value="1"></el-option>
                    <el-option label="停用" value="2"></el-option>
                    <el-option label="封鎖" value="3"></el-option>
                  </el-select>
                </div>
                
                <div class="filter-group">
                  <el-select v-model="typeFilter" placeholder="類型篩選" @change="handleFilter">
                    <el-option label="全部類型" value=""></el-option>
                    <el-option label="正式會員" value="false"></el-option>
                    <el-option label="臨時會員" value="true"></el-option>
                  </el-select>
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
                
                <el-table-column label="用戶資訊" min-width="180">
                  <template #default="{ row }">
                    <div class="user-info">
                      <el-avatar :size="40" class="user-avatar">
                        <img v-if="row.avatar" :src="row.avatar" :alt="row.nickname" />
                        <i v-else class="fas fa-user"></i>
                      </el-avatar>
                      <div class="user-details">
                        <div class="user-name">{{ row.nickname }}</div>
                        <div class="user-email">{{ row.email }}</div>
                        <div class="user-level" v-if="row.level">
                          <el-tag size="small" :type="getLevelTagType(row.level)">
                            Lv.{{ row.level }}
                          </el-tag>
                        </div>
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
                    <el-tag :type="getStatusTagType(row.statusId)" size="small">
                      {{ getStatusText(row.statusId) }}
                    </el-tag>
                  </template>
                </el-table-column>

                <el-table-column label="類型" width="80">
                  <template #default="{ row }">
                    <el-tag :type="row.isTemp ? 'warning' : 'success'" size="small">
                      {{ row.isTemp ? '臨時' : '正式' }}
                    </el-tag>
                  </template>
                </el-table-column>
                
                <el-table-column label="電話" width="130">
                  <template #default="{ row }">
                    {{ row.phone || '-' }}
                  </template>
                </el-table-column>
                
                <el-table-column label="註冊時間" width="120">
                  <template #default="{ row }">
                    {{ formatDate(row.registerDate || row.createdAt) }}
                  </template>
                </el-table-column>
                
                <el-table-column label="最後登入" width="120">
                  <template #default="{ row }">
                    {{ formatDate(row.lastLoginDate || row.lastLoginAt) }}
                  </template>
                </el-table-column>
                
                <el-table-column label="操作" width="280" fixed="right">
                  <template #default="{ row }">
                    <div class="action-buttons">
                      <el-button link size="small" @click="viewUser(row)" title="查看詳情">
                        <i class="fas fa-eye"></i>
                      </el-button>
                      <el-button link size="small" @click="editUser(row)" title="編輯基本資料">
                        <i class="fas fa-edit"></i>
                      </el-button>
                      <el-button link size="small" @click="editMemberStatus(row)" title="狀態管理">
                        <i class="fas fa-user-check"></i>
                      </el-button>
                      <el-button link size="small" @click="editMemberLevel(row)" title="等級調整">
                        <i class="fas fa-level-up-alt"></i>
                      </el-button>
                      <el-button 
                        v-if="row.isTemp" 
                        link 
                        size="small" 
                        type="warning" 
                        @click="convertTempMember(row)"
                        title="轉為正式會員"
                      >
                        <i class="fas fa-user-plus"></i>
                      </el-button>
                      <el-dropdown @command="handleCommand($event, row)">
                        <el-button link size="small">
                          <i class="fas fa-ellipsis-v"></i>
                        </el-button>
                        <template #dropdown>
                          <el-dropdown-menu>
                            <el-dropdown-item command="toggleStatus">
                              <i :class="row.statusId === 3 ? 'fas fa-unlock' : 'fas fa-ban'"></i>
                              {{ row.statusId === 3 ? '解除封鎖' : '封鎖' }}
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
          </div>
        </el-tab-pane>

        <!-- 臨時會員管理 -->
        <el-tab-pane label="臨時會員管理" name="temp">
          <div class="tab-content">
            <el-table :data="tempMembers" v-loading="tempLoading" style="width: 100%">
              <el-table-column prop="memberId" label="ID" width="80"></el-table-column>
              <el-table-column prop="nickname" label="暱稱" width="150"></el-table-column>
              <el-table-column prop="phone" label="電話" width="120"></el-table-column>
              <el-table-column prop="registerDate" label="註冊日期" width="120">
                <template #default="{ row }">
                  {{ formatDate(row.registerDate) }}
                </template>
              </el-table-column>
              <el-table-column label="操作" width="160">
                <template #default="{ row }">
                  <div class="action-buttons">
                    <el-button size="small" type="primary" @click="convertTempMember(row)" title="轉為正式會員">
                      <i class="fas fa-user-plus"></i>
                    </el-button>
                    <el-button size="small" type="danger" @click="deleteTempMember(row)" title="刪除臨時會員">
                      <i class="fas fa-trash"></i>
                    </el-button>
                  </div>
                </template>
              </el-table-column>
            </el-table>
          </div>
        </el-tab-pane>
      </el-tabs>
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
      <el-form :model="userForm" label-width="100px">
        <el-form-item label="暱稱" required>
          <el-input v-model="userForm.nickname" placeholder="請輸入暱稱"></el-input>
        </el-form-item>
        <el-form-item label="電子郵件">
          <el-input v-model="userForm.email" placeholder="請輸入電子郵件"></el-input>
        </el-form-item>
        <el-form-item label="電話">
          <el-input v-model="userForm.phone" placeholder="請輸入電話號碼"></el-input>
        </el-form-item>
        <el-form-item label="角色">
          <el-select v-model="userForm.role" placeholder="選擇角色">
            <el-option
              v-for="role in roles"
              :key="role.roleId"
              :label="role.roleName"
              :value="role.roleCode"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="showCreateDialog = false">取消</el-button>
        <el-button type="primary" @click="handleUserSubmit" :loading="updating">
          {{ editingUser ? '更新' : '新增' }}
        </el-button>
      </template>
    </el-dialog>

    <!-- 用戶詳情對話框 -->
    <el-dialog
      v-model="showDetailDialog"
      title="用戶詳情"
      width="800px"
    >
      <div v-if="selectedUser" class="user-detail">
        <div class="detail-section">
          <h3>基本資訊</h3>
          <div class="detail-row">
            <span class="label">用戶ID：</span>
            <span>{{ selectedUser.id || selectedUser.memberId }}</span>
          </div>
          <div class="detail-row">
            <span class="label">暱稱：</span>
            <span>{{ selectedUser.nickname }}</span>
          </div>
          <div class="detail-row">
            <span class="label">電子郵件：</span>
            <span>{{ selectedUser.email }}</span>
          </div>
          <div class="detail-row">
            <span class="label">電話：</span>
            <span>{{ selectedUser.phone || '-' }}</span>
          </div>
          <div class="detail-row">
            <span class="label">角色：</span>
            <el-tag :type="getRoleTagType(selectedUser.roles)">
              {{ getRoleText(selectedUser.roles) }}
            </el-tag>
          </div>
          <div class="detail-row">
            <span class="label">狀態：</span>
            <el-tag :type="getStatusTagType(selectedUser.statusId)">
              {{ getStatusText(selectedUser.statusId) }}
            </el-tag>
          </div>
          <div class="detail-row" v-if="selectedUser.level">
            <span class="label">等級：</span>
            <el-tag :type="getLevelTagType(selectedUser.level)">
              Lv.{{ selectedUser.level }}
            </el-tag>
          </div>
          <div class="detail-row">
            <span class="label">類型：</span>
            <el-tag :type="selectedUser.isTemp ? 'warning' : 'success'">
              {{ selectedUser.isTemp ? '臨時會員' : '正式會員' }}
            </el-tag>
          </div>
          <div class="detail-row">
            <span class="label">註冊時間：</span>
            <span>{{ formatDate(selectedUser.registerDate || selectedUser.createdAt) }}</span>
          </div>
          <div class="detail-row">
            <span class="label">最後登入：</span>
            <span>{{ formatDate(selectedUser.lastLoginDate || selectedUser.lastLoginAt) }}</span>
          </div>
        </div>
      </div>
      <template #footer>
        <el-button @click="showDetailDialog = false">關閉</el-button>
        <el-button type="primary" @click="editUser(selectedUser)">編輯</el-button>
      </template>
    </el-dialog>

    <!-- 會員狀態編輯對話框 -->
    <el-dialog v-model="statusDialogVisible" title="會員狀態管理" width="500px">
      <el-form :model="statusForm" label-width="100px">
        <el-form-item label="會員">
          <span>{{ currentMember?.nickname }} (ID: {{ currentMember?.memberId }})</span>
        </el-form-item>
        <el-form-item label="當前狀態">
          <el-tag :type="getStatusTagType(currentMember?.statusId)">
            {{ getStatusText(currentMember?.statusId) }}
          </el-tag>
        </el-form-item>
        <el-form-item label="新狀態" required>
          <el-select v-model="statusForm.statusId" placeholder="選擇狀態">
            <el-option label="正常" :value="1"></el-option>
            <el-option label="暫停" :value="2"></el-option>
            <el-option label="封鎖" :value="3"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="原因">
          <el-input
            v-model="statusForm.reason"
            type="textarea"
            :rows="3"
            placeholder="請輸入狀態變更原因..."
          ></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="statusDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="updateMemberStatus" :loading="updating">
          確認更新
        </el-button>
      </template>
    </el-dialog>

    <!-- 會員等級編輯對話框 -->
    <el-dialog v-model="levelDialogVisible" title="會員等級調整" width="500px">
      <el-form :model="levelForm" label-width="100px">
        <el-form-item label="會員">
          <span>{{ currentMember?.nickname }} (ID: {{ currentMember?.memberId }})</span>
        </el-form-item>
        <el-form-item label="當前等級">
          <el-tag :type="getLevelTagType(currentMember?.level)">
            Lv.{{ currentMember?.level }}
          </el-tag>
        </el-form-item>
        <el-form-item label="新等級" required>
          <el-input-number
            v-model="levelForm.level"
            :min="1"
            :max="10"
            controls-position="right"
          ></el-input-number>
        </el-form-item>
        <el-form-item label="原因">
          <el-input
            v-model="levelForm.reason"
            type="textarea"
            :rows="3"
            placeholder="請輸入等級調整原因..."
          ></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="levelDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="updateMemberLevel" :loading="updating">
          確認更新
        </el-button>
      </template>
    </el-dialog>

    <!-- 轉換臨時會員對話框 -->
    <el-dialog v-model="convertDialogVisible" title="轉換為正式會員" width="500px">
      <el-form :model="convertForm" label-width="100px">
        <el-form-item label="會員ID">
          <span>{{ currentMember?.memberId }}</span>
        </el-form-item>
        <el-form-item label="暱稱" required>
          <el-input v-model="convertForm.nickname" placeholder="請輸入正式暱稱"></el-input>
        </el-form-item>
        <el-form-item label="電話">
          <el-input v-model="convertForm.phone" placeholder="請輸入電話號碼"></el-input>
        </el-form-item>
        <el-form-item label="生日">
          <el-date-picker
            v-model="convertForm.birthDate"
            type="date"
            placeholder="選擇生日"
            format="YYYY-MM-DD"
            value-format="YYYY-MM-DD"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="轉換原因">
          <el-input
            v-model="convertForm.convertReason"
            type="textarea"
            :rows="3"
            placeholder="請輸入轉換原因..."
          ></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="convertDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmConvertTempMember" :loading="updating">
          確認轉換
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, reactive } from 'vue';
import { useRouter } from 'vue-router';
import { ElMessage, ElMessageBox } from 'element-plus';
import { ROLES } from '@/utils/permissions';
import { getAllMembers, fetchAllRoles, assignRoleToMember, getMemberStatistics } from '@/api/member';
import api from '@/api/api';

const router = useRouter();

// 響應式資料
const activeTab = ref('users');
const loading = ref(false);
const tempLoading = ref(false);
const updating = ref(false);
const searchQuery = ref('');
const roleFilter = ref('');
const statusFilter = ref('');
const typeFilter = ref('');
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
  tempMembers: 0
});

const roles = ref([]);
const users = ref([]);
const tempMembers = ref([]);
const totalUsers = ref(0);
const currentMember = ref(null);

// 對話框狀態
const statusDialogVisible = ref(false);
const levelDialogVisible = ref(false);
const convertDialogVisible = ref(false);

// 表單資料
const statusForm = reactive({
  statusId: null,
  reason: ''
});

const levelForm = reactive({
  level: 1,
  reason: ''
});

const convertForm = reactive({
  nickname: '',
  phone: '',
  birthDate: null,
  convertReason: ''
});

const userForm = reactive({
  nickname: '',
  email: '',
  phone: '',
  role: ''
});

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
      roleCode: roleFilter.value === '' ? undefined : roleFilter.value,
      statusId: statusFilter.value === '' ? undefined : parseInt(statusFilter.value),
      isTemp: typeFilter.value === '' ? undefined : typeFilter.value === 'true',
      pageNumber: currentPage.value,
      pageSize: pageSize.value,
    };
    
    // 移除空值參數
    Object.keys(params).forEach(key => {
      if (params[key] === undefined || params[key] === '') {
        delete params[key];
      }
    });
    
    const response = await getAllMembers(params);
    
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
          statusId: member.statusId,
          avatar: member.avatar,
          createdAt: member.registerDate,
          lastLoginAt: member.lastLoginDate,
          level: member.level || 1,
          isTemp: member.isTemp || false
        }));
        totalUsers.value = apiData.totalCount || 0;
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

// 取得臨時會員資料
const fetchTempMembers = async () => {
  tempLoading.value = true;
  try {
    const response = await api.get('/AdminMember/temp-members', {
      params: {
        pageNumber: 1,
        pageSize: 100
      }
    });
    
    if (response.data && response.data.success) {
      const responseData = response.data.data;
      if (responseData && Array.isArray(responseData.items)) {
        tempMembers.value = responseData.items;
      } else if (Array.isArray(responseData)) {
        tempMembers.value = responseData;
      } else {
        tempMembers.value = [];
      }
    } else if (Array.isArray(response.data)) {
      tempMembers.value = response.data;
    } else {
      tempMembers.value = [];
    }
  } catch (error) {
    console.error('獲取臨時會員列表失敗:', error);
    ElMessage.error('獲取臨時會員列表失敗');
    tempMembers.value = [];
  } finally {
    tempLoading.value = false;
  }
};

// 取得角色資料
const fetchRoles = async () => {
  try {
    const response = await fetchAllRoles();
    if (response.data && response.data.data && Array.isArray(response.data.data)) {
      roles.value = response.data.data;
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
        tempMembers: stats.tempMembers || 0
      };
    }
  } catch (err) {
    console.error('載入統計資料失敗:', err);
  }
};

// 刷新資料
const refreshData = async () => {
  if (activeTab.value === 'temp') {
    await fetchTempMembers();
  } else {
    await fetchUsers();
  }
  await fetchUserStatistics();
};

// 標籤切換處理
const handleTabChange = (tabName) => {
  if (tabName === 'temp') {
    fetchTempMembers();
  } else {
    fetchUsers();
  }
};

// 搜尋和篩選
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
  roleFilter.value = '';
  statusFilter.value = '';
  typeFilter.value = '';
  currentPage.value = 1;
  fetchUsers();
};

// 分頁處理
const handleSizeChange = (size) => {
  pageSize.value = size;
  currentPage.value = 1;
  fetchUsers();
};

const handleCurrentChange = (page) => {
  currentPage.value = page;
  fetchUsers();
};

// 用戶操作
const viewUser = (user) => {
  selectedUser.value = user;
  showDetailDialog.value = true;
};

const editUser = (user) => {
  editingUser.value = { ...user };
  userForm.nickname = user.nickname || '';
  userForm.email = user.email || '';
  userForm.phone = user.phone || '';
  userForm.role = user.roles && user.roles.length > 0 ? user.roles[0] : '';
  showCreateDialog.value = true;
};

const editMemberStatus = (member) => {
  currentMember.value = member;
  statusForm.statusId = member.statusId;
  statusForm.reason = '';
  statusDialogVisible.value = true;
};

const editMemberLevel = (member) => {
  currentMember.value = member;
  levelForm.level = member.level;
  levelForm.reason = '';
  levelDialogVisible.value = true;
};

const convertTempMember = (member) => {
  currentMember.value = member;
  convertForm.nickname = member.nickname;
  convertForm.phone = member.phone || '';
  convertForm.birthDate = member.birthDate ? member.birthDate.split('T')[0] : null;
  convertForm.convertReason = '';
  convertDialogVisible.value = true;
};

// 更新會員狀態
const updateMemberStatus = async () => {
  if (!statusForm.statusId) {
    ElMessage.warning('請選擇狀態');
    return;
  }
  
  updating.value = true;
  try {
    const response = await api.put(`/AdminMember/${currentMember.value.memberId}/status`, {
      statusId: statusForm.statusId,
      reason: statusForm.reason
    });
    
    if (response.data.success) {
      ElMessage.success('會員狀態更新成功');
      statusDialogVisible.value = false;
      await fetchUsers();
    }
  } catch (error) {
    console.error('更新會員狀態失敗:', error);
    ElMessage.error('更新會員狀態失敗');
  } finally {
    updating.value = false;
  }
};

// 更新會員等級
const updateMemberLevel = async () => {
  updating.value = true;
  try {
    const response = await api.put(`/AdminMember/${currentMember.value.memberId}/level`, {
      level: levelForm.level,
      reason: levelForm.reason
    });
    
    if (response.data.success) {
      ElMessage.success('會員等級更新成功');
      levelDialogVisible.value = false;
      await fetchUsers();
    }
  } catch (error) {
    console.error('更新會員等級失敗:', error);
    ElMessage.error('更新會員等級失敗');
  } finally {
    updating.value = false;
  }
};

// 轉換臨時會員
const confirmConvertTempMember = async () => {
  if (!convertForm.nickname) {
    ElMessage.warning('請輸入暱稱');
    return;
  }
  
  updating.value = true;
  try {
    const response = await api.post(`/AdminMember/${currentMember.value.memberId}/convert-temp`, {
      nickname: convertForm.nickname,
      phone: convertForm.phone,
      birthDate: convertForm.birthDate,
      convertReason: convertForm.convertReason
    });
    
    if (response.data.success) {
      ElMessage.success('臨時會員轉換成功');
      convertDialogVisible.value = false;
      await fetchTempMembers();
      await fetchUsers();
    }
  } catch (error) {
    console.error('轉換臨時會員失敗:', error);
    ElMessage.error('轉換臨時會員失敗');
  } finally {
    updating.value = false;
  }
};

// 刪除臨時會員
const deleteTempMember = async (member) => {
  try {
    await ElMessageBox.confirm(
      `確定要刪除臨時會員 "${member.nickname}" 嗎？此操作不可恢復。`,
      '確認刪除',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning',
      }
    );
    
    ElMessage.success('刪除成功');
    await fetchTempMembers();
  } catch {
    // 用戶取消
  }
};

// 批量操作
const handleSelectionChange = (selection) => {
  selectedUsers.value = selection;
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
    
    selectedUsers.value = [];
    ElMessage.success(`批量${actionText}成功`);
    await refreshData();
  } catch (error) {
    // 用戶取消操作
  }
};

// 下拉選單操作
const handleCommand = async (command, row) => {
  switch (command) {
    case 'toggleStatus':
      await toggleUserStatus(row);
      break;
    case 'delete':
      await deleteUser(row);
      break;
  }
};

const toggleUserStatus = async (user) => {
  try {
    const newStatus = user.statusId === 3 ? 1 : 3;
    const action = newStatus === 3 ? '封鎖' : '解除封鎖';
    
    await ElMessageBox.confirm(
      `確定要${action}用戶 ${user.nickname} 嗎？`,
      '確認操作',
      {
        confirmButtonText: '確定',
        cancelButtonText: '取消',
        type: 'warning'
      }
    );
    
    user.statusId = newStatus;
    ElMessage.success(`${action}成功`);
    await refreshData();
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
    
    const index = users.value.findIndex(u => u.id === user.id);
    if (index > -1) {
      users.value.splice(index, 1);
    }
    
    ElMessage.success('刪除成功');
    await refreshData();
  } catch (error) {
    // 用戶取消操作
  }
};

// 表單處理
const handleUserSubmit = async () => {
  if (!userForm.nickname) {
    ElMessage.warning('請輸入暱稱');
    return;
  }
  
  updating.value = true;
  try {
    if (editingUser.value) {
      // 更新用戶邏輯
      const index = users.value.findIndex(u => u.id === editingUser.value.id);
      if (index > -1) {
        users.value[index] = { ...users.value[index], ...userForm };
      }
      ElMessage.success('用戶更新成功');
    } else {
      // 新增用戶邏輯
      const newUser = {
        id: Date.now(),
        ...userForm,
        createdAt: new Date(),
        lastLoginAt: null,
        statusId: 1,
        isTemp: false,
        level: 1,
        roles: [userForm.role]
      };
      users.value.unshift(newUser);
      ElMessage.success('用戶新增成功');
    }
    
    showCreateDialog.value = false;
    await refreshData();
  } catch (error) {
    ElMessage.error('操作失敗');
  } finally {
    updating.value = false;
  }
};

const resetForm = () => {
  editingUser.value = null;
  userForm.nickname = '';
  userForm.email = '';
  userForm.phone = '';
  userForm.role = '';
};

const exportUsers = () => {
  ElMessage.info('匯出功能開發中');
};

// 輔助方法
const getStatusFromStatusId = (statusId) => {
  const statusMap = {
    1: 'active',
    2: 'inactive',
    3: 'blocked'
  };
  return statusMap[statusId] || 'inactive';
};

const getRoleText = (roles) => {
  const roleMap = {
    [ROLES.ADMIN]: '系統管理員',
    [ROLES.RESTAURANT_ADMIN]: '餐廳管理者',
    'Restaurant Owner': '餐廳管理者',
    [ROLES.MEMBER]: '會員',
    [ROLES.CUSTOMER]: '訪客',
    [ROLES.SYSTEM_ADMIN]: '管理員'
  };
  
  if (roles.includes(ROLES.SYSTEM_ADMIN)) return roleMap[ROLES.SYSTEM_ADMIN];
  if (roles.includes(ROLES.ADMIN)) return roleMap[ROLES.ADMIN];
  if (roles.includes(ROLES.RESTAURANT_ADMIN) || roles.includes('Restaurant Owner')) return roleMap[ROLES.RESTAURANT_ADMIN];
  if (roles.includes(ROLES.CUSTOMER)) return roleMap[ROLES.CUSTOMER];
  return roleMap[ROLES.MEMBER];
};

const getRoleTagType = (roles) => {
  if (roles.includes(ROLES.SYSTEM_ADMIN)) return 'tag-system-admin';
  if (roles.includes(ROLES.ADMIN)) return 'danger';
  if (roles.includes(ROLES.RESTAURANT_ADMIN) || roles.includes('Restaurant Owner')) return 'warning';
  if (roles.includes(ROLES.MEMBER)) return 'success';
  return 'info';
};

const getStatusText = (statusId) => {
  const statusMap = {
    1: '正常',
    2: '暫停',
    3: '封鎖'
  };
  return statusMap[statusId] || '未知';
};

const getStatusTagType = (statusId) => {
  const typeMap = {
    1: 'success',
    2: 'warning',
    3: 'danger'
  };
  return typeMap[statusId] || 'info';
};

const getLevelTagType = (level) => {
  if (level >= 8) return 'danger';
  if (level >= 5) return 'warning';
  if (level >= 3) return 'primary';
  return 'success';
};

const formatDate = (date) => {
  if (!date) return '-';
  return date.split('T')[0];
};

// 生命週期
onMounted(() => {
  fetchUsers();
  fetchRoles();
  fetchUserStatistics();
});
</script>
<style sco
ped>
.unified-user-management {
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

.stat-icon.temp {
  background: linear-gradient(45deg, #9b59b6, #8e44ad);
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

/* 標籤容器 */
.tabs-container {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  overflow: hidden;
  margin-bottom: 24px;
}

.tab-content {
  padding: 20px;
}

/* 搜尋區域 */
.search-section {
  background: #f8f9fa;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 20px;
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
  border-radius: 8px;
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
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
}

.user-name {
  font-weight: 600;
  color: #2c3e50;
  margin-bottom: 4px;
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
}

.user-email {
  font-size: 14px;
  color: #7f8c8d;
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  margin-bottom: 2px;
}

.user-level {
  margin-top: 2px;
}

.action-buttons {
  display: flex;
  gap: 4px;
  align-items: center;
  flex-wrap: wrap;
}

.action-buttons .el-button {
  padding: 4px 8px;
  min-width: 28px;
  height: 28px;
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

/* 自定義標籤樣式 */
.el-tag.role-tag-custom {
  font-size: 14px;
  height: auto;
  padding: 0 9px;
  line-height: 22px;
}

.el-tag.tag-system-admin {
  background-color: #6200EE;
  color: white;
  border-color: #6200EE;
}

/* 用戶詳情樣式 */
.user-detail {
  padding: 20px 0;
}

.detail-section {
  margin-bottom: 24px;
}

.detail-section h3 {
  margin-bottom: 16px;
  color: #2c3e50;
  font-size: 18px;
  font-weight: 600;
}

.detail-row {
  display: flex;
  align-items: center;
  margin-bottom: 12px;
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.detail-row:last-child {
  border-bottom: none;
}

.detail-row .label {
  min-width: 100px;
  font-weight: 600;
  color: #606266;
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
</style>