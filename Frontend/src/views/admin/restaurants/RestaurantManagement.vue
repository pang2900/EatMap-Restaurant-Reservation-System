<template>
  <div class="management-page">
    <h2>餐廳管理</h2>

    <!-- 篩選區域 -->
    <el-form :inline="true" :model="filters" class="filter-form">
      <el-form-item label="餐廳名稱">
        <el-input v-model="filters.name" placeholder="按名稱搜索餐廳" clearable></el-input>
      </el-form-item>
      <el-form-item label="狀態">
        <el-select v-model="filters.status" placeholder="所有狀態" clearable>
          <el-option label="營業中" value="active"></el-option>
          <el-option label="休息中" value="inactive"></el-option>
          <el-option label="待審核" value="pending"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="applyFilters">篩選</el-button>
      </el-form-item>
    </el-form>

    <!-- 餐廳列表 -->
    <el-table :data="paginatedRestaurants" style="width: 100%" border>
      <el-table-column prop="id" label="ID" width="80"></el-table-column>
      <el-table-column prop="name" label="餐廳名稱"></el-table-column>
      <el-table-column prop="owner" label="經營者"></el-table-column>
      <el-table-column prop="joinDate" label="註冊日期" width="120"></el-table-column>
      <el-table-column label="狀態" width="100">
        <template #default="scope">
          <el-tag :type="getStatusTagType(scope.row.status)">{{ getStatusText(scope.row.status) }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="180">
        <template #default="scope">
          <el-button size="small" @click="handleEdit(scope.row)">編輯</el-button>
          <el-button size="small" type="danger" @click="handleDelete(scope.row)">刪除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <!-- 分頁控制 -->
    <div class="pagination-container">
      <el-pagination
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        v-model:current-page="currentPage"
        v-model:page-size="itemsPerPage"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="totalRestaurants"
      >
      </el-pagination>
    </div>

    <!-- 編輯餐廳對話框 -->
    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="500px">
      <el-form :model="currentRestaurant" label-width="100px">
        <el-form-item label="餐廳名稱">
          <el-input v-model="currentRestaurant.name"></el-input>
        </el-form-item>
        <el-form-item label="經營者">
          <el-input v-model="currentRestaurant.owner"></el-input>
        </el-form-item>
        <el-form-item label="狀態">
          <el-select v-model="currentRestaurant.status" placeholder="選擇狀態">
            <el-option label="營業中" value="active"></el-option>
            <el-option label="休息中" value="inactive"></el-option>
            <el-option label="待審核" value="pending"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="saveRestaurant">保存</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import { adminFetchRestaurants, updateRestaurant, deleteRestaurant } from '@/api/restaurant';

const restaurants = ref([]);
const totalRestaurants = ref(0);
const loading = ref(false);

const filters = ref({
  name: '',
  status: '',
});

const currentPage = ref(1);
const itemsPerPage = ref(10);

const fetchRestaurantData = async () => {
  loading.value = true;
  try {
    const params = {
      page: currentPage.value,
      pageSize: itemsPerPage.value,
      name: filters.value.name,
      status: filters.value.status,
    };
    const response = await adminFetchRestaurants(params);
    restaurants.value = response.data.items; // API returns { items: [], totalCount: N }
    totalRestaurants.value = response.data.totalCount; // API returns { items: [], totalCount: N }
  } catch (error) {
    console.error('Error fetching restaurants:', error);
    ElMessage.error('獲取餐廳數據失敗');
  } finally {
    loading.value = false;
  }
};

const applyFilters = () => {
  currentPage.value = 1;
  fetchRestaurantData();
};

const paginatedRestaurants = computed(() => restaurants.value);

const handleSizeChange = (val) => {
  itemsPerPage.value = val;
  currentPage.value = 1;
  fetchRestaurantData();
};

const handleCurrentChange = (val) => {
  currentPage.value = val;
  fetchRestaurantData();
};

const getStatusTagType = (status) => {
  switch (status) {
    case 'active': return 'success';
    case 'inactive': return 'info';
    case 'pending': return 'warning';
    default: return '';
  }
};

const getStatusText = (status) => {
  switch (status) {
    case 'active': return '營業中';
    case 'inactive': return '休息中';
    case 'pending': return '待審核';
    default: return '';
  }
};

const dialogVisible = ref(false);
const dialogTitle = ref('編輯餐廳');
const currentRestaurant = ref({});

const handleEdit = (row) => {
  currentRestaurant.value = { ...row };
  dialogTitle.value = `編輯餐廳: ${row.name}`;
  dialogVisible.value = true;
};

const saveRestaurant = async () => {
  try {
    await updateRestaurant(currentRestaurant.value.id, currentRestaurant.value);
    ElMessage.success('餐廳信息已保存');
    dialogVisible.value = false;
    fetchRestaurantData(); // Refresh data after save
  } catch (error) {
    console.error('Error saving restaurant:', error);
    ElMessage.error('保存失敗');
  }
};

const handleDelete = (row) => {
  ElMessageBox.confirm(
    `確定要刪除餐廳 "${row.name}" 嗎？`,
    '警告',
    {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning',
    }
  )
    .then(async () => {
      try {
        await deleteRestaurant(row.id);
        ElMessage.success('餐廳已刪除');
        fetchRestaurantData(); // Refresh data after delete
      } catch (error) {
        console.error('Error deleting restaurant:', error);
        ElMessage.error('刪除失敗');
      }
    })
    .catch(() => {
      ElMessage.info('已取消刪除');
    });
};

onMounted(() => {
  fetchRestaurantData();
});
</script>

<style scoped>
.management-page {
  padding: 20px;
}
.filter-form {
  margin-bottom: 20px;
}
.pagination-container {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}
</style>