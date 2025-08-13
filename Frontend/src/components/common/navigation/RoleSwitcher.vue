<template>
  <div class="role-switcher" v-if="availableRoles.length > 1">
    <div class="switcher-trigger" @click="toggleDropdown">
      <div class="current-role">
        <div class="role-icon">
          <i :class="currentRoleInfo.icon"></i>
        </div>
        <div class="role-info">
          <div class="role-name">{{ currentRoleInfo.label }}</div>
          <div class="role-description">{{ currentRoleInfo.description }}</div>
        </div>
      </div>
      <div class="switcher-arrow">
        <i class="fas fa-chevron-down" :class="{ 'rotated': dropdownOpen }"></i>
      </div>
    </div>

    <!-- 角色選擇下拉選單 -->
    <transition name="dropdown">
      <div class="role-dropdown" v-if="dropdownOpen">
        <div class="dropdown-header">
          <h4 class="dropdown-title">切換角色</h4>
          <p class="dropdown-subtitle">選擇您要使用的身份</p>
        </div>

        <div class="role-list">
          <div v-for="role in availableRoles" :key="role.value" class="role-option" :class="{
            'active': activeRole === role.value,
            'disabled': role.disabled
          }" @click="selectRole(role)">
            <div class="role-option-icon">
              <i :class="role.icon"></i>
            </div>
            <div class="role-option-content">
              <div class="role-option-name">{{ role.label }}</div>
              <div class="role-option-description">{{ role.description }}</div>
              <div class="role-option-features" v-if="role.features">
                <span v-for="feature in role.features" :key="feature" class="feature-tag">
                  {{ feature }}
                </span>
              </div>
            </div>
            <div class="role-option-status">
              <i class="fas fa-check" v-if="activeRole === role.value"></i>
              <i class="fas fa-lock" v-if="role.disabled"></i>
            </div>
          </div>
        </div>

        <div class="dropdown-footer">
          <div class="role-benefits">
            <h5 class="benefits-title">角色權限說明</h5>
            <ul class="benefits-list">
              <li v-for="benefit in currentRoleInfo.benefits" :key="benefit">
                {{ benefit }}
              </li>
            </ul>
          </div>
        </div>
      </div>
    </transition>

    <!-- 角色切換確認對話框 -->
    <el-dialog v-model="showConfirmDialog" title="確認切換角色" width="400px" :before-close="handleDialogClose">
      <div class="confirm-content">
        <div class="confirm-icon">
          <i class="fas fa-exchange-alt"></i>
        </div>
        <div class="confirm-message">
          <p>您確定要從 <strong>{{ currentRoleInfo.label }}</strong> 切換到 <strong>{{ targetRoleInfo?.label }}</strong> 嗎？</p>
          <p class="confirm-note">切換角色後，您將被重定向到對應的管理頁面。</p>
        </div>
      </div>

      <template #footer>
        <div class="dialog-footer">
          <el-button @click="cancelRoleSwitch">取消</el-button>
          <el-button type="primary" @click="confirmRoleSwitch" :loading="switching">
            {{ switching ? '切換中...' : '確認切換' }}
          </el-button>
        </div>
      </template>
    </el-dialog>

    <!-- 角色切換成功提示 -->
    <transition name="toast">
      <div class="success-toast" v-if="showSuccessToast">
        <div class="toast-icon">
          <i class="fas fa-check-circle"></i>
        </div>
        <div class="toast-message">
          已切換到 {{ currentRoleInfo.label }}
        </div>
      </div>
    </transition>
  </div>
</template>

<script setup>
import { ref, computed, watch, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { ROLES, PermissionChecker } from '@/utils/permissions'
import { ElDialog, ElButton, ElMessage } from 'element-plus'

const router = useRouter()
const authStore = useAuthStore()

// 響應式資料
const dropdownOpen = ref(false)
const showConfirmDialog = ref(false)
const showSuccessToast = ref(false)
const switching = ref(false)
const targetRole = ref(null)

// 計算屬性
const userRoles = computed(() => authStore.userRoles || [])
const activeRole = computed(() => authStore.activeRole || userRoles.value[0])

// 可用角色配置
const roleConfigs = {
  [ROLES.ADMIN]: {
    value: ROLES.ADMIN,
    label: '系統管理員',
    description: '管理整個平台系統',
    icon: 'fas fa-cogs',
    color: '#e74c3c',
    features: ['用戶管理', '餐廳審核', '系統監控'],
    benefits: [
      '管理所有用戶帳號和權限',
      '審核餐廳申請和資料',
      '監控系統運行狀態',
      '查看完整的統計報表',
      '配置系統參數和設定'
    ],
    dashboardRoute: '/admin/dashboard'
  },
  [ROLES.RESTAURANT_ADMIN]: {
    value: ROLES.RESTAURANT_ADMIN,
    label: '餐廳管理者',
    description: '管理餐廳營運事務',
    icon: 'fas fa-store',
    color: '#f39c12',
    features: ['預約管理', '菜單管理', '員工管理'],
    benefits: [
      '管理餐廳預約和桌位',
      '編輯菜單和價格',
      '管理員工排班和權限',
      '查看營運分析報表',
      '設定餐廳基本資訊'
    ],
    dashboardRoute: '/restaurant-admin/dashboard'
  },
  [ROLES.MEMBER]: {
    value: ROLES.MEMBER,
    label: '會員',
    description: '享受會員專屬服務',
    icon: 'fas fa-user',
    color: '#3498db',
    features: ['預約餐廳', '積分累積', '評價分享'],
    benefits: [
      '線上預約餐廳',
      '累積和兌換積分',
      '管理個人資料',
      '查看預約歷史',
      '撰寫餐廳評價'
    ],
    dashboardRoute: '/member/dashboard'
  }
}

// 可用角色列表
const availableRoles = computed(() => {
  return userRoles.value
    .filter(role => roleConfigs[role])
    .map(role => ({
      ...roleConfigs[role],
      disabled: false // 可以根據業務邏輯設定是否禁用
    }))
    .sort((a, b) => {
      // 按權限等級排序
      const order = [ROLES.ADMIN, ROLES.RESTAURANT_ADMIN, ROLES.MEMBER]
      return order.indexOf(a.value) - order.indexOf(b.value)
    })
})

// 當前角色資訊
const currentRoleInfo = computed(() => {
  return roleConfigs[activeRole.value] || roleConfigs[ROLES.MEMBER]
})

// 目標角色資訊
const targetRoleInfo = computed(() => {
  return targetRole.value ? roleConfigs[targetRole.value] : null
})

// 方法
const toggleDropdown = () => {
  dropdownOpen.value = !dropdownOpen.value
}

const closeDropdown = () => {
  dropdownOpen.value = false
}

const selectRole = (role) => {
  if (role.disabled || role.value === activeRole.value) {
    return
  }

  targetRole.value = role.value
  showConfirmDialog.value = true
  closeDropdown()
}

const confirmRoleSwitch = async () => {
  if (!targetRole.value) return

  switching.value = true

  try {
    // 切換角色
    await authStore.setActiveRole(targetRole.value)

    // 重定向到對應的儀表板
    const targetConfig = roleConfigs[targetRole.value]
    if (targetConfig.dashboardRoute) {
      await router.push(targetConfig.dashboardRoute)
    }

    // 顯示成功提示
    showSuccessToast.value = true
    setTimeout(() => {
      showSuccessToast.value = false
    }, 3000)

    // 記錄角色切換事件
    console.log(`角色切換: ${currentRoleInfo.value.label} -> ${targetConfig.label}`)

  } catch (error) {
    console.error('角色切換失敗:', error)
    ElMessage.error('角色切換失敗，請稍後再試')
  } finally {
    switching.value = false
    showConfirmDialog.value = false
    targetRole.value = null
  }
}

const cancelRoleSwitch = () => {
  showConfirmDialog.value = false
  targetRole.value = null
}

const handleDialogClose = (done) => {
  if (!switching.value) {
    done()
  }
}

// 點擊外部關閉下拉選單
const handleClickOutside = (event) => {
  if (!event.target.closest('.role-switcher')) {
    closeDropdown()
  }
}

// 鍵盤事件處理
const handleKeydown = (event) => {
  if (event.key === 'Escape') {
    closeDropdown()
  }
}

// 監聽器
watch(activeRole, (newRole, oldRole) => {
  if (newRole !== oldRole) {
    console.log(`活動角色變更: ${oldRole} -> ${newRole}`)
  }
})

// 生命週期
onMounted(() => {
  document.addEventListener('click', handleClickOutside)
  document.addEventListener('keydown', handleKeydown)
})

onUnmounted(() => {
  document.removeEventListener('click', handleClickOutside)
  document.removeEventListener('keydown', handleKeydown)
})
</script>

<style scoped>
.role-switcher {
  position: relative;
  min-width: 200px;
}

.switcher-trigger {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  background: white;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.switcher-trigger:hover {
  border-color: #409EFF;
  box-shadow: 0 2px 8px rgba(64, 158, 255, 0.1);
}

.current-role {
  display: flex;
  align-items: center;
  gap: 12px;
}

.role-icon {
  width: 32px;
  height: 32px;
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 14px;
}

.role-info {
  display: flex;
  flex-direction: column;
}

.role-name {
  font-weight: 600;
  color: #333;
  font-size: 14px;
}

.role-description {
  font-size: 12px;
  color: #666;
}

.switcher-arrow {
  color: #666;
  transition: transform 0.2s ease;
}

.switcher-arrow .rotated {
  transform: rotate(180deg);
}

/* 下拉選單 */
.role-dropdown {
  position: absolute;
  top: 100%;
  left: 0;
  right: 0;
  background: white;
  border: 1px solid #e0e0e0;
  border-radius: 8px;
  box-shadow: 0 8px 32px rgba(0, 0, 0, 0.1);
  z-index: 1000;
  margin-top: 4px;
}

.dropdown-header {
  padding: 16px;
  border-bottom: 1px solid #f0f0f0;
}

.dropdown-title {
  font-size: 16px;
  font-weight: 600;
  color: #333;
  margin: 0 0 4px 0;
}

.dropdown-subtitle {
  font-size: 12px;
  color: #666;
  margin: 0;
}

.role-list {
  padding: 8px 0;
}

.role-option {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px 16px;
  cursor: pointer;
  transition: all 0.2s ease;
}

.role-option:hover:not(.disabled) {
  background: #f8f9fa;
}

.role-option.active {
  background: rgba(64, 158, 255, 0.1);
}

.role-option.disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.role-option-icon {
  width: 40px;
  height: 40px;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: white;
  font-size: 16px;
}

.role-option-content {
  flex: 1;
}

.role-option-name {
  font-weight: 600;
  color: #333;
  margin-bottom: 2px;
}

.role-option-description {
  font-size: 12px;
  color: #666;
  margin-bottom: 6px;
}

.role-option-features {
  display: flex;
  gap: 4px;
  flex-wrap: wrap;
}

.feature-tag {
  padding: 2px 6px;
  background: #f0f0f0;
  border-radius: 4px;
  font-size: 10px;
  color: #666;
}

.role-option-status {
  width: 20px;
  display: flex;
  justify-content: center;
  color: #409EFF;
}

.dropdown-footer {
  padding: 16px;
  border-top: 1px solid #f0f0f0;
  background: #f8f9fa;
}

.benefits-title {
  font-size: 14px;
  font-weight: 600;
  color: #333;
  margin: 0 0 8px 0;
}

.benefits-list {
  list-style: none;
  padding: 0;
  margin: 0;
}

.benefits-list li {
  font-size: 12px;
  color: #666;
  padding: 2px 0;
  position: relative;
  padding-left: 16px;
}

.benefits-list li::before {
  content: '•';
  position: absolute;
  left: 0;
  color: #409EFF;
}

/* 確認對話框 */
.confirm-content {
  display: flex;
  align-items: flex-start;
  gap: 16px;
  padding: 20px 0;
}

.confirm-icon {
  width: 48px;
  height: 48px;
  border-radius: 50%;
  background: rgba(64, 158, 255, 0.1);
  display: flex;
  align-items: center;
  justify-content: center;
  color: #409EFF;
  font-size: 20px;
  flex-shrink: 0;
}

.confirm-message {
  flex: 1;
}

.confirm-message p {
  margin: 0 0 8px 0;
  line-height: 1.5;
}

.confirm-note {
  font-size: 14px;
  color: #666;
}

.dialog-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}

/* 成功提示 */
.success-toast {
  position: fixed;
  top: 80px;
  right: 20px;
  background: #67C23A;
  color: white;
  padding: 12px 20px;
  border-radius: 8px;
  box-shadow: 0 4px 20px rgba(0, 0, 0, 0.1);
  display: flex;
  align-items: center;
  gap: 12px;
  z-index: 2000;
}

.toast-icon {
  font-size: 16px;
}

.toast-message {
  font-weight: 500;
}

/* 動畫 */
.dropdown-enter-active,
.dropdown-leave-active {
  transition: all 0.2s ease;
}

.dropdown-enter-from,
.dropdown-leave-to {
  opacity: 0;
  transform: translateY(-10px);
}

.toast-enter-active,
.toast-leave-active {
  transition: all 0.3s ease;
}

.toast-enter-from,
.toast-leave-to {
  opacity: 0;
  transform: translateX(100%);
}

/* 動態角色圖示顏色 */
.role-switcher .role-icon {
  background: v-bind('currentRoleInfo.color');
}

.role-option-icon {
  background: v-bind('currentRoleInfo.color');
}

/* 響應式設計 */
@media (max-width: 768px) {
  .role-switcher {
    min-width: 160px;
  }

  .role-dropdown {
    position: fixed;
    top: auto;
    bottom: 0;
    left: 0;
    right: 0;
    border-radius: 16px 16px 0 0;
    margin-top: 0;
  }

  .success-toast {
    top: auto;
    bottom: 20px;
    right: 20px;
    left: 20px;
  }
}
</style>