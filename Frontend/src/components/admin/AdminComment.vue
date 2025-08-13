<template>
    <div class="comment-card">
      <div class="comment-header">
        <span class="comment-title">{{ comment.title }}</span>
        <span class="comment-date">{{ formatDateTime(comment.commentDate) }}</span>
      </div>
      <div class="comment-stars">
        <div class="comment-star-row">
          <span>環境：</span><span v-html="renderStars(comment.environmentStar)" />
        </div>
        <div class="comment-star-row">
          <span>餐點：</span><span v-html="renderStars(comment.foodStar)" />
        </div>
        <div class="comment-star-row">
          <span>服務：</span><span v-html="renderStars(comment.serviceStar)" />
        </div>
      </div>
      <div class="comment-content">{{ comment.content }}</div>
      <div v-if="comment.photos && comment.photos.length > 0 && comment.photos.some(photo => photo.photoURL)" class="comment-photos">
        <div class="photo-grid">
          <div 
            v-for="photo in comment.photos.filter(photo => photo.photoURL)" 
            :key="photo.photoURL" 
            class="photo-item"
          >
            <img 
              :src="getPhotoUrl(photo.photoURL)" 
              :alt="`評論照片`"
              @click="viewPhoto(photo)"
              class="photo-image"
            />
          </div>
        </div>
      </div>
      <div class="comment-actions">
        <el-button size="small" type="primary" @click="$emit('edit', comment)">修改</el-button>
        <el-button size="small" type="danger" @click="$emit('delete', comment.commentId)">刪除</el-button>
      </div>
    </div>
  </template>
  
  <script setup>
  const props = defineProps({
    comment: {
      type: Object,
      required: true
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
  
  // 處理照片 URL
  const getPhotoUrl = (photoURL) => {
    if (!photoURL) return ''
    // 如果已經是完整 URL，直接返回
    if (photoURL.startsWith('http://') || photoURL.startsWith('https://')) {
      return photoURL
    }
    // 如果是相對路徑，加上 API 前綴
    if (photoURL.startsWith('/images/')) {
      return photoURL
    }
    // 其他情況直接返回
    return photoURL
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
    gap: 24px;
  }
  
  .no-comments {
    color: #888;
    text-align: center;
    padding: 20px;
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
    border-bottom: 1px solid #f0f0f0;
    padding-bottom: 16px;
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
    margin-top: 8px;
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
  
  /* 新增照片顯示區域的樣式 */
  .comment-photos {
    margin-top: 10px;
    padding: 10px;
    background-color: #f9f9f9;
    border-radius: 8px;
    display: flex;
    justify-content: flex-start;
    align-items: flex-start;
    overflow-x: auto;
    box-shadow: 0 1px 4px rgba(0,0,0,0.04);
  }

  .photo-grid {
    display: flex;
    gap: 12px;
    flex-wrap: wrap;
    width: 100%;
  }

  .photo-item {
    position: relative;
    border-radius: 8px;
    overflow: hidden;
    cursor: pointer;
    border: 1px solid #eee;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.06);
    width: 110px;
    height: 110px;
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