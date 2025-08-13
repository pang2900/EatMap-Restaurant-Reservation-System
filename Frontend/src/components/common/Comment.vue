<template>
  <div class="comment-list">
    <div v-if="comments.length === 0" class="no-comment">沒有評論資料</div>
    <div v-else>
      <div v-for="comment in comments" :key="comment.commentId" class="comment-card">
        <div class="comment-header">
          <span class="comment-title">{{ comment.title }}</span>
          <span class="comment-date">{{ formatDateTime(comment.commentDate) }}</span>
        </div>
        <div class="comment-stars">
          <div class="comment-star-row">
            <span>環境：</span><span v-html="renderStars(comment.enviromentStar)" />
          </div>
          <div class="comment-star-row">
            <span>餐點：</span><span v-html="renderStars(comment.foodStar)" />
          </div>
          <div class="comment-star-row">
            <span>服務：</span><span v-html="renderStars(comment.serviceStar)" />
          </div>
        </div>
        
        <!-- 天氣資訊區塊 -->
        <div v-if="comment.weatherInfo" class="weather-info">
          <div class="weather-icon">🌤️</div>
          <div class="weather-text">{{ comment.weatherInfo }}</div>
        </div>
        
        <div class="comment-content">{{ comment.content }}</div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'

// 備註：comments 由父層傳入
const props = defineProps({
  comments: {
    type: Array,
    default: () => []
  }
})

// 格式化日期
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
</script>

<style scoped>
.comment-list {
  display: flex;
  flex-direction: column;
  gap: 16px;
}
.comment-item {
  display: flex;
  gap: 12px;
  align-items: flex-start;
}
.comment-avatar {
  width: 48px;
  height: 48px;
  border-radius: 50%;
}
.comment-content {
  flex: 1;
}
.comment-header {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 15px;
  margin-bottom: 4px;
}
.comment-user {
  font-weight: bold;
}
.comment-date {
  color: #888;
  font-size: 13px;
}
.comment-text {
  font-size: 15px;
  color: #333;
}
.comment-stars {
  margin-bottom: 10px;
  font-size: 13px;
  color: #666;
  display: flex;
  flex-direction: row;
  gap: 18px;
  align-items: center;
}
.comment-star-row {
  display: flex;
  align-items: center;
  gap: 4px;
}

.weather-info {
  display: flex;
  align-items: center;
  gap: 8px;
  margin: 8px 0;
  padding: 8px 12px;
  background-color: #f0f8ff;
  border-radius: 6px;
  border-left: 3px solid #4a90e2;
}

.weather-icon {
  font-size: 16px;
}

.weather-text {
  font-size: 13px;
  color: #4a90e2;
  font-weight: 500;
}
</style> 