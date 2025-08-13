<template>
  <div class="table-management">
    <!-- 頁面標題 -->
    <div class="page-header">
      <div class="header-left">
        <h1 class="page-title">桌位管理</h1>
        <p class="page-description">管理餐廳桌位配置和狀態</p>
      </div>
      <div class="header-actions">
        <el-button @click="showLayoutEditor = true">
          <i class="fas fa-edit me-2"></i>
          編輯佈局
        </el-button>
        <el-button type="primary" @click="showAddTableDialog = true">
          <i class="fas fa-plus me-2"></i>
          新增桌位
        </el-button>
      </div>
    </div>

    <!-- 桌位統計 -->
    <div class="table-stats">
      <div class="stat-card available">
        <div class="stat-icon">
          <i class="fas fa-check-circle"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ tableStats.available }}</div>
          <div class="stat-label">空閒桌位</div>
        </div>
      </div>
      
      <div class="stat-card occupied">
        <div class="stat-icon">
          <i class="fas fa-users"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ tableStats.occupied }}</div>
          <div class="stat-label">使用中</div>
        </div>
      </div>
      
      <div class="stat-card reserved">
        <div class="stat-icon">
          <i class="fas fa-calendar-check"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ tableStats.reserved }}</div>
          <div class="stat-label">已預約</div>
        </div>
      </div>
      
      <div class="stat-card maintenance">
        <div class="stat-icon">
          <i class="fas fa-tools"></i>
        </div>
        <div class="stat-content">
          <div class="stat-number">{{ tableStats.maintenance }}</div>
          <div class="stat-label">維護中</div>
        </div>
      </div>
    </div>

    <!-- 桌位視圖切換 -->
    <div class="view-controls">
      <div class="view-tabs">
        <el-button 
          :type="currentView === 'layout' ? 'primary' : ''"
          @click="currentView = 'layout'"
        >
          <i class="fas fa-th me-2"></i>
          佈局視圖
        </el-button>
        <el-button 
          :type="currentView === 'list' ? 'primary' : ''"
          @click="currentView = 'list'"
        >
          <i class="fas fa-list me-2"></i>
          列表視圖
        </el-button>
      </div>
      
      <div class="view-filters">
        <el-select v-model="statusFilter" placeholder="篩選狀態" style="width: 150px">
          <el-option label="全部狀態" value="" />
          <el-option label="空閒" value="available" />
          <el-option label="使用中" value="occupied" />
          <el-option label="已預約" value="reserved" />
          <el-option label="維護中" value="maintenance" />
        </el-select>
        
        <el-select v-model="areaFilter" placeholder="篩選區域" style="width: 150px">
          <el-option label="全部區域" value="" />
          <el-option label="A區" value="A" />
          <el-option label="B區" value="B" />
          <el-option label="C區" value="C" />
          <el-option label="包廂區" value="VIP" />
        </el-select>
      </div>
    </div>

    <!-- 佈局視圖 -->
    <div v-if="currentView === 'layout'" class="layout-view">
      <div class="restaurant-layout">
        <div class="layout-grid">
          <div 
            v-for="table in filteredTables" 
            :key="table.id"
            class="table-item"
            :class="[table.status, table.shape]"
            :style="getTablePosition(table)"
            @click="selectTable(table)"
          >
            <div class="table-number">{{ table.number }}</div>
            <div class="table-capacity">{{ table.capacity }}人</div>
            <div class="table-status-indicator" :class="table.status"></div>
            
            <!-- 預約資訊 -->
            <div v-if="table.reservation" class="reservation-info">
              <div class="reservation-time">{{ table.reservation.time }}</div>
              <div class="reservation-customer">{{ table.reservation.customerName }}</div>
            </div>
          </div>
        </div>
        
        <!-- 圖例 -->
        <div class="layout-legend">
          <h4>狀態圖例</h4>
          <div class="legend-items">
            <div class="legend-item">
              <div class="legend-color available"></div>
              <span>空閒</span>
            </div>
            <div class="legend-item">
              <div class="legend-color occupied"></div>
              <span>使用中</span>
            </div>
            <div class="legend-item">
              <div class="legend-color reserved"></div>
              <span>已預約</span>
            </div>
            <div class="legend-item">
              <div class="legend-color maintenance"></div>
              <span>維護中</span>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- 列表視圖 -->
    <div v-if="currentView === 'list'" class="list-view">
      <el-table :data="filteredTables" style="width: 100%">
        <el-table-column prop="number" label="桌號" width="100" />
        
        <el-table-column prop="area" label="區域" width="80" />
        
        <el-table-column prop="capacity" label="容納人數" width="100" />
        
        <el-table-column prop="shape" label="桌型" width="100">
          <template #default="scope">
            {{ getShapeText(scope.row.shape) }}
          </template>
        </el-table-column>
        
        <el-table-column prop="status" label="狀態" width="120">
          <template #default="scope">
            <el-tag :type="getStatusTagType(scope.row.status)">
              {{ getStatusText(scope.row.status) }}
            </el-tag>
          </template>
        </el-table-column>
        
        <el-table-column label="當前使用" min-width="200">
          <template #default="scope">
            <div v-if="scope.row.reservation" class="current-usage">
              <div class="usage-info">
                <span class="customer-name">{{ scope.row.reservation.customerName }}</span>
                <span class="party-size">({{ scope.row.reservation.partySize }}人)</span>
              </div>
              <div class="usage-time">{{ scope.row.reservation.time }} - {{ scope.row.reservation.endTime }}</div>
            </div>
            <span v-else class="no-usage">無</span>
          </template>
        </el-table-column>
        
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="scope">
            <el-button 
              link
              @click="editTable(scope.row)"
            >
              編輯
            </el-button>
            
            <el-button 
              v-if="scope.row.status === 'available'"
              link
              @click="setTableMaintenance(scope.row)"
            >
              維護
            </el-button>
            
            <el-button 
              v-if="scope.row.status === 'maintenance'"
              link
              @click="setTableAvailable(scope.row)"
              class="text-success"
            >
              恢復
            </el-button>
            
            <el-button 
              v-if="scope.row.status === 'occupied'"
              link
              @click="clearTable(scope.row)"
              class="text-warning"
            >
              清桌
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!-- 選中桌位詳情 -->
    <el-drawer
      v-model="showTableDetail"
      :title="`桌位 ${selectedTable?.number} 詳情`"
      direction="rtl"
      size="400px"
    >
      <div v-if="selectedTable" class="table-detail">
        <div class="detail-section">
          <h4>基本資訊</h4>
          <div class="info-grid">
            <div class="info-item">
              <label>桌號</label>
              <span>{{ selectedTable.number }}</span>
            </div>
            <div class="info-item">
              <label>區域</label>
              <span>{{ selectedTable.area }}區</span>
            </div>
            <div class="info-item">
              <label>容納人數</label>
              <span>{{ selectedTable.capacity }}人</span>
            </div>
            <div class="info-item">
              <label>桌型</label>
              <span>{{ getShapeText(selectedTable.shape) }}</span>
            </div>
            <div class="info-item">
              <label>狀態</label>
              <el-tag :type="getStatusTagType(selectedTable.status)">
                {{ getStatusText(selectedTable.status) }}
              </el-tag>
            </div>
          </div>
        </div>

        <div v-if="selectedTable.reservation" class="detail-section">
          <h4>當前預約</h4>
          <div class="reservation-detail">
            <div class="reservation-customer">
              <i class="fas fa-user me-2"></i>
              {{ selectedTable.reservation.customerName }}
            </div>
            <div class="reservation-time">
              <i class="fas fa-clock me-2"></i>
              {{ selectedTable.reservation.time }} - {{ selectedTable.reservation.endTime }}
            </div>
            <div class="reservation-party">
              <i class="fas fa-users me-2"></i>
              {{ selectedTable.reservation.partySize }}人
            </div>
          </div>
        </div>

        <div class="detail-section">
          <h4>今日預約</h4>
          <div class="today-reservations">
            <div 
              v-for="reservation in getTodayReservations(selectedTable.id)" 
              :key="reservation.id"
              class="reservation-item"
            >
              <div class="reservation-time">{{ reservation.time }}</div>
              <div class="reservation-info">
                <div class="customer-name">{{ reservation.customerName }}</div>
                <div class="party-size">{{ reservation.partySize }}人</div>
              </div>
              <el-tag :type="getReservationStatusType(reservation.status)" size="small">
                {{ getReservationStatusText(reservation.status) }}
              </el-tag>
            </div>
          </div>
        </div>

        <div class="detail-actions">
          <el-button @click="editTable(selectedTable)" style="width: 100%">
            編輯桌位
          </el-button>
          
          <el-button 
            v-if="selectedTable.status === 'available'"
            @click="setTableMaintenance(selectedTable)"
            style="width: 100%"
          >
            設為維護
          </el-button>
          
          <el-button 
            v-if="selectedTable.status === 'maintenance'"
            @click="setTableAvailable(selectedTable)"
            type="success"
            style="width: 100%"
          >
            恢復使用
          </el-button>
          
          <el-button 
            v-if="selectedTable.status === 'occupied'"
            @click="clearTable(selectedTable)"
            type="warning"
            style="width: 100%"
          >
            清理桌位
          </el-button>
        </div>
      </div>
    </el-drawer>

    <!-- 新增桌位對話框 -->
    <el-dialog
      v-model="showAddTableDialog"
      title="新增桌位"
      width="500px"
    >
      <el-form :model="newTableForm" :rules="tableRules" ref="tableFormRef" label-width="100px">
        <el-form-item label="桌號" prop="number">
          <el-input v-model="newTableForm.number" placeholder="例如：A01" />
        </el-form-item>
        
        <el-form-item label="區域" prop="area">
          <el-select v-model="newTableForm.area" placeholder="選擇區域">
            <el-option label="A區" value="A" />
            <el-option label="B區" value="B" />
            <el-option label="C區" value="C" />
            <el-option label="包廂區" value="VIP" />
          </el-select>
        </el-form-item>
        
        <el-form-item label="容納人數" prop="capacity">
          <el-input-number v-model="newTableForm.capacity" :min="1" :max="20" />
        </el-form-item>
        
        <el-form-item label="桌型" prop="shape">
          <el-select v-model="newTableForm.shape" placeholder="選擇桌型">
            <el-option label="圓桌" value="round" />
            <el-option label="方桌" value="square" />
            <el-option label="長桌" value="rectangle" />
          </el-select>
        </el-form-item>
        
        <el-form-item label="位置">
          <div class="position-inputs">
            <el-input-number v-model="newTableForm.x" placeholder="X座標" />
            <el-input-number v-model="newTableForm.y" placeholder="Y座標" />
          </div>
        </el-form-item>
      </el-form>
      
      <template #footer>
        <el-button @click="showAddTableDialog = false">取消</el-button>
        <el-button type="primary" @click="addTable">新增桌位</el-button>
      </template>
    </el-dialog>

    <!-- 編輯桌位對話框 -->
    <el-dialog
      v-model="showEditTableDialog"
      title="編輯桌位"
      width="500px"
    >
      <el-form :model="editTableForm" :rules="tableRules" ref="editTableFormRef" label-width="100px">
        <el-form-item label="桌號" prop="number">
          <el-input v-model="editTableForm.number" />
        </el-form-item>
        
        <el-form-item label="區域" prop="area">
          <el-select v-model="editTableForm.area">
            <el-option label="A區" value="A" />
            <el-option label="B區" value="B" />
            <el-option label="C區" value="C" />
            <el-option label="包廂區" value="VIP" />
          </el-select>
        </el-form-item>
        
        <el-form-item label="容納人數" prop="capacity">
          <el-input-number v-model="editTableForm.capacity" :min="1" :max="20" />
        </el-form-item>
        
        <el-form-item label="桌型" prop="shape">
          <el-select v-model="editTableForm.shape">
            <el-option label="圓桌" value="round" />
            <el-option label="方桌" value="square" />
            <el-option label="長桌" value="rectangle" />
          </el-select>
        </el-form-item>
      </el-form>
      
      <template #footer>
        <el-button @click="showEditTableDialog = false">取消</el-button>
        <el-button type="danger" @click="deleteTable">刪除桌位</el-button>
        <el-button type="primary" @click="updateTable">儲存變更</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue';
import { ElButton, ElSelect, ElOption, ElTag, ElTable, ElTableColumn, ElDrawer, ElDialog, ElForm, ElFormItem, ElInput, ElInputNumber, ElMessage, ElMessageBox } from 'element-plus';

// 響應式資料
const currentView = ref('layout');
const statusFilter = ref('');
const areaFilter = ref('');
const showTableDetail = ref(false);
const showAddTableDialog = ref(false);
const showEditTableDialog = ref(false);
const showLayoutEditor = ref(false);
const selectedTable = ref(null);

const tables = ref([
  {
    id: 1,
    number: 'A01',
    area: 'A',
    capacity: 4,
    shape: 'round',
    status: 'occupied',
    x: 100,
    y: 100,
    reservation: {
      customerName: '張小明',
      partySize: 4,
      time: '12:00',
      endTime: '14:00'
    }
  },
  {
    id: 2,
    number: 'A02',
    area: 'A',
    capacity: 4,
    shape: 'round',
    status: 'available',
    x: 200,
    y: 100
  },
  {
    id: 3,
    number: 'B01',
    area: 'B',
    capacity: 2,
    shape: 'square',
    status: 'reserved',
    x: 100,
    y: 200,
    reservation: {
      customerName: '李小華',
      partySize: 2,
      time: '18:00',
      endTime: '20:00'
    }
  },
  {
    id: 4,
    number: 'C01',
    area: 'C',
    capacity: 6,
    shape: 'rectangle',
    status: 'maintenance',
    x: 300,
    y: 150
  }
]);

const todayReservations = ref([
  {
    id: 1,
    tableId: 1,
    customerName: '張小明',
    partySize: 4,
    time: '12:00',
    status: 'checked_in'
  },
  {
    id: 2,
    tableId: 1,
    customerName: '王大同',
    partySize: 3,
    time: '19:00',
    status: 'confirmed'
  },
  {
    id: 3,
    tableId: 3,
    customerName: '李小華',
    partySize: 2,
    time: '18:00',
    status: 'confirmed'
  }
]);

const newTableForm = reactive({
  number: '',
  area: '',
  capacity: 4,
  shape: '',
  x: 0,
  y: 0
});

const editTableForm = reactive({
  number: '',
  area: '',
  capacity: 4,
  shape: ''
});

const tableRules = {
  number: [
    { required: true, message: '請輸入桌號', trigger: 'blur' }
  ],
  area: [
    { required: true, message: '請選擇區域', trigger: 'change' }
  ],
  capacity: [
    { required: true, message: '請輸入容納人數', trigger: 'blur' }
  ],
  shape: [
    { required: true, message: '請選擇桌型', trigger: 'change' }
  ]
};

// 計算屬性
const tableStats = computed(() => {
  const stats = {
    available: 0,
    occupied: 0,
    reserved: 0,
    maintenance: 0
  };
  
  tables.value.forEach(table => {
    stats[table.status]++;
  });
  
  return stats;
});

const filteredTables = computed(() => {
  let filtered = tables.value;
  
  if (statusFilter.value) {
    filtered = filtered.filter(table => table.status === statusFilter.value);
  }
  
  if (areaFilter.value) {
    filtered = filtered.filter(table => table.area === areaFilter.value);
  }
  
  return filtered;
});

// 方法
const getTablePosition = (table) => {
  return {
    left: `${table.x}px`,
    top: `${table.y}px`
  };
};

const getShapeText = (shape) => {
  const shapeMap = {
    round: '圓桌',
    square: '方桌',
    rectangle: '長桌'
  };
  return shapeMap[shape] || shape;
};

const getStatusText = (status) => {
  const statusMap = {
    available: '空閒',
    occupied: '使用中',
    reserved: '已預約',
    maintenance: '維護中'
  };
  return statusMap[status] || status;
};

const getStatusTagType = (status) => {
  const typeMap = {
    available: 'success',
    occupied: 'danger',
    reserved: 'warning',
    maintenance: 'info'
  };
  return typeMap[status] || 'info';
};

const getReservationStatusType = (status) => {
  const typeMap = {
    confirmed: 'warning',
    checked_in: 'success',
    completed: 'info',
    cancelled: 'danger'
  };
  return typeMap[status] || 'info';
};

const getReservationStatusText = (status) => {
  const textMap = {
    confirmed: '已確認',
    checked_in: '已報到',
    completed: '已完成',
    cancelled: '已取消'
  };
  return textMap[status] || status;
};

const selectTable = (table) => {
  selectedTable.value = table;
  showTableDetail.value = true;
};

const getTodayReservations = (tableId) => {
  return todayReservations.value.filter(reservation => reservation.tableId === tableId);
};

const editTable = (table) => {
  Object.assign(editTableForm, {
    number: table.number,
    area: table.area,
    capacity: table.capacity,
    shape: table.shape
  });
  selectedTable.value = table;
  showEditTableDialog.value = true;
  showTableDetail.value = false;
};

const addTable = async () => {
  try {
    const newTable = {
      id: Date.now(),
      ...newTableForm,
      status: 'available'
    };
    
    tables.value.push(newTable);
    showAddTableDialog.value = false;
    
    // 重置表單
    Object.assign(newTableForm, {
      number: '',
      area: '',
      capacity: 4,
      shape: '',
      x: 0,
      y: 0
    });
    
    ElMessage.success('桌位新增成功');
  } catch (error) {
    ElMessage.error('新增失敗');
  }
};

const updateTable = async () => {
  try {
    Object.assign(selectedTable.value, editTableForm);
    showEditTableDialog.value = false;
    ElMessage.success('桌位更新成功');
  } catch (error) {
    ElMessage.error('更新失敗');
  }
};

const deleteTable = async () => {
  try {
    await ElMessageBox.confirm('確定要刪除此桌位嗎？', '確認刪除', {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning'
    });
    
    const index = tables.value.findIndex(table => table.id === selectedTable.value.id);
    if (index > -1) {
      tables.value.splice(index, 1);
    }
    
    showEditTableDialog.value = false;
    ElMessage.success('桌位刪除成功');
  } catch (error) {
    // 用戶取消刪除
  }
};

const setTableMaintenance = (table) => {
  table.status = 'maintenance';
  ElMessage.success(`桌位 ${table.number} 已設為維護狀態`);
};

const setTableAvailable = (table) => {
  table.status = 'available';
  ElMessage.success(`桌位 ${table.number} 已恢復使用`);
};

const clearTable = async (table) => {
  try {
    await ElMessageBox.confirm('確定要清理此桌位嗎？', '確認清理', {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning'
    });
    
    table.status = 'available';
    table.reservation = null;
    ElMessage.success(`桌位 ${table.number} 已清理完成`);
  } catch (error) {
    // 用戶取消清理
  }
};

// 生命週期
onMounted(() => {
  // 初始化數據
});
</script>

<style scoped>
.table-management {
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

.table-stats {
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

.stat-card.available .stat-icon {
  background: #67C23A;
}

.stat-card.occupied .stat-icon {
  background: #F56C6C;
}

.stat-card.reserved .stat-icon {
  background: #E6A23C;
}

.stat-card.maintenance .stat-icon {
  background: #909399;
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

.view-controls {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: white;
  padding: 16px 24px;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  margin-bottom: 24px;
}

.view-tabs {
  display: flex;
  gap: 8px;
}

.view-filters {
  display: flex;
  gap: 12px;
}

.layout-view {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 24px;
}

.restaurant-layout {
  display: flex;
  gap: 24px;
}

.layout-grid {
  flex: 1;
  position: relative;
  min-height: 500px;
  background: #f8f9fa;
  border-radius: 8px;
  border: 2px dashed #ddd;
}

.table-item {
  position: absolute;
  width: 80px;
  height: 80px;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  transition: all 0.2s ease;
  border: 2px solid transparent;
}

.table-item:hover {
  transform: scale(1.05);
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
}

.table-item.available {
  background: #f0f9ff;
  border-color: #67C23A;
}

.table-item.occupied {
  background: #fef0f0;
  border-color: #F56C6C;
}

.table-item.reserved {
  background: #fff7e6;
  border-color: #E6A23C;
}

.table-item.maintenance {
  background: #f5f5f5;
  border-color: #909399;
}

.table-item.round {
  border-radius: 50%;
}

.table-item.rectangle {
  width: 100px;
  height: 60px;
}

.table-number {
  font-weight: 600;
  color: #333;
  font-size: 14px;
}

.table-capacity {
  font-size: 10px;
  color: #666;
}

.table-status-indicator {
  position: absolute;
  top: -4px;
  right: -4px;
  width: 12px;
  height: 12px;
  border-radius: 50%;
}

.table-status-indicator.available {
  background: #67C23A;
}

.table-status-indicator.occupied {
  background: #F56C6C;
}

.table-status-indicator.reserved {
  background: #E6A23C;
}

.table-status-indicator.maintenance {
  background: #909399;
}

.reservation-info {
  position: absolute;
  bottom: -30px;
  left: 50%;
  transform: translateX(-50%);
  background: rgba(0, 0, 0, 0.8);
  color: white;
  padding: 4px 8px;
  border-radius: 4px;
  font-size: 10px;
  white-space: nowrap;
}

.layout-legend {
  width: 200px;
}

.layout-legend h4 {
  color: #333;
  margin-bottom: 16px;
}

.legend-items {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.legend-item {
  display: flex;
  align-items: center;
  gap: 8px;
}

.legend-color {
  width: 16px;
  height: 16px;
  border-radius: 4px;
}

.legend-color.available {
  background: #67C23A;
}

.legend-color.occupied {
  background: #F56C6C;
}

.legend-color.reserved {
  background: #E6A23C;
}

.legend-color.maintenance {
  background: #909399;
}

.list-view {
  background: white;
  border-radius: 12px;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  padding: 24px;
}

.current-usage {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.usage-info {
  display: flex;
  align-items: center;
  gap: 8px;
}

.customer-name {
  font-weight: 600;
  color: #333;
}

.party-size {
  color: #666;
  font-size: 12px;
}

.usage-time {
  font-size: 12px;
  color: #999;
}

.no-usage {
  color: #999;
}

.clear-btn {
  color: #E6A23C;
}

.restore-btn {
  color: #67C23A;
}

.table-detail {
  padding: 16px 0;
}

.detail-section {
  margin-bottom: 24px;
}

.detail-section h4 {
  color: #333;
  margin-bottom: 16px;
  font-size: 16px;
}

.info-grid {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.info-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
  border-bottom: 1px solid #f0f0f0;
}

.info-item label {
  font-weight: 500;
  color: #666;
}

.reservation-detail {
  background: #f8f9fa;
  padding: 16px;
  border-radius: 8px;
}

.reservation-customer,
.reservation-time,
.reservation-party {
  display: flex;
  align-items: center;
  margin-bottom: 8px;
  color: #333;
}

.today-reservations {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.reservation-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  background: #f8f9fa;
  border-radius: 6px;
}

.reservation-time {
  font-weight: 600;
  color: #333;
  min-width: 60px;
}

.reservation-info {
  flex: 1;
}

.detail-actions {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.position-inputs {
  display: flex;
  gap: 12px;
}

@media (max-width: 768px) {
  .table-management {
    padding: 16px;
  }
  
  .page-header {
    flex-direction: column;
    align-items: flex-start;
    gap: 16px;
  }
  
  .table-stats {
    grid-template-columns: repeat(2, 1fr);
  }
  
  .view-controls {
    flex-direction: column;
    gap: 16px;
  }
  
  .restaurant-layout {
    flex-direction: column;
  }
  
  .layout-grid {
    min-height: 300px;
  }
  
  .view-filters {
    flex-direction: column;
    width: 100%;
  }
}
</style>