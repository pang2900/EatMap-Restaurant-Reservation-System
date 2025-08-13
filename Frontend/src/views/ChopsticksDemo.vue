<template>
  <div class="chopsticks-demo">
    <div class="demo-header">
      <h1 class="demo-title">🥢 筷子游標互動體驗</h1>
      <p class="demo-subtitle">移動鼠標體驗真實的雙筷子游標，點擊時會看到夾取動作！</p>
      <div class="demo-instructions">
        <div class="instruction-item">
          <span class="instruction-icon">👆</span>
          <span>點擊任何元素看筷子夾取動作</span>
        </div>
        <div class="instruction-item">
          <span class="instruction-icon">🍜</span>
          <span>懸停在美食元素上有特殊效果</span>
        </div>
        <div class="instruction-item">
          <span class="instruction-icon">🎯</span>
          <span>懸停在按鈕上筷子會準備動作</span>
        </div>
      </div>
    </div>

    <div class="demo-content">
      <!-- 美食卡片區域 -->
      <div class="food-section">
        <h2>美食推薦</h2>
        <div class="food-grid">
          <div 
            v-for="food in foodItems" 
            :key="food.id"
            class="food-item restaurant-item"
            @click="handleFoodClick(food)"
          >
            <div class="food-image">
              <span class="food-emoji">{{ food.emoji }}</span>
            </div>
            <div class="food-info">
              <h3>{{ food.name }}</h3>
              <p>{{ food.description }}</p>
              <div class="food-rating">
                <span class="stars">{{ '⭐'.repeat(food.rating) }}</span>
                <span class="rating-text">{{ food.rating }}/5</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- 互動按鈕區域 -->
      <div class="button-section">
        <h2>互動按鈕</h2>
        <div class="button-grid">
          <el-button 
            type="primary" 
            size="large"
            @click="showMessage('primary')"
            class="demo-button"
          >
            <i class="fas fa-utensils"></i>
            點我試試
          </el-button>
          
          <el-button 
            type="success" 
            size="large"
            @click="showMessage('success')"
            class="demo-button"
          >
            <i class="fas fa-heart"></i>
            收藏美食
          </el-button>
          
          <el-button 
            type="warning" 
            size="large"
            @click="showMessage('warning')"
            class="demo-button"
          >
            <i class="fas fa-star"></i>
            評價餐廳
          </el-button>
          
          <el-button 
            type="danger" 
            size="large"
            @click="showMessage('danger')"
            class="demo-button"
          >
            <i class="fas fa-fire"></i>
            熱門推薦
          </el-button>
        </div>
      </div>

      <!-- 連結區域 -->
      <div class="link-section">
        <h2>導航連結</h2>
        <div class="link-grid">
          <router-link to="/restaurants" class="demo-link">
            <i class="fas fa-search"></i>
            尋找餐廳
          </router-link>
          
          <router-link to="/member/dashboard" class="demo-link">
            <i class="fas fa-user"></i>
            會員中心
          </router-link>
          
          <a href="#" @click.prevent="showMessage('link')" class="demo-link">
            <i class="fas fa-info-circle"></i>
            關於我們
          </a>
          
          <a href="#" @click.prevent="showMessage('contact')" class="demo-link">
            <i class="fas fa-envelope"></i>
            聯絡我們
          </a>
        </div>
      </div>

      <!-- 特殊效果區域 -->
      <div class="special-section">
        <h2>特殊效果</h2>
        <div class="special-grid">
          <div 
            class="special-item clickable"
            @click="triggerSpecialEffect('fireworks')"
          >
            <span class="special-emoji">🎆</span>
            <p>煙火效果</p>
          </div>
          
          <div 
            class="special-item clickable"
            @click="triggerSpecialEffect('confetti')"
          >
            <span class="special-emoji">🎊</span>
            <p>彩帶效果</p>
          </div>
          
          <div 
            class="special-item clickable"
            @click="triggerSpecialEffect('sparkle')"
          >
            <span class="special-emoji">✨</span>
            <p>閃爍效果</p>
          </div>
          
          <div 
            class="special-item clickable"
            @click="triggerSpecialEffect('food')"
          >
            <span class="special-emoji">🍜</span>
            <p>美食爆炸</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref } from 'vue'
import { ElMessage } from 'element-plus'

export default {
  name: 'ChopsticksDemo',
  setup() {
    const foodItems = ref([
      {
        id: 1,
        name: '台式牛肉麵',
        description: '濃郁湯頭配上Q彈麵條',
        emoji: '🍜',
        rating: 5
      },
      {
        id: 2,
        name: '日式壽司',
        description: '新鮮魚料搭配醋飯',
        emoji: '🍣',
        rating: 4
      },
      {
        id: 3,
        name: '韓式烤肉',
        description: '香嫩烤肉配泡菜',
        emoji: '🥩',
        rating: 5
      },
      {
        id: 4,
        name: '義式披薩',
        description: '薄脆餅皮配豐富配料',
        emoji: '🍕',
        rating: 4
      },
      {
        id: 5,
        name: '中式小籠包',
        description: '皮薄餡多湯汁豐富',
        emoji: '🥟',
        rating: 5
      },
      {
        id: 6,
        name: '泰式咖哩',
        description: '香辣濃郁椰漿咖哩',
        emoji: '🍛',
        rating: 4
      }
    ])

    const handleFoodClick = (food) => {
      ElMessage({
        message: `你選擇了 ${food.name}！${food.emoji}`,
        type: 'success',
        duration: 3000,
        showClose: true
      })
    }

    const showMessage = (type) => {
      const messages = {
        primary: '筷子夾到了美味的食物！🥢',
        success: '成功收藏到你的美食清單！❤️',
        warning: '感謝你的評價！⭐',
        danger: '發現熱門美食！🔥',
        link: '筷子游標讓瀏覽更有趣！',
        contact: '歡迎聯絡我們！📧'
      }

      ElMessage({
        message: messages[type] || '筷子游標互動成功！',
        type: type === 'danger' ? 'warning' : type,
        duration: 2500,
        showClose: true
      })
    }

    const triggerSpecialEffect = (effectType) => {
      const effects = {
        fireworks: '🎆 煙火綻放！',
        confetti: '🎊 彩帶飛舞！',
        sparkle: '✨ 閃閃發光！',
        food: '🍜 美食大爆發！'
      }

      ElMessage({
        message: effects[effectType],
        type: 'success',
        duration: 3000,
        showClose: true
      })

      // 添加視覺效果
      createVisualEffect(effectType)
    }

    const createVisualEffect = (effectType) => {
      // 這裡可以添加更多視覺效果
      const body = document.body
      body.style.animation = `${effectType}-effect 0.5s ease-out`
      
      setTimeout(() => {
        body.style.animation = ''
      }, 500)
    }

    return {
      foodItems,
      handleFoodClick,
      showMessage,
      triggerSpecialEffect
    }
  }
}
</script>

<style scoped>
.chopsticks-demo {
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem;
  min-height: 100vh;
}

.demo-header {
  text-align: center;
  margin-bottom: 3rem;
  padding: 2rem;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  border-radius: 20px;
  color: white;
}

.demo-title {
  font-size: 2.5rem;
  margin-bottom: 1rem;
  font-weight: 700;
}

.demo-subtitle {
  font-size: 1.2rem;
  opacity: 0.9;
  margin: 0 0 1.5rem 0;
}

.demo-instructions {
  display: flex;
  justify-content: center;
  gap: 2rem;
  flex-wrap: wrap;
  margin-top: 1rem;
}

.instruction-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  background: rgba(255, 255, 255, 0.1);
  padding: 0.5rem 1rem;
  border-radius: 20px;
  font-size: 0.9rem;
}

.instruction-icon {
  font-size: 1.2rem;
}

.demo-content {
  display: flex;
  flex-direction: column;
  gap: 3rem;
}

/* 美食區域 */
.food-section h2,
.button-section h2,
.link-section h2,
.special-section h2 {
  font-size: 1.8rem;
  margin-bottom: 1.5rem;
  color: #333;
  text-align: center;
}

.food-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 1.5rem;
}

.food-item {
  background: white;
  border-radius: 16px;
  padding: 1.5rem;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 1rem;
}

.food-item:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.food-image {
  width: 80px;
  height: 80px;
  border-radius: 50%;
  background: linear-gradient(135deg, #ff6b35, #f7931e);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.food-emoji {
  font-size: 2.5rem;
}

.food-info h3 {
  margin: 0 0 0.5rem 0;
  font-size: 1.3rem;
  color: #333;
}

.food-info p {
  margin: 0 0 0.8rem 0;
  color: #666;
  font-size: 0.95rem;
}

.food-rating {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

.stars {
  font-size: 1rem;
}

.rating-text {
  font-size: 0.9rem;
  color: #888;
}

/* 按鈕區域 */
.button-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1.5rem;
  justify-items: center;
}

.demo-button {
  width: 100%;
  max-width: 250px;
  height: 60px;
  font-size: 1.1rem;
  font-weight: 600;
  border-radius: 30px;
  transition: all 0.3s ease;
}

.demo-button:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 20px rgba(0, 0, 0, 0.15);
}

/* 連結區域 */
.link-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 1.5rem;
}

.demo-link {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0.5rem;
  padding: 1rem 1.5rem;
  background: white;
  border: 2px solid #e0e0e0;
  border-radius: 12px;
  text-decoration: none;
  color: #333;
  font-weight: 600;
  transition: all 0.3s ease;
}

.demo-link:hover {
  background: #f8f9fa;
  border-color: #007bff;
  color: #007bff;
  transform: translateY(-2px);
  text-decoration: none;
}

/* 特殊效果區域 */
.special-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 1.5rem;
}

.special-item {
  background: white;
  border-radius: 16px;
  padding: 2rem 1rem;
  text-align: center;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  transition: all 0.3s ease;
  cursor: pointer;
}

.special-item:hover {
  transform: translateY(-4px) scale(1.05);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.special-emoji {
  font-size: 3rem;
  display: block;
  margin-bottom: 1rem;
}

.special-item p {
  margin: 0;
  font-weight: 600;
  color: #333;
}

/* 響應式設計 */
@media (max-width: 768px) {
  .chopsticks-demo {
    padding: 1rem;
  }
  
  .demo-title {
    font-size: 2rem;
  }
  
  .demo-subtitle {
    font-size: 1rem;
  }
  
  .food-grid,
  .button-grid,
  .link-grid,
  .special-grid {
    grid-template-columns: 1fr;
  }
  
  .food-item {
    flex-direction: column;
    text-align: center;
  }
}

/* 特殊效果動畫 */
@keyframes fireworks-effect {
  0% { background-color: transparent; }
  50% { background-color: rgba(255, 107, 53, 0.1); }
  100% { background-color: transparent; }
}

@keyframes confetti-effect {
  0% { background-color: transparent; }
  50% { background-color: rgba(103, 194, 58, 0.1); }
  100% { background-color: transparent; }
}

@keyframes sparkle-effect {
  0% { background-color: transparent; }
  50% { background-color: rgba(255, 215, 0, 0.1); }
  100% { background-color: transparent; }
}

@keyframes food-effect {
  0% { background-color: transparent; }
  50% { background-color: rgba(255, 165, 0, 0.1); }
  100% { background-color: transparent; }
}
</style>