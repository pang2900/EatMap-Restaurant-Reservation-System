<template>
  <!-- v-if ensures the route object is ready before rendering -->
  <div v-if="route.name" class="member-breadcrumb">
    <!-- 麵包屑導航 -->
    <el-breadcrumb separator="/" class="breadcrumb-nav">
      <el-breadcrumb-item 
        v-for="(item, index) in breadcrumbItems" 
        :key="index"
        :to="item.path"
      >
        <el-icon v-if="item.icon" class="breadcrumb-icon">
          <component :is="item.icon" />
        </el-icon>
        {{ item.title }}
      </el-breadcrumb-item>
    </el-breadcrumb>
    
    <!-- 頁面標題和描述 -->
    <div class="page-info">
      <h1 class="page-title">{{ currentPageTitle }}</h1>
      <p v-if="currentPageDescription" class="page-description">
        {{ currentPageDescription }}
      </p>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue'
import { useRoute } from 'vue-router'
import { 
  House, 
  User, 
  Calendar, 
  ChatDotRound, 
  Trophy, 
  Bell, 
  Shop 
} from '@element-plus/icons-vue'

const route = useRoute()

// 路由配置映射
const routeConfig = {
  '/member/center': {
    title: '會員中心',
    description: '管理您的個人資料、預約和評論',
    icon: House
  },
  '/member/profile': {
    title: '個人資料',
    description: '編輯和管理您的個人資訊',
    icon: User
  },
  '/member/reservations': {
    title: '預約記錄',
    description: '查看和管理您的餐廳預約',
    icon: Calendar
  },
  '/member/comments': {
    title: '評論管理',
    description: '管理您的餐廳評論和評分',
    icon: ChatDotRound
  },
  // '/member/points': {
  //   title: '積分記錄',
  //   description: '查看您的積分獲得和使用記錄',
  //   icon: Trophy
  // },
  '/member/notifications': {
    title: '通知中心',
    description: '查看系統通知和消息',
    icon: Bell
  },
  '/member/apply-restaurant-manager': {
    title: '申請餐廳管理',
    description: '申請成為餐廳管理員',
    icon: Shop
  }
}

// 計算屬性
const breadcrumbItems = computed(() => {
  const items = [
    {
      title: '首頁',
      path: '/',
      icon: House
    }
  ]

  const currentPath = route.path
  const pathSegments = currentPath.split('/').filter(segment => segment)

  // 構建麵包屑路徑
  let currentRoute = ''
  pathSegments.forEach((segment, index) => {
    currentRoute += `/${segment}`
    
    // 跳過中間的 member 段落，直接處理具體頁面
    if (segment === 'member' && index < pathSegments.length - 1) {
      return
    }

    const config = routeConfig[currentRoute]
    if (config) {
      items.push({
        title: config.title,
        path: currentRoute,
        icon: config.icon
      })
    }
  })

  // 處理動態路由（如預約詳情）
  if (route.name === 'ReservationDetail') {
    items.push({
      title: '預約詳情',
      path: route.path
    })
  } else if (route.name === 'ReservationEdit') {
    items.push({
      title: '編輯預約',
      path: route.path
    })
  } else if (route.name === 'ReservationCancel') {
    items.push({
      title: '取消預約',
      path: route.path
    })
  }

  return items
})

const currentPageTitle = computed(() => {
  const config = routeConfig[route.path]
  if (config) {
    return config.title
  }

  // 處理動態路由標題
  switch (route.name) {
    case 'ReservationDetail':
      return '預約詳情'
    case 'ReservationEdit':
      return '編輯預約'
    case 'ReservationCancel':
      return '取消預約'
    default:
      return '會員中心'
  }
})

const currentPageDescription = computed(() => {
  const config = routeConfig[route.path]
  if (config) {
    return config.description
  }

  // 處理動態路由描述
  switch (route.name) {
    case 'ReservationDetail':
      return '查看預約的詳細資訊'
    case 'ReservationEdit':
      return '修改預約資訊'
    case 'ReservationCancel':
      return '取消您的預約'
    default:
      return null
  }
})
</script>

<style scoped lang="scss">
@use '@/styles/variables' as vars;
@use '@/styles/mixins' as mixins;

.member-breadcrumb {
  display: flex;
  flex-direction: column;
  gap: vars.$spacing-sm;

  // 麵包屑導航
  .breadcrumb-nav {
    :deep(.el-breadcrumb__item) {
      .el-breadcrumb__inner {
        display: flex;
        align-items: center;
        color: vars.$text-secondary;
        font-size: vars.$font-size-sm;
        font-weight: vars.$font-weight-normal;
        transition: vars.$transition-base;

        &:hover {
          color: vars.$member-primary;
        }

        &.is-link {
          color: vars.$member-primary;
          
          &:hover {
            color: vars.$member-accent;
          }
        }
      }

      &:last-child {
        .el-breadcrumb__inner {
          color: vars.$text-primary;
          font-weight: vars.$font-weight-medium;
        }
      }
    }

    :deep(.el-breadcrumb__separator) {
      color: vars.$text-placeholder;
      margin: 0 vars.$spacing-xs;
    }
  }

  .breadcrumb-icon {
    margin-right: vars.$spacing-xs;
    font-size: vars.$font-size-xs;
  }

  // 頁面資訊區域
  .page-info {
    .page-title {
      margin: 0;
      font-size: vars.$h3-font-size;
      font-weight: vars.$font-weight-bold;
      color: vars.$text-primary;
      line-height: vars.$line-height-sm;

      @include mixins.media-down(md) {
        font-size: vars.$h4-font-size;
      }
    }

    .page-description {
      margin: vars.$spacing-xs 0 0 0;
      font-size: vars.$font-size-sm;
      color: vars.$text-secondary;
      line-height: vars.$line-height-base;

      @include mixins.media-down(md) {
        font-size: vars.$font-size-xs;
      }
    }
  }
}

// 響應式調整
@include mixins.media-down(md) {
  .member-breadcrumb {
    gap: vars.$spacing-xs;

    .breadcrumb-nav {
      :deep(.el-breadcrumb__item) {
        .el-breadcrumb__inner {
          font-size: vars.$font-size-xs;
        }
      }
    }
  }
}
</style>