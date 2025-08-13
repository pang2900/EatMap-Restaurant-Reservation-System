<template>
  <div class="management-page">
    <h2>會員管理</h2>

    <!-- 篩選區域 -->
    <el-form :inline="true" :model="filters" class="filter-form">
      <el-form-item label="姓名/Email">
        <el-input v-model="filters.name" placeholder="按姓名或Email搜索" clearable></el-input>
      </el-form-item>
      <el-form-item label="會員等級">
        <el-select v-model="filters.level" placeholder="所有等級" clearable>
          <el-option label="銅級" value="bronze"></el-option>
          <el-option label="銀級" value="silver"></el-option>
          <el-option label="金級" value="gold"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="註冊日期">
        <el-date-picker
          v-model="filters.joinDate"
          type="date"
          placeholder="選擇日期"
          value-format="YYYY-MM-DD"
          clearable
        ></el-date-picker>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="applyFilters">篩選</el-button>
      </el-form-item>
    </el-form>

    <!-- 會員列表 -->
    <el-table :data="paginatedMembers" style="width: 100%" border v-loading="loading" element-loading-text="載入中...">
      <el-table-column prop="id" label="ID" width="80"></el-table-column>
      <el-table-column prop="name" label="姓名"></el-table-column>
      <el-table-column prop="email" label="電話/Email"></el-table-column>
      <el-table-column prop="joinDate" label="註冊日期" width="120"></el-table-column>
      <el-table-column label="會員等級" width="100">
        <template #default="scope">
          <el-tag :type="getLevelTagType(scope.row.level)">{{ scope.row.level }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="180">
        <template #default="scope">
          <el-button size="small" @click="handleEdit(scope.row)">編輯</el-button>
          <el-button size="small" type="danger" @click="handleSuspend(scope.row)">停權</el-button>
        </template>
      </el-table-column>
    </el-table>

    <div v-if="error" class="text-center py-5 text-danger">
      <i class="bi bi-exclamation-triangle" style="font-size: 3rem;"></i>
      <p class="mt-2">{{ error }}</p>
    </div>

    <div v-if="!loading && !error && members.length === 0" class="text-center py-4">
      <i class="bi bi-person-x text-muted" style="font-size: 3rem;"></i>
      <p class="text-muted mt-2">目前沒有任何會員資料</p>
    </div>

    <!-- 分頁控制 -->
    <div class="pagination-container">
      <el-pagination
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        :current-page="currentPage"
        :page-sizes="[10, 20, 50, 100]"
        :page-size="itemsPerPage"
        layout="total, sizes, prev, pager, next, jumper"
        :total="totalMembers"
      >
      </el-pagination>
    </div>

    <!-- 編輯會員對話框 -->
    <el-dialog v-model="dialogVisible" :title="dialogTitle" width="500px">
      <el-form :model="currentMember" label-width="100px">
        <el-form-item label="姓名">
          <el-input v-model="currentMember.name"></el-input>
        </el-form-item>
        <el-form-item label="Email">
          <el-input v-model="currentMember.email"></el-input>
        </el-form-item>
        <el-form-item label="會員等級">
          <el-select v-model="currentMember.level" placeholder="選擇等級">
            <el-option label="銅級" value="bronze"></el-option>
            <el-option label="銀級" value="silver"></el-option>
            <el-option label="金級" value="gold"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="賦予角色">
          <el-select v-model="currentMember.selectedRoleId" placeholder="選擇角色" clearable>
            <el-option
              v-for="role in roles"
              :key="role.roleId"
              :label="role.roleName"
              :value="role.roleId"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="saveMember">保存</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { ElMessage, ElMessageBox } from 'element-plus';
import { getAllMembers, fetchAllRoles, assignRoleToMember } from '@/api/member'; // 引入相關API

const roles = ref([]); // 儲存所有角色資料

const members = ref([]); // 儲存從API獲取的所有會員資料
const totalMembers = ref(0); // 新增：儲存總會員數
const loading = ref(true); // 載入狀態
const error = ref(null); // 錯誤訊息

// 獲取會員資料的函式
const fetchMembers = async () => {
  loading.value = true;
  error.value = null;
  try {
    const params = {
      name: filters.value.name,
      level: getLevelValue(filters.value.level), // 如果後端需要數字，這裡需要轉換
      joinDate: filters.value.joinDate,
      page: currentPage.value,
      pageSize: itemsPerPage.value,
    };
    const response = await getAllMembers(params);
    if (response.data && Array.isArray(response.data.items)) {
      members.value = response.data.items.map(member => ({
        ...member,
        id: member.memberId,
        name: member.nickname,
        email: member.phone,
        joinDate: member.registerDate,
        level: getLevelText(member.level),
      }));
      totalMembers.value = response.data.totalCount;
    } else {
      error.value = '獲取會員資料失敗：資料格式不正確或為空。';
      members.value = [];
      totalMembers.value = 0;
    }
  } catch (err) {
    console.error('載入會員資料失敗:', err);
    error.value = '載入會員資料失敗，請稍後再試。';
  } finally {
    loading.value = false;
  }
};

const fetchRoles = async () => {
  try {
    const response = await fetchAllRoles();
    if (response.data && response.data.data && Array.isArray(response.data.data)) {
      roles.value = response.data.data;
    } else {
      ElMessage.error('獲取角色資料失敗：資料格式不正確。');
    }
  } catch (err) {
    console.error('載入角色資料失敗:', err);
    ElMessage.error('載入角色資料失敗，請稍後再試。');
  }
};

onMounted(() => {
  fetchMembers();
  fetchRoles();
});

const filters = ref({
  name: '',
  level: '',
  joinDate: '',
});

const applyFilters = () => {
  currentPage.value = 1;
  fetchMembers();
};

// 分頁邏輯
const currentPage = ref(1);
const itemsPerPage = ref(10);

const paginatedMembers = computed(() => members.value);

const handleSizeChange = (val) => {
  itemsPerPage.value = val;
  currentPage.value = 1; // 改變每頁大小後回到第一頁
  fetchMembers();
};

const handleCurrentChange = (val) => {
  currentPage.value = val;
  fetchMembers();
};

// 會員等級標籤和文字顯示
// 後端level是數字，前端需要轉換
const getLevelTagType = (level) => {
  switch (level) {
    case '銅級': return 'primary'; // 默認
    case '銀級': return 'info';
    case '金級': return 'warning';
    default: return '';
  }
};

const getLevelText = (level) => {
  switch (level) {
    case 0: return '銅級';
    case 1: return '銀級';
    case 2: return '金級';
    default: return '';
  }
};

const getLevelValue = (levelText) => {
  switch (levelText) {
    case '銅級': return 0;
    case '銀級': return 1;
    case '金級': return 2;
    default: return '';
  }
};

// 編輯功能
const dialogVisible = ref(false);
const dialogTitle = ref('編輯會員');
const currentMember = ref({});

const handleEdit = (row) => {
  currentMember.value = { ...row, selectedRoleId: null }; // 複製一份數據，避免直接修改表格數據，並初始化 selectedRoleId
  dialogTitle.value = `編輯會員: ${row.name}`;
  dialogVisible.value = true;
};

const saveMember = async () => {
  try {
    // TODO: 調用 API 更新會員資料 (如果需要)
    ElMessage.success('會員信息已保存 (模擬)');

    // 如果選擇了角色，則賦予角色
    if (currentMember.value.selectedRoleId) {
      await assignRoleToMember({
        memberId: currentMember.value.id,
        roleId: currentMember.value.selectedRoleId,
      });
      ElMessage.success(`已成功賦予會員 ${currentMember.value.name} 角色！`);
    }

    dialogVisible.value = false;
    fetchMembers(); // 重新載入會員列表以更新顯示
  } catch (error) {
    console.error('保存會員或賦予角色失敗:', error);
    ElMessage.error('保存過程中發生錯誤，請稍後再試。');
  }
};

// 停權功能
const handleSuspend = (row) => {
  ElMessageBox.confirm(
    `確定要停權會員 "${row.name}" 嗎？`, // 提示內容
    '警告',
    {
      confirmButtonText: '確定',
      cancelButtonText: '取消',
      type: 'warning',
    }
  )
    .then(() => {
      // TODO: 調用 API 停權會員
      ElMessage.success('會員已停權 (模擬)');
    })
    .catch(() => {
      ElMessage.info('已取消停權');
    });
};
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