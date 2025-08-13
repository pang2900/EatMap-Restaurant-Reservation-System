<template>
  <div class="admin-comment-container">
    <div class="card-header">
      <el-icon class="title-icon" style="margin-right:10px;"><ChatLineSquare /></el-icon>
      <h2>評論管理頁面</h2>
    </div>
    <div class="filter-section">
      <CommentFilter @change="handleFilterChange" />
    </div>
    <div class="comment-table">
      <div class="comment-row header">
        <span>標題</span>
        <span>日期</span>
        <span>內容</span>
        <span>審核</span>
      </div>
      <div
        v-for="comment in filteredComments"
        :key="comment.commentId"
        class="comment-row"
        @click="openDetail(comment)"
        style="cursor:pointer"
      >
        <span>{{ comment.title || '（無標題）' }}</span>
        <span>{{ formatDateTime(comment.commentDate) }}</span>
        <span>{{ comment.content?.slice(0, 20) }}{{ comment.content?.length > 20 ? '...' : '' }}</span>
        <span>
          <el-button 
            size="small" 
            :type="getReviewButtonType(comment.state)" 
            @click.stop="openReview(comment)"
          >
            {{ getReviewButtonText(comment.state) }}
          </el-button>
        </span>
      </div>
      <el-dialog v-model="showDetail" width="400px" title="評論詳情">
        <div v-if="selectedComment">
          <div class="comment-header">
            <span class="comment-title">{{ selectedComment.title || '（無標題）' }}</span>
            <span class="comment-date">{{ formatDateTime(selectedComment.commentDate) }}</span>
          </div>
          <div class="comment-stars">
            <div class="star-row">
              <span>環境：</span><span v-html="renderStars(selectedComment.environmentStar ?? 0)" />
            </div>
            <div class="star-row">
              <span>餐點：</span><span v-html="renderStars(selectedComment.foodStar ?? 0)" />
            </div>
            <div class="star-row">
              <span>服務：</span><span v-html="renderStars(selectedComment.serviceStar ?? 0)" />
            </div>
          </div>
          <div class="comment-content">{{ selectedComment.content || '（無內容）' }}</div>
          <div v-if="selectedComment.photos && selectedComment.photos.length > 0" class="comment-photos">
            <div class="photo-grid">
              <div v-for="photo in selectedComment.photos" :key="photo.photoURL" class="photo-item">
                <img v-if="photo.photoURL" :src="getPhotoUrl(photo.photoURL)" alt="評論照片" class="photo-image" />
              </div>
            </div>
          </div>
        </div>
      </el-dialog>
    </div>


    <!-- 審核對話框 -->
    <el-dialog v-model="reviewDialogVisible" title="評論審核">
      <el-form :model="reviewForm" label-width="80px">
        <el-form-item label="評論標題">
          <span>{{ reviewForm.title || '（無標題）' }}</span>
        </el-form-item>
        <el-form-item label="當前狀態">
          <el-tag :type="getReviewButtonType(reviewForm.currentState)">
            {{ getReviewButtonText(reviewForm.currentState) }}
          </el-tag>
                            <div style="margin-top: 8px; font-size: 12px; color: #666;">
                    {{ reviewForm.currentState === null ? '（評論已通過審核，正常顯示）' : reviewForm.currentState === false ? '（評論未通過審核，已下架）' : '（評論待審核判定）' }}
                  </div>
          <!-- 顯示之前的審核理由 -->
          <div v-if="reviewForm.originalStateReason && reviewForm.originalStateReason.trim() !== ''" style="margin-top: 8px; padding: 8px; background-color: #fff3cd; border: 1px solid #ffeaa7; border-radius: 4px;">
            <div style="font-size: 12px; color: #856404; font-weight: bold; margin-bottom: 4px;">
              📝 上次審核意見：
            </div>
            <div style="font-size: 12px; color: #856404;">
              {{ reviewForm.originalStateReason }}
            </div>
          </div>
          <!-- 新評論提示 -->
          <div v-else-if="reviewForm.currentState === true" style="margin-top: 8px; padding: 8px; background-color: #e8f5e8; border: 1px solid #c8e6c9; border-radius: 4px;">
            <div style="font-size: 12px; color: #2e7d32; font-weight: bold; margin-bottom: 4px;">
              📝 新評論審核：
            </div>
            <div style="font-size: 12px; color: #2e7d32;">
              此為新提交的評論，請檢查內容是否符合規範
            </div>
          </div>
        </el-form-item>
        <el-form-item label="審核動作">
          <el-radio-group v-model="reviewForm.action">
            <el-radio value="approve">通過審核</el-radio>
            <el-radio value="reject">不通過審核</el-radio>
          </el-radio-group>
          <div style="margin-top: 8px; font-size: 12px; color: #666;">
            <div v-if="reviewForm.action === 'approve'">（評論將通過審核並顯示給用戶）</div>
            <div v-else>（評論將不通過審核並下架）</div>
          </div>
          <!-- 重新審核提示 -->
          <div v-if="reviewForm.currentState === true && reviewForm.originalStateReason && reviewForm.originalStateReason.trim() !== ''" style="margin-top: 8px; padding: 6px; background-color: #e3f2fd; border: 1px solid #bbdefb; border-radius: 4px;">
            <div style="font-size: 11px; color: #1976d2;">
              🔄 此為重新審核，請檢查用戶是否已修正上述問題
            </div>
          </div>
        </el-form-item>
        <el-form-item label="審核理由" v-if="reviewForm.action === 'reject'">
          <el-input 
            v-model="reviewForm.stateReason" 
            type="textarea" 
            :rows="3"
            placeholder="請輸入不通過審核的理由（必填）"
            required
          />
        </el-form-item>
        <el-form-item label="審核理由" v-else>
          <el-input 
            v-model="reviewForm.stateReason" 
            type="textarea" 
            :rows="3"
            :placeholder="reviewForm.originalStateReason && reviewForm.originalStateReason.trim() !== '' ? '可選：輸入通過審核的備註（原問題已修正）' : '可選：輸入通過審核的備註'"
          />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="reviewDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submitReview">
          {{ reviewForm.action === 'approve' ? '確認通過' : '確認不通過' }}
        </el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { ChatLineSquare } from '@element-plus/icons-vue'
import CommentFilter from '@/components/comments/CommentFilter.vue'
import AdminComment from '@/components/admin/AdminComment.vue'
import api from '@/api/api'

const comments = ref([])
const filterOptions = ref({ sortKey: 'date-desc', keyword: '', statusFilter: null })

const loadComments = async () => {
  try {
    const response = await api.get('/admin/comments')
    comments.value = response.data.data // 只取 data 陣列
  } catch (error) {
    console.error('載入評論失敗:', error)
    ElMessage.error('載入評論失敗')
  }
}
loadComments()





// 審核相關
const reviewDialogVisible = ref(false)
const reviewForm = ref({
  commentId: null, 
  title: '', 
  currentState: null, 
  action: 'approve', 
  stateReason: '', // 新的審核理由（用戶輸入）
  originalStateReason: '' // 原始的審核理由（從資料庫讀取，不可修改）
})



// 開啟審核對話框
const openReview = (comment) => {
  reviewForm.value = {
    commentId: comment.commentId,
    title: comment.title,
    currentState: comment.state,
    action: comment.state === true ? 'approve' : (comment.state === null ? 'reject' : 'approve'), // 待判定預設通過，已通過預設不通過，未通過預設通過
    stateReason: '', // 清空新的審核理由
    originalStateReason: comment.stateReason || '' // 保存原始的審核理由
  }
  reviewDialogVisible.value = true
}

// 提交審核
const submitReview = async () => {
  try {
    // 驗證：下架時必須填寫理由
    if (reviewForm.value.action === 'reject' && !reviewForm.value.stateReason.trim()) {
      ElMessage.warning('下架評論時必須填寫審核理由')
      return
    }

    const data = {
      commentId: reviewForm.value.commentId,
      state: reviewForm.value.action === 'approve' ? null : false, // approve = null (approved), reject = false (rejected)
      stateReason: reviewForm.value.stateReason.trim()
    }

    const response = await api.post('/admin/comments/review', data)
    ElMessage.success(`評論已成功${reviewForm.value.action === 'approve' ? '通過審核' : '不通過審核'}`)
    reviewDialogVisible.value = false
    await loadComments() // 等待載入完成
  } catch (error) {
    console.error('審核失敗:', error)
    ElMessage.error('審核失敗')
  }
}

const handleFilterChange = (options) => {
  filterOptions.value = options
}

const filteredComments = computed(() => {
  let arr = [...comments.value]
  
  // 關鍵字過濾
  if (filterOptions.value.keyword) {
    const kw = filterOptions.value.keyword.toLowerCase()
    arr = arr.filter(c =>
      (c.title && c.title.toLowerCase().includes(kw)) ||
      (c.content && c.content.toLowerCase().includes(kw))
    )
  }
  
  // 審核狀態過濾
  if (filterOptions.value.statusFilter !== null) {
    arr = arr.filter(c => c.state === filterOptions.value.statusFilter)
  }
  switch (filterOptions.value.sortKey) {
    case 'date-desc':
      arr.sort((a, b) => new Date(b.commentDate) - new Date(a.commentDate)); break
    case 'date-asc':
      arr.sort((a, b) => new Date(a.commentDate) - new Date(b.commentDate)); break
    case 'title-asc':
      arr.sort((a, b) => (a.title || '').localeCompare(b.title || '')); break
    case 'title-desc':
      arr.sort((a, b) => (b.title || '').localeCompare(a.title || '')); break
    case 'env-star-desc':
      arr.sort((a, b) => (b.environmentStar || 0) - (a.environmentStar || 0)); break
    case 'env-star-asc':
      arr.sort((a, b) => (a.environmentStar || 0) - (b.environmentStar || 0)); break
    case 'food-star-desc':
      arr.sort((a, b) => (b.foodStar || 0) - (a.foodStar || 0)); break
    case 'food-star-asc':
      arr.sort((a, b) => (a.foodStar || 0) - (b.foodStar || 0)); break
    case 'service-star-desc':
      arr.sort((a, b) => (b.serviceStar || 0) - (a.serviceStar || 0)); break
    case 'service-star-asc':
      arr.sort((a, b) => (a.serviceStar || 0) - (b.serviceStar || 0)); break
    // 移除總星數排序選項
  }
  return arr
})

const showDetail = ref(false)
const selectedComment = ref(null)
const openDetail = (comment) => {
  selectedComment.value = comment
  showDetail.value = true
}
// 移除 calcTotalStar 函數，因為總星數欄位已被移除

// 審核狀態相關函數
const getReviewButtonType = (state) => {
  if (state === null || state === 'null' || state === undefined) return 'success' // 通過審核 - 綠色
  if (state === false || state === 'false') return 'danger' // 未過審核 - 紅色
  return 'warning' // 待判定 - 橙色
}

const getReviewButtonText = (state) => {
  if (state === null || state === 'null' || state === undefined) return '✓ 已通過'
  if (state === false || state === 'false') return '✗ 未通過'
  return '? 待判定'
}

const renderStars = (star) => {
  const fullStars = Math.floor(star)
  const halfStar = star % 1 !== 0 ? '★' : ''
  const emptyStars = 5 - fullStars - (halfStar ? 1 : 0)
  return '★'.repeat(fullStars) + halfStar + '☆'.repeat(emptyStars)
}

const getPhotoUrl = (url) => {
  if (url.startsWith('http://') || url.startsWith('https://')) {
    return url
  }
          return `${import.meta.env.VITE_IMAGE_BASE_URL || ''}${url}` // 使用環境變數
}

const formatDateTime = (dateString) => {
  const date = new Date(dateString)
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}
</script>

<style scoped>
.admin-comment-container {
  max-width: 1200px;
  margin: 40px auto 0 auto;
  background: #fff;
  border-radius: 12px;
  box-shadow: 0 2px 16px rgba(0,0,0,0.06);
  padding: 32px 24px;
}
.card-header {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 24px;
}
.card-header h2 {
  margin: 0;
  color: #409eff;
  font-size: 24px;
}
.filter-section {
  margin-bottom: 20px;
  padding: 20px;
  background-color: #f8f9fa;
  border-radius: 8px;
}
.comment-table {
  width: 100%;
  max-width: 1000px;
  margin: 0 auto;
}
.comment-row {
  display: flex;
  gap: 16px;
  align-items: center;
  border-bottom: 1px solid #eee;
  padding: 12px 0;
  transition: background 0.15s;
}
.comment-row.header {
  font-weight: bold;
  background: #f8f9fa;
  border-radius: 6px 6px 0 0;
}
.comment-row > span {
  flex: 1;
  min-width: 0;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}
.comment-row > span:first-child {
  flex: 0 0 25%; /* 標題欄位 */
}
.comment-row > span:nth-child(2) {
  flex: 0 0 20%; /* 日期欄位 */
}
.comment-row > span:nth-child(3) {
  flex: 1; /* 內容欄位，佔剩餘空間 */
}
.comment-row > span:last-child {
  flex: 0 0 120px;
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}
.comment-row:hover {
  background: #f5f7fa;
}
.comment-header {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 8px;
  border-bottom: 1px solid #f5e6c8;
  padding-bottom: 6px;
  width: 100%;
}
.comment-title {
  font-size: 18px;
  font-weight: bold;
  color: #b8860b;
  flex: 1;
  text-align: left;
}
.comment-date {
  color: #888;
  font-size: 13px;
  text-align: right;
}
.comment-stars {
  display: flex;
  flex-direction: column;
  gap: 2px;
  margin: 8px 0 8px 0;
  font-size: 14px;
  color: #666;
  width: 100%;
}
.star-row {
  display: flex;
  align-items: center;
  gap: 8px;
}
.comment-content {
  font-size: 15px;
  color: #333;
  margin-bottom: 10px;
  margin-left: 2px;
  line-height: 1.7;
  width: 100%;
  text-align: left;
}
.comment-photos {
  margin: 10px 0 0 0;
  display: flex;
  justify-content: center;
  width: 100%;
}
.photo-grid {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
  justify-content: center;
}
.photo-item {
  position: relative;
  border-radius: 8px;
  overflow: hidden;
  cursor: pointer;
  border: 1px solid #ddd;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.08);
  width: 90px;
  height: 90px;
  background: #fff;
  transition: box-shadow 0.2s;
}
.photo-item:hover {
  box-shadow: 0 4px 12px rgba(0,0,0,0.12);
  border-color: #f7ba2a;
}
.photo-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
  border-radius: 8px;
}
</style>