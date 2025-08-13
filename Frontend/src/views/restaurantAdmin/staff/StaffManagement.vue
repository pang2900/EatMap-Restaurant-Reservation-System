<template>
  <div class="staff-management">
    <!-- 頁面標題 -->
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">員工管理</h1>
        <p class="page-description">管理餐廳員工資料和排班</p>
      </div>
      <div class="header-actions">
        <el-button @click="exportStaffData">
          <i class="fas fa-download me-2"></i>
          匯出資料
        </el-button>
        <el-button type="primary" @click="showAddStaffDialog = true">
          <i class="fas fa-plus me-2"></i>
          新增員工
        </el-button>
      </div>
    </div>

    <!-- 員工統計 -->
    <div class="staff-stats">
      <div class="stat-card total">
        <div class="stat-icon">
          <i class="fas fa-users"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ staffStats.total }}</div>
          <div class="stat-label">總員工數</div>
        </div>
      </div>
      
      <div class="stat-card active">
        <div class="stat-icon">
          <i class="fas fa-user-check"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ staffStats.active }}</div>
          <div class="stat-label">在職員工</div>
        </div>
      </div>
      
      <div class="stat-card on-duty">
        <div class="stat-icon">
          <i class="fas fa-clock"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ staffStats.onDuty }}</div>
          <div class="stat-label">當前上班</div>
        </div>
      </div>
      
      <div class="stat-card on-leave">
        <div class="stat-icon">
          <i class="fas fa-calendar-times"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ staffStats.onLeave }}</div>
          <div class="stat-label">請假中</div>
        </div>
      </div>
    </div>

    <!-- 篩選和搜尋 -->
    <div class="filters-section">
      <div class="filters-left">
        <el-select v-model="departmentFilter" placeholder="篩選部門" style="width: 150px">
          <el-option label="全部部門" value="" />
          <el-option label="外場服務" value="service" />
          <el-option label="內場廚房" value="kitchen" />
          <el-option label="管理職" value="management" />
          <el-option label="清潔維護" value="cleaning" />
        </el-select>
        
        <el-select v-model="statusFilter" placeholder="篩選狀態" style="width: 150px">
          <el-option label="全部狀態" value="" />
          <el-option label="在職" value="active" />
          <el-option label="離職" value="inactive" />
          <el-option label="試用期" value="probation" />
        </el-select>
        
        <el-select v-model="shiftFilter" placeholder="篩選班別" style="width: 150px">
          <el-option label="全部班別" value="" />
          <el-option label="早班" value="morning" />
          <el-option label="晚班" value="evening" />
          <el-option label="全天" value="full_day" />
        </el-select>
      </div>
      
      <div class="filters-right">
        <el-input
          v-model="searchQuery"
          placeholder="搜尋員工姓名或工號..."
          prefix-icon="el-icon-search"
          style="width: 300px"
        />
      </div>
    </div>

    <!-- 員工列表 -->
    <div class="staff-table">
      <el-table 
        :data="filteredStaff" 
        style="width: 100%"
        @selection-change="handleSelectionChange"
      >
        <el-table-column type="selection" width="55" />
        
        <el-table-column label="員工資訊" width="200">
          <template #default="scope">
            <div class="staff-info">
              <div class="staff-avatar">
                <img 
                  v-if="scope.row.avatar" 
                  :src="scope.row.avatar" 
                  :alt="scope.row.name"
                />
                <i v-else class="fas fa-user"></i>
              </div>
              <div class="staff-details">
                <div class="staff-name">{{ scope.row.name }}</div>
                <div class="staff-id">工號：{{ scope.row.employeeId }}</div>
              </div>
            </div>
          </template>
        </el-table-column>
        
        <el-table-column prop="department" label="部門" width="120">
          <template #default="scope">
            {{ getDepartmentText(scope.row.department) }}
          </template>
        </el-table-column>
        
        <el-table-column prop="position" label="職位" width="120" />
        
        <el-table-column prop="phone" label="聯絡電話" width="130" />
        
        <el-table-column prop="shift" label="班別" width="100">
          <template #default="scope">
            {{ getShiftText(scope.row.shift) }}
          </template>
        </el-table-column>
        
        <el-table-column prop="hireDate" label="到職日期" width="120">
          <template #default="scope">
            {{ formatDate(scope.row.hireDate) }}
          </template>
        </el-table-column>
        
        <el-table-column prop="status" label="狀態" width="100">
          <template #default="scope">
            <el-tag :type="getStatusTagType(scope.row.status)">
              {{ getStatusText(scope.row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        
        <el-table-column label="當前狀態" width="120">
          <template #default="scope">
            <div class="work-status">
              <el-tag 
                :type="scope.row.isOnDuty ? 'success' : 'info'" 
                size="small"
              >
                {{ scope.row.isOnDuty ? '上班中' : '下班' }}
              </el-tag>
            </div>
          </template>
        </el-table-column>
        
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="scope">
            <el-button 
              link
              @click="viewStaff(scope.row)"
            >
              查看
            </el-button>
            
            <el-button 
              link
              @click="editStaff(scope.row)"
            >
              編輯
            </el-button>
            
            <el-button 
              link
              @click="viewSchedule(scope.row)"
            >
              排班
            </el-button>
            
            <el-dropdown @command="handleStaffAction">
              <el-button type="primary" link size="small">
                更多<i class="el-icon-arrow-down el-icon--right"></i>
              </el-button>
              <template #dropdown>
                <el-dropdown-menu>
                  <el-dropdown-item :command="{action: 'permissions', staff: scope.row}">
                    權限設定
                  </el-dropdown-item>
                  <el-dropdown-item :command="{action: 'attendance', staff: scope.row}">
                    出勤記錄
                  </el-dropdown-item>
                  <el-dropdown-item 
                    :command="{action: 'deactivate', staff: scope.row}"
                    v-if="scope.row.status === 'active'"
                  >
                    停用帳戶
                  </el-dropdown-item>
                </el-dropdown-menu>
              </template>
            </el-dropdown>
          </template>
        </el-table-column>
      </el-table>
      
      <!-- 分頁 -->
      <div class="pagination-container">
        <el-pagination
          v-model:current-page="currentPage"
          v-model:page-size="pageSize"
          :page-sizes="[10, 20, 50, 100]"
          :total="totalStaff"
          layout="total, sizes, prev, pager, next, jumper"
        />
      </div>
    </div>

    <!-- 批量操作 -->
    <div class="batch-actions" v-if="selectedStaff.length > 0">
      <div class="selected-info">
        已選擇 {{ selectedStaff.length }} 位員工
      </div>
      <div class="batch-buttons">
        <el-button @click="batchSchedule">
          批量排班
        </el-button>
        <el-button @click="batchExport">
          批量匯出
        </el-button>
      </div>
    </div>

    <!-- 新增員工對話框 -->
    <el-dialog
      v-model="showAddStaffDialog"
      title="新增員工"
      width="600px"
    >
      <el-form :model="newStaffForm" :rules="staffRules" ref="staffFormRef" label-width="100px">
        <div class="form-row">
          <el-form-item label="姓名" prop="name">
            <el-input v-model="newStaffForm.name" />
          </el-form-item>
          
          <el-form-item label="工號" prop="employeeId">
            <el-input v-model="newStaffForm.employeeId" />
          </el-form-item>
        </div>
        
        <div class="form-row">
          <el-form-item label="部門" prop="department">
            <el-select v-model="newStaffForm.department">
              <el-option label="外場服務" value="service" />
              <el-option label="內場廚房" value="kitchen" />
              <el-option label="管理職" value="management" />
              <el-option label="清潔維護" value="cleaning" />
            </el-select>
          </el-form-item>
          
          <el-form-item label="職位" prop="position">
            <el-input v-model="newStaffForm.position" />
          </el-form-item>
        </div>
        
        <div class="form-row">
          <el-form-item label="聯絡電話" prop="phone">
            <el-input v-model="newStaffForm.phone" />
          </el-form-item>
          
          <el-form-item label="電子郵件" prop="email">
            <el-input v-model="newStaffForm.email" />
          </el-form-item>
        </div>
        
        <div class="form-row">
          <el-form-item label="班別" prop="shift">
            <el-select v-model="newStaffForm.shift">
              <el-option label="早班" value="morning" />
              <el-option label="晚班" value="evening" />
              <el-option label="全天" value="full_day" />
            </el-select>
          </el-form-item>
          
          <el-form-item label="到職日期" prop="hireDate">
            <el-date-picker
              v-model="newStaffForm.hireDate"
              type="date"
              placeholder="選擇日期"
            />
          </el-form-item>
        </div>
        
        <el-form-item label="薪資" prop="salary">
          <el-input-number 
            v-model="newStaffForm.salary" 
            :min="0" 
            :step="1000"
            placeholder="月薪"
          />
        </el-form-item>
        
        <el-form-item label="備註">
          <el-input
            v-model="newStaffForm.notes"
            type="textarea"
            rows="3"
            placeholder="其他備註資訊"
          />
        </el-form-item>
      </el-form>
      
      <template #footer>
        <el-button @click="showAddStaffDialog = false">取消</el-button>
        <el-button type="primary" @click="addStaff">新增員工</el-button>
      </template>
    </el-dialog>

    <!-- 員工詳情對話框 -->
    <el-dialog
      v-model="showStaffDetailDialog"
      :title="`員工詳情 - ${currentStaff?.name}`"
      width="800px"
    >
      <div v-if="currentStaff" class="staff-detail">
        <el-tabs v-model="activeTab">
          <!-- 基本資料 -->
          <el-tab-pane label="基本資料" name="basic">
            <div class="detail-section">
              <div class="staff-profile">
                <div class="profile-avatar">
                  <img 
                    v-if="currentStaff.avatar" 
                    :src="currentStaff.avatar" 
                    :alt="currentStaff.name"
                  />
                  <i v-else class="fas fa-user"></i>
                </div>
                <div class="profile-info">
                  <h3>{{ currentStaff.name }}</h3>
                  <p>{{ currentStaff.position }} - {{ getDepartmentText(currentStaff.department) }}</p>
                </div>
              </div>
              
              <div class="info-grid">
                <div class="info-item">
                  <label>工號</label>
                  <span>{{ currentStaff.employeeId }}</span>
                </div>
                <div class="info-item">
                  <label>聯絡電話</label>
                  <span>{{ currentStaff.phone }}</span>
                </div>
                <div class="info-item">
                  <label>電子郵件</label>
                  <span>{{ currentStaff.email }}</span>
                </div>
                <div class="info-item">
                  <label>到職日期</label>
                  <span>{{ formatDate(currentStaff.hireDate) }}</span>
                </div>
                <div class="info-item">
                  <label>班別</label>
                  <span>{{ getShiftText(currentStaff.shift) }}</span>
                </div>
                <div class="info-item">
                  <label>狀態</label>
                  <el-tag :type="getStatusTagType(currentStaff.status)">
                    {{ getStatusText(currentStaff.status) }}
                  </el-tag>
                </div>
              </div>
            </div>
          </el-tab-pane>

          <!-- 出勤記錄 -->
          <el-tab-pane label="出勤記錄" name="attendance">
            <div class="attendance-section">
              <div class="attendance-summary">
                <div class="summary-item">
                  <div class="summary-number">{{ attendanceStats.workDays }}</div>
                  <div class="summary-label">本月出勤</div>
                </div>
                <div class="summary-item">
                  <div class="summary-number">{{ attendanceStats.leaveDays }}</div>
                  <div class="summary-label">請假天數</div>
                </div>
                <div class="summary-item">
                  <div class="summary-number">{{ attendanceStats.overtimeHours }}</div>
                  <div class="summary-label">加班時數</div>
                </div>
              </div>
              
              <div class="attendance-records">
                <el-table :data="attendanceRecords" style="width: 100%">
                  <el-table-column prop="date" label="日期" width="120" />
                  <el-table-column prop="checkIn" label="上班時間" width="120" />
                  <el-table-column prop="checkOut" label="下班時間" width="120" />
                  <el-table-column prop="workHours" label="工作時數" width="100" />
                  <el-table-column prop="status" label="狀態" width="100">
                    <template #default="scope">
                      <el-tag :type="getAttendanceStatusType(scope.row.status)" size="small">
                        {{ getAttendanceStatusText(scope.row.status) }}
                      </el-tag>
                    </template>
                  </el-table-column>
                </el-table>
              </div>
            </div>
          </el-tab-pane>

          <!-- 排班記錄 -->
          <el-tab-pane label="排班記錄" name="schedule">
            <div class="schedule-section">
              <div class="schedule-calendar">
                <!-- 這裡可以整合日曆組件 -->
                <p>排班日曆功能開發中...</p>
              </div>
            </div>
          </el-tab-pane>
        </el-tabs>
      </div>
      
      <template #footer>
        <el-button @click="showStaffDetailDialog = false">關閉</el-button>
        <el-button type="primary" @click="editStaff(currentStaff)">編輯資料</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { useRouter } from 'vue-router';
import { ElButton, ElSelect, ElOption, ElInput, ElTable, ElTableColumn, ElTag, ElPagination, ElDialog, ElForm, ElFormItem, ElInputNumber, ElDatePicker, ElTabs, ElTabPane, ElDropdown, ElDropdownMenu, ElDropdownItem, ElMessage, ElMessageBox } from 'element-plus';

const router = useRouter();

// 響應式資料
const departmentFilter = ref('');
const statusFilter = ref('');
const shiftFilter = ref('');
const searchQuery = ref('');
const currentPage = ref(1);
const pageSize = ref(20);
const selectedStaff = ref([]);
const showAddStaffDialog = ref(false);
const showStaffDetailDialog = ref(false);
const currentStaff = ref(null);
const activeTab = ref('basic');

const staff = ref([
  {
    id: 1,
    name: '張小明',
    employeeId: 'EMP001',
    department: 'service',
    position: '服務員',
    phone: '0912345678',
    email: 'zhang@restaurant.com',
    shift: 'morning',
    hireDate: new Date('2024-01-15'),
    status: 'active',
    isOnDuty: true,
    salary: 35000,
    avatar: null
  },
  {
    id: 2,
    name: '李小華',
    employeeId: 'EMP002',
    department: 'kitchen',
    position: '廚師',
    phone: '0923456789',
    email: 'li@restaurant.com',
    shift: 'evening',
    hireDate: new Date('2024-02-01'),
    status: 'active',
    isOnDuty: false,
    salary: 45000,
    avatar: null
  }
]);

const attendanceRecords = ref([
  {
    date: '2024-12-20',
    checkIn: '09:00',
    checkOut: '18:00',
    workHours: 8,
    status: 'normal'
  },
  {
    date: '2024-12-19',
    checkIn: '09:15',
    checkOut: '18:00',
    workHours: 7.75,
    status: 'late'
  }
]);

const newStaffForm = reactive({
  name: '',
  employeeId: '',
  department: '',
  position: '',
  phone: '',
  email: '',
  shift: '',
  hireDate: null,
  salary: 30000,
  notes: ''
});

const staffRules = {
  name: [
    { required: true, message: '請輸入員工姓名', trigger: 'blur' }
  ],
  employeeId: [
    { required: true, message: '請輸入工號', trigger: 'blur' }
  ],
  department: [
    { required: true, message: '請選擇部門', trigger: 'change' }
  ],
  position: [
    { required: true, message: '請輸入職位', trigger: 'blur' }
  ],
  phone: [
    { required: true, message: '請輸入聯絡電話', trigger: 'blur' }
  ],
  shift: [
    { required: true, message: '請選擇班別', trigger: 'change' }
  ],
  hireDate: [
    { required: true, message: '請選擇到職日期', trigger: 'change' }
  ]
};

// 計算屬性
const staffStats = computed(() => {
  const stats = {
    total: staff.value.length,
    active: 0,
    onDuty: 0,
    onLeave: 0
  };
  
  staff.value.forEach(member => {
    if (member.status === 'active') {
      stats.active++;
    }
    if (member.isOnDuty) {
      stats.onDuty++;
    }
    // 這裡可以添加請假邏輯
  });
  
  return stats;
});

const attendanceStats = computed(() => {
  return {
    workDays: 20,
    leaveDays: 2,
    overtimeHours: 15
  };
});

const filteredStaff = computed(() => {
  let filtered = staff.value;
  
  if (departmentFilter.value) {
    filtered = filtered.filter(member => member.department === departmentFilter.value);
  }
  
  if (statusFilter.value) {
    filtered = filtered.filter(member => member.status === statusFilter.value);
  }
  
  if (shiftFilter.value) {
    filtered = filtered.filter(member => member.shift === shiftFilter.value);
  }
  
  if (searchQuery.value) {
    filtered = filtered.filter(member => 
      member.name.includes(searchQuery.value) || 
      member.employeeId.includes(searchQuery.value)
    );
  }
  
  return filtered;
});

const totalStaff = computed(() => filteredStaff.value.length);

// 方法
const getDepartmentText = (department) => {
  const departmentMap = {
    service: '外場服務',
    kitchen: '內場廚房',
    management: '管理職',
    cleaning: '清潔維護'
  };
  return departmentMap[department] || department;
};

const getShiftText = (shift) => {
  const shiftMap = {
    morning: '早班',
    evening: '晚班',
    full_day: '全天'
  };
  return shiftMap[shift] || shift;
};

const getStatusText = (status) => {
  const statusMap = {
    active: '在職',
    inactive: '離職',
    probation: '試用期'
  };
  return statusMap[status] || status;
};

const getStatusTagType = (status) => {
  const typeMap = {
    active: 'success',
    inactive: 'danger',
    probation: 'warning'
  };
  return typeMap[status] || 'info';
};

const getAttendanceStatusType = (status) => {
  const typeMap = {
    normal: 'success',
    late: 'warning',
    absent: 'danger',
    leave: 'info'
  };
  return typeMap[status] || 'info';
};

const getAttendanceStatusText = (status) => {
  const textMap = {
    normal: '正常',
    late: '遲到',
    absent: '缺勤',
    leave: '請假'
  };
  return textMap[status] || status;
};

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('zh-TW');
};

const handleSelectionChange = (selection) => {
  selectedStaff.value = selection;
};

const viewStaff = (staffMember) => {
  currentStaff.value = staffMember;
  activeTab.value = 'basic';
  showStaffDetailDialog.value = true;
};

const editStaff = (staffMember) => {
  // 實作編輯員工邏輯
  ElMessage.info('編輯功能開發中');
};

const viewSchedule = (staffMember) => {
  router.push(`/restaurant-admin/staff/schedule/${staffMember.id}`);
};

const handleStaffAction = (command) => {
  const { action, staff } = command;
  
  switch (action) {
    case 'permissions':
      ElMessage.info('權限設定功能開發中');
      break;
    case 'attendance':
      currentStaff.value = staff;
      activeTab.value = 'attendance';
      showStaffDetailDialog.value = true;
      break;
    case 'deactivate':
      deactivateStaff(staff);
      break;
  }
};

const addStaff = async () => {
  try {
    const newStaffMember = {
      id: Date.now(),
      ...newStaffForm,
      status: 'probation',
      isOnDuty: false,
      avatar: null
    };
    
    staff.value.push(newStaffMember);
    showAddStaffDialog.value = false;
    
    // 重置表單
    Object.assign(newStaffForm, {
      name: '',
      employeeId: '',
      department: '',
      position: '',
      phone: '',
      email: '',
      shift: '',
      hireDate: null,
      salary: 30000,
      notes: ''
    });
    
    ElMessage.success('員工新增成功');
  } catch (error) {
    ElMessage.error('新增失敗');
  }
};

const deactivateStaff = async (staffMember) => {
  try {
    await ElMessageBox.confirm('確定要停用此員工帳戶嗎？', '確認停用', {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning'
    });
    
    staffMember.status = 'inactive';
    staffMember.isOnDuty = false;
    ElMessage.success(`${staffMember.name} 帳戶已停用`);
  } catch (error) {
    // 用戶取消操作
  }
};

const batchSchedule = () => {
  ElMessage.info('批量排班功能開發中');
};

const batchExport = () => {
  ElMessage.info('批量匯出功能開發中');
};

const exportStaffData = () => {
  ElMessage.info('匯出功能開發中');
};

// 生命週期
onMounted(() => {
  // 初始化數據
});
</script>

<style scoped>
.staff-management {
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

.staff-stats {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
  margin-bottom: 24px;
}

.stat-card {
  background: white;
  padding: 20px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  gap: 16px;
}

.stat-card.total .stat-icon {
  background: #409EFF;
}

.stat-card.active .stat-icon {
  background: #67C23A;
}

.stat-card.on-duty .stat-icon {
  background: #E6A23C;
}

.stat-card.on-leave .stat-icon {
  background: #F56C6C;
}

.stat-icon {
  width: 50px;
  height: 50px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 20px;
}

.stat-content {
  flex: 1;
}

.stat-number {
  font-size: 28px;
  font-weight: 700;
  color: #333;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 14px;
  color: #666;
}

.filters-section {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: white;
  padding: 16px 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
}

.filters-left {
  display: flex;
  gap: 12px;
}

.staff-table {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 24px;
}

.staff-info {
  display: flex;
  align-items: center;
  gap: 12px;
}

.staff-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  overflow: hidden;
  background: #f0f0f0;
  display: flex;
  align-items: center;
  justify-content: center;
}

.staff-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.staff-avatar i {
  color: #ccc;
  font-size: 18px;
}

.staff-details {
  flex: 1;
}

.staff-name {
  font-weight: 600;
  color: #333;
  margin-bottom: 2px;
}

.staff-id {
  font-size: 12px;
  color: #666;
}

.work-status {
  display: flex;
  align-items: center;
}

.pagination-container {
  display: flex;
  justify-content: center;
  margin-top: 24px;
}

.batch-actions {
  position: fixed;
  bottom: 24px;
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

.selected-info {
  font-weight: 600;
  color: #333;
}

.batch-buttons {
  display: flex;
  gap: 8px;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
}

.staff-detail {
  padding: 16px 0;
}

.detail-section {
  padding: 16px 0;
}

.staff-profile {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 24px;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.profile-avatar {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  overflow: hidden;
  background: #f0f0f0;
  display: flex;
  align-items: center;
  justify-content: center;
}

.profile-avatar img {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.profile-avatar i {
  color: #ccc;
  font-size: 32px;
}

.profile-info h3 {
  color: #333;
  margin-bottom: 4px;
}

.profile-info p {
  color: #666;
  margin: 0;
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
  gap: 16px;
}

.info-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 12px 0;
  border-bottom: 1px solid #f0f0f0;
}

.info-item label {
  font-weight: 500;
  color: #666;
}

.attendance-section {
  padding: 16px 0;
}

.attendance-summary {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 20px;
  margin-bottom: 24px;
}

.summary-item {
  text-align: center;
  padding: 20px;
  background: #f8f9fa;
  border-radius: 8px;
}

.summary-number {
  font-size: 32px;
  font-weight: 700;
  color: #409EFF;
  margin-bottom: 4px;
}

.summary-label {
  font-size: 14px;
  color: #666;
}

.schedule-section {
  padding: 16px 0;
  text-align: center;
  color: #666;
}

@media (max-width: 768px) {
  .staff-management {
    padding: 16px;
  }
  
  .page-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 16px;
  }
  
  .staff-stats {
    grid-template-columns: repeat(2, 1fr);
  }
  
  .filters-section {
    flex-direction: column;
    gap: 16px;
  }
  
  .filters-left {
    flex-direction: column;
    width: 100%;
  }
  
  .form-row {
    grid-template-columns: 1fr;
  }
  
  .attendance-summary {
    grid-template-columns: 1fr;
  }
  
  .info-grid {
    grid-template-columns: 1fr;
  }
}
</style>