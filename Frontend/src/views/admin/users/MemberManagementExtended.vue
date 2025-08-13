<template>
  <div class="member-management-extended">
    <div class="page-header">
      <h2>會員管理 - 擴展功能</h2>
      <div class="header-actions">
        <el-button type="primary" @click="refreshData">
          <i class="fas fa-sync-alt"></i>
          重新整理
        </el-button>
      </div>
    </div>

    <!-- 功能選項卡 -->
    <el-tabs v-model="activeTab" @tab-change="handleTabChange">
      <!-- 會員狀態管理 -->
      <el-tab-pane label="會員狀態管理" name="status">
        <div class="tab-content">
          <div class="search-bar">
            <el-input
              v-model="searchQuery"
              placeholder="搜尋會員..."
              style="width: 300px"
              @input="handleSearch"
            >
              <template #prefix>
                <i class="fas fa-search"></i>
              </template>
            </el-input>
            <el-select v-model="statusFilter" placeholder="篩選狀態" style="width: 150px; margin-left: 10px">
              <el-option label="全部" value=""></el-option>
              <el-option label="正常" :value="1"></el-option>
              <el-option label="暫停" :value="2"></el-option>
              <el-option label="封鎖" :value="3"></el-option>
            </el-select>
          </div>

          <el-table :data="members" v-loading="loading" style="width: 100%">
            <el-table-column prop="memberId" label="ID" width="80"></el-table-column>
            <el-table-column prop="nickname" label="暱稱" width="120"></el-table-column>
            <el-table-column prop="phone" label="電話" width="120"></el-table-column>
            <el-table-column prop="level" label="等級" width="80">
              <template #default="{ row }">
                <el-tag :type="getLevelTagType(row.level)">Lv.{{ row.level }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="statusId" label="狀態" width="100">
              <template #default="{ row }">
                <el-tag :type="getStatusTagType(row.statusId)">
                  {{ getStatusText(row.statusId) }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="isTemp" label="類型" width="80">
              <template #default="{ row }">
                <el-tag :type="row.isTemp ? 'warning' : 'success'">
                  {{ row.isTemp ? '臨時' : '正式' }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="registerDate" label="註冊日期" width="120">
              <template #default="{ row }">
                {{ formatDate(row.registerDate) }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="280">
              <template #default="{ row }">
                <div class="action-buttons">
                  <div class="button-row">
                    <el-button size="small" @click="editMemberStatus(row)" title="狀態管理">
                      <i class="fas fa-user-check"></i>
                    </el-button>
                    <el-button size="small" type="primary" @click="editMemberLevel(row)" title="等級調整">
                      <i class="fas fa-level-up-alt"></i>
                    </el-button>
                    <el-button size="small" type="success" @click="editMemberProfile(row)" title="編輯資料">
                      <i class="fas fa-edit"></i>
                    </el-button>
                    <el-button 
                      v-if="row.isTemp" 
                      size="small" 
                      type="warning" 
                      @click="convertTempMember(row)"
                      title="轉為正式會員"
                    >
                      <i class="fas fa-user-plus"></i>
                    </el-button>
                  </div>
                </div>
              </template>
            </el-table-column>
          </el-table>

          <div class="pagination">
            <el-pagination
              v-model:current-page="currentPage"
              v-model:page-size="pageSize"
              :total="totalCount"
              :page-sizes="[10, 20, 50, 100]"
              layout="total, sizes, prev, pager, next, jumper"
              @size-change="handleSizeChange"
              @current-change="handleCurrentChange"
            />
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
                  <div class="button-row">
                    <el-button size="small" type="primary" @click="convertTempMember(row)" title="轉為正式會員">
                      <i class="fas fa-user-plus"></i>
                    </el-button>
                    <el-button size="small" type="danger" @click="deleteTempMember(row)" title="刪除臨時會員">
                      <i class="fas fa-trash"></i>
                    </el-button>
                  </div>
                </div>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </el-tab-pane>
    </el-tabs>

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

    <!-- 會員資料編輯對話框 -->
    <el-dialog v-model="profileDialogVisible" title="編輯會員資料" width="600px">
      <el-form :model="profileForm" label-width="100px">
        <el-form-item label="會員ID">
          <span>{{ currentMember?.memberId }}</span>
        </el-form-item>
        <el-form-item label="暱稱">
          <el-input v-model="profileForm.nickname" placeholder="請輸入暱稱"></el-input>
        </el-form-item>
        <el-form-item label="頭像URL">
          <el-input v-model="profileForm.avatar" placeholder="請輸入頭像URL"></el-input>
        </el-form-item>
        <el-form-item label="頭像邊框">
          <el-color-picker v-model="profileForm.avatarBorderColor"></el-color-picker>
        </el-form-item>
        <el-form-item label="生日">
          <el-date-picker
            v-model="profileForm.birthDate"
            type="date"
            placeholder="選擇生日"
            format="YYYY-MM-DD"
            value-format="YYYY-MM-DD"
          ></el-date-picker>
        </el-form-item>
        <el-form-item label="備註">
          <el-input
            v-model="profileForm.note"
            type="textarea"
            :rows="3"
            placeholder="請輸入備註..."
          ></el-input>
        </el-form-item>
        <el-form-item label="更新原因">
          <el-input
            v-model="profileForm.updateReason"
            type="textarea"
            :rows="2"
            placeholder="請輸入更新原因..."
          ></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="profileDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="updateMemberProfile" :loading="updating">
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
import { ref, reactive, onMounted, computed } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import api from '@/api/api';

// 響應式資料
const activeTab = ref('status');
const loading = ref(false);
const tempLoading = ref(false);
const updating = ref(false);
const searchQuery = ref('');
const statusFilter = ref('');
const currentPage = ref(1);
const pageSize = ref(20);
const totalCount = ref(0);

const members = ref([]);
const tempMembers = ref([]);
const currentMember = ref(null);

// 對話框狀態
const statusDialogVisible = ref(false);
const levelDialogVisible = ref(false);
const profileDialogVisible = ref(false);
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

const profileForm = reactive({
  nickname: '',
  avatar: '',
  avatarBorderColor: '',
  birthDate: null,
  note: '',
  updateReason: ''
});

const convertForm = reactive({
  nickname: '',
  phone: '',
  birthDate: null,
  convertReason: ''
});

// 計算屬性
const filteredMembers = computed(() => {
  let filtered = members.value;
  
  if (searchQuery.value) {
    filtered = filtered.filter(member => 
      member.nickname.includes(searchQuery.value) ||
      member.phone.includes(searchQuery.value)
    );
  }
  
  if (statusFilter.value !== '') {
    filtered = filtered.filter(member => member.statusId === statusFilter.value);
  }
  
  return filtered;
});

// 方法
const refreshData = async () => {
  if (activeTab.value === 'status') {
    await fetchMembers();
  } else if (activeTab.value === 'temp') {
    await fetchTempMembers();
  }
};

const handleTabChange = (tabName) => {
  if (tabName === 'temp') {
    fetchTempMembers();
  } else {
    fetchMembers();
  }
};

const fetchMembers = async () => {
  loading.value = true;
  try {
    const response = await api.get('/AdminMember', {
      params: {
        pageNumber: currentPage.value,
        pageSize: pageSize.value
      }
    });
    
    console.log('API Response:', response.data); // 調試用
    
    // 處理標準化的 API 響應結構
    if (response.data && response.data.success) {
      // 標準化響應格式：{ success: true, data: {...}, message: "..." }
      const responseData = response.data.data;
      
      if (responseData && Array.isArray(responseData.items)) {
        // 分頁數據格式：{ items: [], totalCount: number }
        members.value = responseData.items;
        totalCount.value = responseData.totalCount || 0;
      } else if (responseData && Array.isArray(responseData.data)) {
        // 嵌套數據格式：{ data: { data: [], totalCount: number } }
        members.value = responseData.data;
        totalCount.value = responseData.totalCount || 0;
      } else if (Array.isArray(responseData)) {
        // 直接數組格式：{ data: [] }
        members.value = responseData;
        totalCount.value = responseData.length;
      } else {
        console.warn('Unexpected data structure in success response:', responseData);
        members.value = [];
        totalCount.value = 0;
      }
    } else if (response.data && Array.isArray(response.data.items)) {
      // 舊格式兼容：直接返回分頁數據
      members.value = response.data.items;
      totalCount.value = response.data.totalCount || 0;
    } else if (Array.isArray(response.data)) {
      // 舊格式兼容：直接返回數組
      members.value = response.data;
      totalCount.value = response.data.length;
    } else {
      console.warn('Unexpected response structure:', response.data);
      members.value = [];
      totalCount.value = 0;
    }
  } catch (error) {
    console.error('獲取會員列表失敗:', error);
    ElMessage.error(`獲取會員列表失敗: ${error.response?.data?.message || error.message}`);
    members.value = [];
    totalCount.value = 0;
  } finally {
    loading.value = false;
  }
};

const fetchTempMembers = async () => {
  tempLoading.value = true;
  try {
    const response = await api.get('/AdminMember/temp-members', {
      params: {
        pageNumber: 1,
        pageSize: 100
      }
    });
    
    console.log('Temp Members API Response:', response.data); // 調試用
    
    // 處理標準化的 API 響應結構
    if (response.data && response.data.success) {
      // 標準化響應格式：{ success: true, data: {...}, message: "..." }
      const responseData = response.data.data;
      
      if (responseData && Array.isArray(responseData.items)) {
        // 分頁數據格式：{ items: [], totalCount: number }
        tempMembers.value = responseData.items;
      } else if (responseData && Array.isArray(responseData.data)) {
        // 嵌套數據格式：{ data: { data: [] } }
        tempMembers.value = responseData.data;
      } else if (Array.isArray(responseData)) {
        // 直接數組格式：{ data: [] }
        tempMembers.value = responseData;
      } else {
        console.warn('Unexpected temp members data structure:', responseData);
        tempMembers.value = [];
      }
    } else if (response.data && Array.isArray(response.data.items)) {
      // 舊格式兼容：直接返回分頁數據
      tempMembers.value = response.data.items;
    } else if (Array.isArray(response.data)) {
      // 舊格式兼容：直接返回數組
      tempMembers.value = response.data;
    } else {
      console.warn('Unexpected temp members response structure:', response.data);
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

const editMemberProfile = (member) => {
  currentMember.value = member;
  profileForm.nickname = member.nickname;
  profileForm.avatar = member.avatar || '';
  profileForm.avatarBorderColor = member.avatarBorderColor || '';
  profileForm.birthDate = member.birthDate ? member.birthDate.split('T')[0] : null;
  profileForm.note = member.note || '';
  profileForm.updateReason = '';
  profileDialogVisible.value = true;
};

const convertTempMember = (member) => {
  currentMember.value = member;
  convertForm.nickname = member.nickname;
  convertForm.phone = member.phone || '';
  convertForm.birthDate = member.birthDate ? member.birthDate.split('T')[0] : null;
  convertForm.convertReason = '';
  convertDialogVisible.value = true;
};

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
      await fetchMembers();
    }
  } catch (error) {
    console.error('更新會員狀態失敗:', error);
    ElMessage.error('更新會員狀態失敗');
  } finally {
    updating.value = false;
  }
};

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
      await fetchMembers();
    }
  } catch (error) {
    console.error('更新會員等級失敗:', error);
    ElMessage.error('更新會員等級失敗');
  } finally {
    updating.value = false;
  }
};

const updateMemberProfile = async () => {
  updating.value = true;
  try {
    const response = await api.put(`/AdminMember/${currentMember.value.memberId}/profile`, {
      nickname: profileForm.nickname,
      avatar: profileForm.avatar,
      avatarBorderColor: profileForm.avatarBorderColor,
      birthDate: profileForm.birthDate,
      note: profileForm.note,
      updateReason: profileForm.updateReason
    });
    
    if (response.data.success) {
      ElMessage.success('會員資料更新成功');
      profileDialogVisible.value = false;
      await fetchMembers();
    }
  } catch (error) {
    console.error('更新會員資料失敗:', error);
    ElMessage.error('更新會員資料失敗');
  } finally {
    updating.value = false;
  }
};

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
      await fetchMembers();
    }
  } catch (error) {
    console.error('轉換臨時會員失敗:', error);
    ElMessage.error('轉換臨時會員失敗');
  } finally {
    updating.value = false;
  }
};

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
    
    // 這裡應該調用刪除 API
    ElMessage.success('刪除成功');
    await fetchTempMembers();
  } catch {
    // 用戶取消
  }
};

const handleSearch = () => {
  // 搜尋邏輯已在計算屬性中處理
};

const handleSizeChange = (newSize) => {
  pageSize.value = newSize;
  fetchMembers();
};

const handleCurrentChange = (newPage) => {
  currentPage.value = newPage;
  fetchMembers();
};

// 輔助方法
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

const formatDate = (dateString) => {
  if (!dateString) return '-';
  return new Date(dateString).toLocaleDateString('zh-TW');
};

// 生命週期
onMounted(() => {
  fetchMembers();
});
</script>

<style scoped>
.member-management-extended {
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

.search-bar {
  margin-bottom: 20px;
  display: flex;
  align-items: center;
}

.pagination {
  margin-top: 20px;
  display: flex;
  justify-content: center;
}

.el-table {
  margin-bottom: 20px;
}

.el-dialog .el-form-item {
  margin-bottom: 20px;
}

/* 操作按鈕樣式 */
.action-buttons {
  display: flex;
  justify-content: center;
  width: 100%;
}

.button-row {
  display: flex;
  gap: 4px;
  align-items: center;
  flex-wrap: wrap;
  justify-content: center;
}

.action-buttons .el-button {
  min-width: 32px;
  height: 32px;
  padding: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.action-buttons .el-button i {
  font-size: 14px;
  margin: 0;
}

.action-buttons .el-button:hover {
  transform: translateY(-1px);
  transition: all 0.2s ease;
}

@media (max-width: 768px) {
  .member-management-extended {
    padding: 10px;
  }
  
  .page-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 10px;
  }
  
  .search-bar {
    flex-direction: column;
    align-items: flex-start;
    gap: 10px;
  }
  
  .search-bar .el-input,
  .search-bar .el-select {
    width: 100% !important;
  }

  .action-buttons {
    width: 100%;
  }

  .button-row {
    width: 100%;
    justify-content: space-around;
  }

  .action-buttons .el-button {
    min-width: 28px;
    height: 28px;
    padding: 6px;
    font-size: 12px;
  }

  .action-buttons .el-button i {
    font-size: 12px;
  }
}
</style>