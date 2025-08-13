/**
 * 簡單的路由結構驗證腳本
 * 不依賴複雜的模組導入，直接驗證基本結構
 */

// 基本的路由結構定義（簡化版）
const RouteGroups = {
  DASHBOARD: 'dashboard',
  USERS: 'users',
  RESTAURANTS: 'restaurants',
  OPERATIONS: 'operations',
  NOTIFICATIONS: 'notifications',
  REPORTS: 'reports',
  SYSTEM: 'system'
}

const RouteStatus = {
  ACTIVE: 'active',
  DEVELOPMENT: 'development',
  HIDDEN: 'hidden',
  DEPRECATED: 'deprecated'
}

// 簡化的路由結構（用於驗證）
const SimpleRouteStructure = {
  [RouteGroups.DASHBOARD]: {
    basePath: '/admin/dashboard',
    routes: [
      {
        name: 'AdminDashboard',
        path: '',
        meta: {
          title: '管理儀表板',
          icon: 'fas fa-chart-line',
          breadcrumb: ['儀表板', '管理儀表板'],
          group: RouteGroups.DASHBOARD,
          status: RouteStatus.ACTIVE
        }
      }
    ]
  },
  [RouteGroups.USERS]: {
    basePath: '/admin/users',
    routes: [
      {
        name: 'AdminUserManagement',
        path: '',
        meta: {
          title: '用戶管理',
          icon: 'fas fa-users',
          breadcrumb: ['用戶管理', '用戶管理'],
          group: RouteGroups.USERS,
          status: RouteStatus.ACTIVE
        }
      },
      {
        name: 'AdminUserRoles',
        path: 'roles',
        meta: {
          title: '角色權限管理',
          icon: 'fas fa-user-shield',
          breadcrumb: ['用戶管理', '角色權限管理'],
          group: RouteGroups.USERS,
          status: RouteStatus.ACTIVE
        }
      }
    ]
  },
  [RouteGroups.RESTAURANTS]: {
    basePath: '/admin/restaurants',
    routes: [
      {
        name: 'AdminRestaurantManagement',
        path: '',
        meta: {
          title: '餐廳列表',
          icon: 'fas fa-store',
          breadcrumb: ['餐廳管理', '餐廳列表'],
          group: RouteGroups.RESTAURANTS,
          status: RouteStatus.ACTIVE
        }
      },
      {
        name: 'AdminRestaurantApproval',
        path: 'approvals',
        meta: {
          title: '餐廳審核',
          icon: 'fas fa-clipboard-check',
          breadcrumb: ['餐廳管理', '餐廳審核'],
          group: RouteGroups.RESTAURANTS,
          status: RouteStatus.ACTIVE
        }
      }
    ]
  }
}

/**
 * 驗證路由結構基本規則
 */
function validateBasicStructure() {
  console.log('🔍 驗證路由結構基本規則...\n')
  
  let allValid = true
  const errors = []
  const warnings = []

  // 1. 檢查分組完整性
  console.log('1. 檢查分組完整性')
  const expectedGroups = Object.values(RouteGroups)
  const actualGroups = Object.keys(SimpleRouteStructure)
  const missingGroups = expectedGroups.filter(group => !actualGroups.includes(group))
  
  if (missingGroups.length > 0) {
    errors.push(`缺少分組: ${missingGroups.join(', ')}`)
    allValid = false
  } else {
    console.log('   ✅ 所有必需分組都存在')
  }

  // 2. 檢查路由命名規範
  console.log('\n2. 檢查路由命名規範')
  let namingValid = true
  Object.values(SimpleRouteStructure).forEach(group => {
    group.routes.forEach(route => {
      if (!route.name.startsWith('Admin')) {
        errors.push(`路由名稱不符合規範: ${route.name}`)
        namingValid = false
        allValid = false
      }
      if (!/^Admin[A-Z][a-zA-Z]*$/.test(route.name)) {
        warnings.push(`路由名稱格式建議改進: ${route.name}`)
      }
    })
  })
  console.log(`   ${namingValid ? '✅' : '❌'} 路由命名規範檢查`)

  // 3. 檢查路徑規範
  console.log('\n3. 檢查路徑規範')
  let pathValid = true
  Object.entries(SimpleRouteStructure).forEach(([groupKey, group]) => {
    if (!group.basePath.startsWith('/admin/')) {
      errors.push(`基礎路徑不符合規範: ${group.basePath}`)
      pathValid = false
      allValid = false
    }
    if (!/^\/admin\/[a-z]+$/.test(group.basePath)) {
      warnings.push(`基礎路徑格式建議改進: ${group.basePath}`)
    }
  })
  console.log(`   ${pathValid ? '✅' : '❌'} 路徑規範檢查`)

  // 4. 檢查路由唯一性
  console.log('\n4. 檢查路由唯一性')
  const routeNames = []
  const routePaths = []
  
  Object.values(SimpleRouteStructure).forEach(group => {
    group.routes.forEach(route => {
      routeNames.push(route.name)
      const fullPath = route.path 
        ? `${group.basePath}/${route.path}`.replace(/\/+/g, '/')
        : group.basePath
      routePaths.push(fullPath)
    })
  })

  const uniqueNames = new Set(routeNames)
  const uniquePaths = new Set(routePaths)
  
  const namesUnique = routeNames.length === uniqueNames.size
  const pathsUnique = routePaths.length === uniquePaths.size
  
  if (!namesUnique) {
    errors.push('存在重複的路由名稱')
    allValid = false
  }
  if (!pathsUnique) {
    errors.push('存在重複的路由路徑')
    allValid = false
  }
  
  console.log(`   ${namesUnique ? '✅' : '❌'} 路由名稱唯一性`)
  console.log(`   ${pathsUnique ? '✅' : '❌'} 路由路徑唯一性`)

  // 5. 檢查元數據完整性
  console.log('\n5. 檢查元數據完整性')
  let metaValid = true
  Object.values(SimpleRouteStructure).forEach(group => {
    group.routes.forEach(route => {
      const requiredFields = ['title', 'breadcrumb', 'group']
      requiredFields.forEach(field => {
        if (!route.meta[field]) {
          errors.push(`路由 ${route.name} 缺少必需的元數據字段: ${field}`)
          metaValid = false
          allValid = false
        }
      })
      
      if (route.meta.breadcrumb && !Array.isArray(route.meta.breadcrumb)) {
        errors.push(`路由 ${route.name} 的 breadcrumb 必須是數組`)
        metaValid = false
        allValid = false
      }
    })
  })
  console.log(`   ${metaValid ? '✅' : '❌'} 元數據完整性`)

  // 6. 統計資訊
  console.log('\n6. 統計資訊')
  const totalRoutes = routeNames.length
  const totalGroups = Object.keys(SimpleRouteStructure).length
  
  let statusCounts = {
    [RouteStatus.ACTIVE]: 0,
    [RouteStatus.HIDDEN]: 0,
    [RouteStatus.DEVELOPMENT]: 0
  }
  
  Object.values(SimpleRouteStructure).forEach(group => {
    group.routes.forEach(route => {
      const status = route.meta.status || RouteStatus.ACTIVE
      statusCounts[status] = (statusCounts[status] || 0) + 1
    })
  })
  
  console.log(`   📊 總分組數: ${totalGroups}`)
  console.log(`   📊 總路由數: ${totalRoutes}`)
  console.log(`   📊 活躍路由: ${statusCounts[RouteStatus.ACTIVE]}`)
  console.log(`   📊 隱藏路由: ${statusCounts[RouteStatus.HIDDEN]}`)
  console.log(`   📊 開發中路由: ${statusCounts[RouteStatus.DEVELOPMENT]}`)

  // 顯示錯誤和警告
  if (errors.length > 0) {
    console.log('\n❌ 發現錯誤:')
    errors.forEach(error => console.log(`   - ${error}`))
  }
  
  if (warnings.length > 0) {
    console.log('\n⚠️  警告:')
    warnings.forEach(warning => console.log(`   - ${warning}`))
  }

  // 總結
  console.log('\n📋 驗證總結')
  if (allValid) {
    console.log('🎉 所有基本驗證都通過！路由結構設計符合規範。')
  } else {
    console.log('⚠️  部分驗證未通過，請檢查上述錯誤。')
  }

  return {
    isValid: allValid,
    errors,
    warnings,
    statistics: {
      totalGroups,
      totalRoutes,
      statusCounts
    }
  }
}

/**
 * 顯示路由結構概覽
 */
function showRouteOverview() {
  console.log('\n📋 路由結構概覽\n')

  const groupTitles = {
    [RouteGroups.DASHBOARD]: '📊 儀表板',
    [RouteGroups.USERS]: '👥 用戶管理',
    [RouteGroups.RESTAURANTS]: '🍽️ 餐廳管理',
    [RouteGroups.OPERATIONS]: '📋 營運管理',
    [RouteGroups.NOTIFICATIONS]: '🔔 通知管理',
    [RouteGroups.REPORTS]: '📊 報表統計',
    [RouteGroups.SYSTEM]: '⚙️ 系統管理'
  }

  Object.entries(SimpleRouteStructure).forEach(([groupKey, group]) => {
    console.log(`${groupTitles[groupKey] || groupKey} (${group.basePath})`)
    
    group.routes.forEach(route => {
      const status = route.meta.status || RouteStatus.ACTIVE
      const statusIcon = {
        [RouteStatus.ACTIVE]: '✅',
        [RouteStatus.HIDDEN]: '🔒',
        [RouteStatus.DEVELOPMENT]: '🚧'
      }[status] || '❓'

      const fullPath = route.path 
        ? `${group.basePath}/${route.path}`.replace(/\/+/g, '/')
        : group.basePath

      console.log(`   ${statusIcon} ${route.meta.title} (${route.name})`)
      console.log(`      路徑: ${fullPath}`)
    })
    console.log('')
  })
}

/**
 * 驗證命名規範
 */
function validateNamingConventions() {
  console.log('\n🏷️  命名規範驗證\n')

  const conventions = {
    routeName: {
      pattern: /^Admin[A-Z][a-zA-Z]*$/,
      description: 'Admin{Group}{Feature}[{Action}]',
      examples: ['AdminDashboard', 'AdminUserManagement', 'AdminRestaurantApproval']
    },
    basePath: {
      pattern: /^\/admin\/[a-z]+$/,
      description: '/admin/{group}',
      examples: ['/admin/dashboard', '/admin/users', '/admin/restaurants']
    },
    routePath: {
      pattern: /^[a-z/:]*$/,
      description: '{feature}[/{action}][/{id}]',
      examples: ['', 'roles', 'approvals', ':id']
    }
  }

  Object.entries(conventions).forEach(([type, convention]) => {
    console.log(`${type} 規範:`)
    console.log(`   格式: ${convention.description}`)
    console.log(`   範例: ${convention.examples.join(', ')}`)
    console.log('')
  })
}

// 執行驗證
console.log('🚀 開始路由結構設計驗證\n')
console.log('=' .repeat(50))

validateNamingConventions()
const result = validateBasicStructure()
showRouteOverview()

console.log('=' .repeat(50))
console.log(`\n✨ 驗證完成！結果: ${result.isValid ? '通過' : '需要修正'}`)

export {
  validateBasicStructure,
  showRouteOverview,
  validateNamingConventions
}