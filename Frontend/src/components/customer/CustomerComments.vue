<template>
  <div class="comment-list">
    <div v-if="!comments || comments.length === 0" class="no-comments">沒有評論資料</div>
    <div v-else>
      <div v-for="comment in comments" :key="comment.commentId" class="comment-card" :class="{ 'deleted-comment': comment.isDeleted }">
        <div class="comment-header">
          <span class="comment-title" :class="{ 'deleted-title': comment.isDeleted }">{{ comment.title || '（無標題）' }}</span>
          <span class="comment-date">{{ formatDate(comment.commentDate) }}</span>
        </div>
        <!-- 已刪除評論的特殊樣式 -->
        <div v-if="comment.isDeleted" class="deleted-content">
          <div class="deleted-icon">🗑️</div>
          <div class="deleted-text">{{ comment.content }}</div>
        </div>
        <!-- 正常評論內容 -->
        <div v-else>
          <div class="comment-content-wrapper">
            <div class="comment-main-content">
              <div class="comment-stars">
                <span>環境：</span><span v-html="renderStars(comment.environmentStar ?? 0)" />
                <span>餐點：</span><span v-html="renderStars(comment.foodStar ?? 0)" />
                <span>服務：</span><span v-html="renderStars(comment.serviceStar ?? 0)" />
              </div>
              
              <div class="comment-content">{{ comment.content || '（無內容）' }}</div>
            </div>
            
            <!-- 天氣資訊區塊（在右側） -->
            <div v-if="comment.weatherInfo" class="weather-info">
              <div class="weather-label">天氣資訊</div>
              <div class="weather-main">
                <span class="weather-text">{{ formatWeatherMain(comment.weatherInfo) }}</span>
              </div>
              <div v-if="hasWeatherDetails(comment.weatherInfo)" class="weather-details">
                <span class="weather-details-text">{{ formatWeatherDetails(comment.weatherInfo) }}</span>
              </div>
            </div>
          </div>
          <!-- 新增照片區塊 -->
          <div v-if="comment.photos && comment.photos.length > 0" class="comment-photos">
            <div class="photo-grid">
              <div v-for="photo in comment.photos" :key="photo.photoUrl" class="photo-item">
                <el-image
                  v-if="photo.photoUrl"
                  :src="getPhotoUrl(photo.photoUrl)"
                  :preview-src-list="comment.photos.map(p => getPhotoUrl(p.photoUrl))"
                  :initial-index="comment.photos.findIndex(p => p.photoUrl === photo.photoUrl)"
                  fit="cover"
                  class="photo-image"
                />
              </div>
            </div>
          </div>
          <div class="comment-footer">
            <span class="comment-good">👍 {{ comment.good ?? 0 }}</span>
            <span class="comment-money">消費區間：{{ moneyRangeText(comment.moneyRange) }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ElImage } from 'element-plus'

const props = defineProps({
  comments: {
    type: Array,
    default: () => []
  }
})

// 格式化日期（只顯示日期）
const formatDate = (dateStr) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  const pad = n => n.toString().padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

// 格式化日期時間（保留原方法以備用）
const formatDateTime = (dateStr) => {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  const pad = n => n.toString().padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`
}

// 星星渲染
const renderStars = (score) => {
  score = Number(score) || 0
  let stars = ''
  for (let i = 1; i <= 5; i++) {
    stars += i <= score ? '★' : '☆'
  }
  return `<span style='color:#f7ba2a; font-size:15px;'>${stars}</span>`
}


// 消費區間轉換
const moneyRangeText = (range) => {
  // 你可以根據實際需求調整區間
  const map = {
    1: '100-200',
    2: '200-300',
    3: '300-400',
    4: '400-500',
    5: '500+'
  }
  return map[Number(range)] || '未提供'
}
// 處理照片 URL
const getPhotoUrl = (photoUrl) => {
  if (!photoUrl) return ''
  if (photoUrl.startsWith('http://') || photoUrl.startsWith('https://')) {
    return photoUrl
  }
  // 直接回傳
  return photoUrl
}

// 格式化主要天氣資訊（第一行）
const formatWeatherMain = (weatherInfo) => {
  if (!weatherInfo) return ''
  const parts = weatherInfo.split(' | ')
  return parts[0] || weatherInfo
}

// 格式化詳細天氣資訊（第二行）
const formatWeatherDetails = (weatherInfo) => {
  if (!weatherInfo) return ''
  const parts = weatherInfo.split(' | ')
  return parts[1] || ''
}

// 檢查是否有詳細天氣資訊
const hasWeatherDetails = (weatherInfo) => {
  if (!weatherInfo) return false
  return weatherInfo.includes(' | ')
}

// 查看照片
const viewPhoto = (photo) => {
  // 可以開啟大圖或顯示照片詳情
  console.log('查看照片:', photo.photoURL)
  // 這裡可以加入開啟大圖的功能，例如使用 Element Plus 的 Image 組件
}
</script>

<style scoped>
.comment-list {
  display: flex;
  flex-direction: column;
  gap: 32px;
}

.comment-card {
  background: #fdf6e3;
  border: 1.5px solid #fbeed5;
  border-radius: 10px;
  padding: 20px 28px 16px 28px;
  box-shadow: 0 2px 8px rgba(255, 200, 0, 0.08);
  margin-bottom: 8px;
  position: relative;
}

.comment-header {
  display: flex;
  align-items: center;
  gap: 16px;
  margin-bottom: 8px;
  border-bottom: 1px solid #f5e6c8;
  padding-bottom: 6px;
}

.comment-title {
  font-size: 18px;
  font-weight: bold;
  color: #b8860b;
  flex: 1;
}

.comment-date {
  color: #888;
  font-size: 13px;
}

.comment-stars {
  margin: 8px 0 8px 0;
  font-size: 14px;
  color: #666;
  display: flex;
  gap: 18px;
  align-items: center;
}

.comment-content {
  font-size: 15px;
  color: #333;
  margin-bottom: 10px;
  margin-left: 2px;
  line-height: 1.7;
}

.comment-footer {
  display: flex;
  gap: 24px;
  color: #b8860b;
  font-size: 14px;
  margin-left: 2px;

}

.comment-good {
  display: flex;
  align-items: center;
  gap: 4px;
}

.comment-money {
  display: flex;
  align-items: center;
  gap: 4px;
}

.no-comments {
  color: #888;
  text-align: center;
  padding: 20px;
}

.comment-photos {
  margin: 10px 0;
  padding: 10px 0 0 0;
  display: flex;
  justify-content: flex-start;
}

.photo-grid {
  display: flex;
  gap: 8px;
  flex-wrap: wrap;
}

.photo-item {
  position: relative;
  border-radius: 8px;
  overflow: hidden;
  cursor: pointer;
  border: 1px solid #ddd;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.08);
  width: 100px;
  height: 100px;
}

.photo-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.primary-badge {
  position: absolute;
  top: 5px;
  right: 5px;
  background-color: #f7ba2a;
  color: white;
  padding: 2px 8px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: bold;
  z-index: 1;
}

/* 已刪除評論的樣式 */
.deleted-comment {
  background: #f8f9fa !important;
  border: 1.5px solid #e9ecef !important;
  opacity: 0.7;
}

.deleted-title {
  color: #6c757d !important;
  font-style: italic;
}

.deleted-content {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 16px 0;
  color: #6c757d;
}

.deleted-icon {
  font-size: 20px;
  opacity: 0.6;
}

.deleted-text {
  font-size: 14px;
  font-style: italic;
  color: #6c757d;
}

.comment-content-wrapper {
  display: flex;
  gap: 16px;
  align-items: flex-start;
}

.comment-main-content {
  flex: 1;
}

.weather-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
  padding: 8px 12px;
  background-color: #f0f8ff;
  border-radius: 6px;
  border-left: 3px solid #4a90e2;
  min-width: 120px;
  max-width: 150px;
  flex-shrink: 0;
}

.weather-label {
  font-size: 11px;
  color: #4a90e2;
  font-weight: 600;
}

.weather-main {
  display: flex;
  align-items: center;
}

.weather-details {
  display: flex;
  align-items: center;
  gap: 6px;
}

.rain-icon {
  font-size: 12px;
}

.weather-text {
  font-size: 12px;
  color: #4a90e2;
  font-weight: 500;
}

.weather-details-text {
  font-size: 11px;
  color: #4a90e2;
  font-weight: 400;
}


</style>