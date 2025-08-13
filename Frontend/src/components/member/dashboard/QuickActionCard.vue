<template>
  <el-card 
    class="quick-action-card" 
    shadow="hover" 
    :body-style="{ padding: '20px' }"
    @click="handleClick"
  >
    <div class="action-content">
      <div class="action-icon">
        <el-icon :size="32" :color="iconColor">
          <component :is="icon" />
        </el-icon>
      </div>
      <div class="action-info">
        <h4>{{ title }}</h4>
        <p>{{ description }}</p>
      </div>
      <div class="action-arrow">
        <el-icon><ArrowRight /></el-icon>
      </div>
    </div>
  </el-card>
</template>

<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowRight } from '@element-plus/icons-vue'

const props = defineProps({
  icon: {
    type: [String, Object],
    required: true
  },
  title: {
    type: String,
    required: true
  },
  description: {
    type: String,
    required: true
  },
  to: {
    type: [String, Object],
    default: null
  },
  iconColor: {
    type: String,
    default: '#409eff'
  }
})

const emit = defineEmits(['click'])
const router = useRouter()

const handleClick = () => {
  if (props.to) {
    router.push(props.to)
  }
  emit('click')
}
</script>

<style scoped>
.quick-action-card {
  cursor: pointer;
  transition: all 0.3s ease;
  height: 100%;
}

.quick-action-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.action-content {
  display: flex;
  align-items: center;
  gap: 16px;
  height: 100%;
}

.action-icon {
  flex-shrink: 0;
  width: 48px;
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: rgba(64, 158, 255, 0.1);
  border-radius: 12px;
}

.action-info {
  flex: 1;
}

.action-info h4 {
  margin: 0 0 4px 0;
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.action-info p {
  margin: 0;
  font-size: 14px;
  color: #909399;
  line-height: 1.4;
}

.action-arrow {
  flex-shrink: 0;
  color: #c0c4cc;
  transition: color 0.3s ease;
}

.quick-action-card:hover .action-arrow {
  color: #409eff;
}

@media (max-width: 768px) {
  .action-content {
    gap: 12px;
  }
  
  .action-icon {
    width: 40px;
    height: 40px;
  }
  
  .action-info h4 {
    font-size: 15px;
  }
  
  .action-info p {
    font-size: 13px;
  }
}
</style>