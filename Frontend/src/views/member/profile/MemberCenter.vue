<template>
  <MemberLayout>
    <div class="member-center-content">
      <el-card class="member-center-card">
        <template #header>
          <div class="card-header">
            <h2>個人資料管理</h2>
            <p>管理您的個人資料、預約和評論</p>
          </div>
        </template>

        <div v-if="isLoading" class="loading-message">
          <el-icon class="is-loading"><Loading /></el-icon>
          <span>資料載入中...</span>
        </div>
        <div v-else-if="error" class="error-message">
          <el-icon><Warning /></el-icon>
          <span>{{ error }}</span>
          <el-button type="primary" @click="fetchMemberData" size="small">重新載入</el-button>
        </div>
        <div v-else>
          <!-- 個人資料區塊 -->
          <el-card class="section-card" shadow="hover">
            <template #header>
              <div class="section-header">
                <h3>個人資料</h3>
                <el-button type="primary" :icon="Edit" circle size="small" @click="openProfileEditModal"></el-button>
              </div>
            </template>
            <el-descriptions :column="1" border>
              <el-descriptions-item label="暱稱">{{ profile.nickname }}</el-descriptions-item>
              <el-descriptions-item label="手機">{{ profile.phone }}</el-descriptions-item>
              <el-descriptions-item label="信箱">{{ profile.email }}</el-descriptions-item>
              <el-descriptions-item label="生日">{{ profile.birthDate ? new Date(profile.birthDate).toLocaleDateString() : '未設定' }}</el-descriptions-item>
              <el-descriptions-item label="積分">{{ profile.points }}</el-descriptions-item>
              <el-descriptions-item label="等級">{{ profile.level }}</el-descriptions-item>
            </el-descriptions>
          </el-card>

          <!-- 我的預約區塊 -->
          <el-card class="section-card" shadow="hover">
            <template #header>
              <div class="section-header">
                <h3>我的預約</h3>
              </div>
            </template>
            <div v-if="reservations.length > 0">
              <el-table :data="reservations" style="width: 100%">
                <el-table-column prop="restaurantName" label="餐廳名稱"></el-table-column>
                <el-table-column prop="reserveDate" label="預約日期"></el-table-column>
                <el-table-column prop="reserveTime" label="預約時間"></el-table-column>
                <el-table-column prop="reserveNumber" label="人數"></el-table-column>
                <el-table-column prop="reserveStatus" label="狀態">
                  <template #default="scope">
                    <el-tag :type="getReservationStatusType(scope.row.reserveStatus)">{{ getReservationStatusText(scope.row.reserveStatus) }}</el-tag>
                  </template>
                </el-table-column>
              </el-table>
            </div>
            <div v-else class="empty-message">
              <el-empty description="暫無預約紀錄" />
            </div>
          </el-card>

          <!-- 我的評論區塊 -->
          <el-card class="section-card" shadow="hover">
            <template #header>
              <div class="section-header">
                <h3>我的評論</h3>
              </div>
            </template>
            <div v-if="comments.length > 0">
              <el-table :data="comments" style="width: 100%">
                <el-table-column prop="restaurantName" label="餐廳名稱"></el-table-column>
                <el-table-column prop="title" label="標題"></el-table-column>
                <el-table-column prop="star" label="評分"></el-table-column>
                <el-table-column prop="commentDate" label="評論日期"></el-table-column>
              </el-table>
            </div>
            <div v-else class="empty-message">
              <el-empty description="暫無評論紀錄" />
            </div>
          </el-card>

          <el-button
            v-if="!isRestaurantOwner"
            type="primary"
            class="mt-4 w-full sm:w-auto"
            @click="$router.push({ name: 'MemberApplicationForm' })"
          >
            我是餐廳管理員
          </el-button>
        </div>
      </el-card>
    </div>

    <!-- 個人資料編輯 Modal -->
    <el-dialog v-model="profileEditModalVisible" title="編輯個人資料" width="500px">
      <el-form :model="editProfileForm" label-width="80px">
        <el-form-item label="暱稱">
          <el-input v-model="editProfileForm.nickname"></el-input>
        </el-form-item>
        <el-form-item label="生日">
          <el-date-picker v-model="editProfileForm.birthDate" type="date" placeholder="選擇日期" style="width: 100%;"></el-date-picker>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="profileEditModalVisible = false">取消</el-button>
        <el-button type="primary" @click="saveProfile" :loading="isSavingProfile">儲存</el-button>
      </template>
    </el-dialog>
  </MemberLayout>
</template>

<script setup>
import { ref, onMounted, reactive, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { Edit, Loading, Warning } from '@element-plus/icons-vue'
import { fetchMyProfile, updateMyProfile, fetchMyReservations, fetchMyComments } from '@/api/member'
import { ROLES } from '@/utils/permissions';
import { MemberLayout } from '@/components/member/layout'

const authStore = useAuthStore()
const isRestaurantOwner = computed(() => authStore.user?.roles.includes(ROLES.RESTAURANT_ADMIN))

const isLoading = ref(true)
const error = ref(null)
const profile = ref({})
const reservations = ref([])
const comments = ref([])

const profileEditModalVisible = ref(false)
const editProfileForm = reactive({
  nickname: '',
  birthDate: null
})
const isSavingProfile = ref(false)

const fetchMemberData = async () => {
  isLoading.value = true
  error.value = null
  try {
    const [profileRes, reservationsRes, commentsRes] = await Promise.all([
      fetchMyProfile(),
      fetchMyReservations(),
      fetchMyComments()
    ])

    profile.value = profileRes.data.data
    editProfileForm.nickname = profile.value.nickname
    editProfileForm.birthDate = profile.value.birthDate ? new Date(profile.value.birthDate) : null

    reservations.value = reservationsRes.data
    comments.value = commentsRes.data

  } catch (err) {
    console.error('載入會員中心資料失敗:', err)
    error.value = '載入會員中心資料失敗，請稍後再試。'
  } finally {
    isLoading.value = false
  }
}

const openProfileEditModal = () => {
  editProfileForm.nickname = profile.value.nickname
  editProfileForm.birthDate = profile.value.birthDate ? new Date(profile.value.birthDate) : null
  profileEditModalVisible.value = true
}

const saveProfile = async () => {
  isSavingProfile.value = true
  try {
    const payload = {
      nickname: editProfileForm.nickname,
      birthDate: editProfileForm.birthDate ? editProfileForm.birthDate.toISOString() : null
    }
    await updateMyProfile(payload)
    ElMessage.success('個人資料更新成功！')
    profileEditModalVisible.value = false
    await fetchMemberData()
  } catch (err) {
    console.error('更新個人資料失敗:', err)
    ElMessage.error('更新個人資料時發生錯誤，請稍後再試。')
  } finally {
    isSavingProfile.value = false
  }
}

const getReservationStatusType = (status) => {
  switch (status) {
    case 1: return 'success'; // 已確認
    case 2: return 'danger';  // 已取消
    case 3: return 'warning'; // 待確認
    default: return 'info';
  }
}

const getReservationStatusText = (status) => {
  switch (status) {
    case 1: return '已確認';
    case 2: return '已取消';
    case 3: return '待確認';
    default: return '未知狀態';
  }
}

onMounted(() => {
  fetchMemberData()
})
</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mixins;

.member-center-content {
  max-width: 1200px;
  margin: 0 auto;
}

.member-center-card {
  @include mixins.member-card();
  box-shadow: vars.$shadow-base;
}

.card-header {
  text-align: center;
  padding-bottom: vars.$spacing-md;
  border-bottom: 1px solid vars.$border-light;

  h2 {
    margin: 0;
    color: vars.$member-primary;
    font-size: vars.$h2-font-size;
    font-weight: vars.$font-weight-bold;
  }

  p {
    margin-top: vars.$spacing-xs;
    color: vars.$text-secondary;
    font-size: vars.$font-size-base;
  }
}

.loading-message,
.error-message,
.empty-message {
  text-align: center;
  padding: vars.$spacing-xl;
  font-size: vars.$font-size-base;
  color: vars.$text-secondary;
}

.error-message {
  color: vars.$danger-color;
}

.section-card {
  margin-top: vars.$spacing-lg;
  @include mixins.member-card();
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;

  h3 {
    margin: 0;
    color: vars.$text-primary;
    font-size: vars.$h4-font-size;
    font-weight: vars.$font-weight-medium;
  }
}

.mt-4 {
  margin-top: vars.$spacing-lg;
}

.w-full {
  width: 100%;
}

@include mixins.media-up(sm) {
  .sm\:w-auto {
    width: auto;
  }
}

// Element Plus 組件樣式調整
:deep(.el-descriptions) {
  margin-top: vars.$spacing-md;
}

:deep(.el-table) {
  margin-top: vars.$spacing-md;
}

:deep(.el-empty) {
  padding: vars.$spacing-lg 0;
}
</style>