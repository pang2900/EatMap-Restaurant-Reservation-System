/**
 * 路由結構驗證腳本
 * 
 * 用於驗證新設計的路由結構是否正確
 */

import {
  RouteStructure,
  RouteGroups,
  RouteStatus,
  RouteRedirects,
  validateRouteStructure,
  getRouteStatistics
} from './routeStructure.js'

import {
  generateAdminRoutes,
  getRouteNames,
  getRoutePathMap,
  validateRouteConfiguration,
  getRouteStatistics as getGeneratorStatistics
} from './routeGenerator.js'

import {
  validateMigrationConfig,
  getMigrationStatistics
} from '../utils/routeMigration.js'

/**
 * 執行完整的路由結構驗證
 */
function runValidation() {
  console.log('🔍 開始驗證路由結構設計...\n')

  // 1. 驗證路由結構基本配置
  console.log('1. 驗證路由結構基本配置')
  const structureValid = validateRouteStructure()
  console.log(`   ✅ 路由結構驗證: ${structureValid ? '通過' : '失敗'}`)

  // 2. 驗證路由配置生成
  console.log('\n2. 驗證路由配置生成')
  const configValidation = validateRouteConfiguration()
  console.log(`   ✅ 路由配置驗證: ${configValidation.isValid ? '通過' : '失敗'}`)
  
  if (!configValidation.isValid) {
    console.log('   ❌ 錯誤:')
    configValidation.errors.forEach(error => console.log(`      - ${error}`))
  }
  
  if (configValidation.warnings.length > 0) {
    console.log('   ⚠️  警告:')
    configValidation.warnings.forEach(warning => console.log(`      - ${warning}`))
  }

  // 3. 驗證遷移配置
  console.log('\n3. 驗證遷移配置')
  const migrationValidation = validateMigrationConfig()
  console.log(`   ✅ 遷移配置驗證: ${migrationValidation.isValid ? '通過' : '失敗'}`)
  
  if (!migrationValidation.isValid) {
    console.log('   ❌ 錯誤:')
    migrationValidation.errors.forEach(error => console.log(`      - ${error}`))
  }

  // 4. 檢查路由唯一性
  console.log('\n4. 檢查路由唯一性')
  const routeNames = getRouteNames()
  const uniqueNames = new Set(routeNames)
  const namesUnique = routeNames.length === uniqueNames.size
  console.log(`   ✅ 路由名稱唯一性: ${namesUnique ? '通過' : '失敗'}`)
  
  const pathMap = getRoutePathMap()
  const paths = Object.values(pathMap)
  const uniquePaths = new Set(paths)
  const pathsUnique = paths.length === uniquePaths.size
  console.log(`   ✅ 路由路徑唯一性: ${pathsUnique ? '通過' : '失敗'}`)

  // 5. 顯示統計資訊
  console.log('\n5. 路由統計資訊')
  const stats = getRouteStatistics()
  console.log(`   📊 總路由數量: ${stats.totalRoutes}`)
  console.log(`   📊 活躍路由: ${stats.activeRoutes}`)
  console.log(`   📊 隱藏路由: ${stats.hiddenRoutes}`)
  console.log(`   📊 開發中路由: ${stats.developmentRoutes}`)
  console.log(`   📊 分組數量: ${stats.groups}`)

  // 6. 顯示遷移統計
  console.log('\n6. 遷移統計資訊')
  const migrationStats = getMigrationStatistics()
  console.log(`   📊 總遷移數量: ${migrationStats.total}`)
  console.log(`   📊 已完成遷移: ${migrationStats.completed}`)
  console.log(`   📊 待處理遷移: ${migrationStats.pending}`)
  console.log(`   📊 進行中遷移: ${migrationStats.inProgress}`)
  console.log(`   📊 完成率: ${migrationStats.completionRate}%`)

  // 7. 檢查分組完整性
  console.log('\n7. 檢查分組完整性')
  const expectedGroups = Object.values(RouteGroups)
  const actualGroups = Object.keys(RouteStructure)
  const groupsComplete = expectedGroups.every(group => actualGroups.includes(group))
  console.log(`   ✅ 分組完整性: ${groupsComplete ? '通過' : '失敗'}`)

  // 8. 檢查命名規範
  console.log('\n8. 檢查命名規範')
  let namingValid = true
  Object.values(RouteStructure).forEach(group => {
    group.routes.forEach(route => {
      if (!route.name.startsWith('Admin')) {
        console.log(`   ❌ 路由名稱不符合規範: ${route.name}`)
        namingValid = false
      }
    })
  })
  console.log(`   ✅ 命名規範: ${namingValid ? '通過' : '失敗'}`)

  // 9. 檢查路徑規範
  console.log('\n9. 檢查路徑規範')
  let pathValid = true
  Object.entries(RouteStructure).forEach(([groupKey, group]) => {
    if (!group.basePath.startsWith('/admin/')) {
      console.log(`   ❌ 基礎路徑不符合規範: ${group.basePath}`)
      pathValid = false
    }
  })
  console.log(`   ✅ 路徑規範: ${pathValid ? '通過' : '失敗'}`)

  // 10. 生成路由配置測試
  console.log('\n10. 生成路由配置測試')
  try {
    const adminRoutes = generateAdminRoutes()
    const hasValidStructure = adminRoutes && 
                             adminRoutes.path === '/admin' && 
                             Array.isArray(adminRoutes.children) &&
                             adminRoutes.children.length > 0
    console.log(`   ✅ 路由配置生成: ${hasValidStructure ? '通過' : '失敗'}`)
  } catch (error) {
    console.log(`   ❌ 路由配置生成失敗: ${error.message}`)
  }

  // 總結
  console.log('\n📋 驗證總結')
  const allValid = structureValid && 
                   configValidation.isValid && 
                   migrationValidation.isValid && 
                   namesUnique && 
                   pathsUnique && 
                   groupsComplete && 
                   namingValid && 
                   pathValid

  if (allValid) {
    console.log('🎉 所有驗證都通過！路由結構設計正確。')
  } else {
    console.log('⚠️  部分驗證未通過，請檢查上述錯誤。')
  }

  return allValid
}

/**
 * 顯示路由結構詳細資訊
 */
function showRouteDetails() {
  console.log('\n📋 路由結構詳細資訊\n')

  Object.entries(RouteStructure).forEach(([groupKey, group]) => {
    const groupTitles = {
      [RouteGroups.DASHBOARD]: '儀表板',
      [RouteGroups.USERS]: '用戶管理',
      [RouteGroups.RESTAURANTS]: '餐廳管理',
      [RouteGroups.OPERATIONS]: '營運管理',
      [RouteGroups.NOTIFICATIONS]: '通知管理',
      [RouteGroups.REPORTS]: '報表統計',
      [RouteGroups.SYSTEM]: '系統管理'
    }

    console.log(`📁 ${groupTitles[groupKey] || groupKey} (${group.basePath})`)
    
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

      console.log(`   ${statusIcon} ${route.meta.title}`)
      console.log(`      路由名稱: ${route.name}`)
      console.log(`      路由路徑: ${fullPath}`)
      console.log(`      狀態: ${status}`)
      console.log(`      麵包屑: ${route.meta.breadcrumb.join(' > ')}`)
      console.log('')
    })
  })
}

/**
 * 顯示重定向配置
 */
function showRedirects() {
  console.log('\n🔄 重定向配置\n')
  
  Object.entries(RouteRedirects).forEach(([from, to]) => {
    console.log(`   ${from} → ${to}`)
  })
}

// 如果直接執行此腳本
if (import.meta.url === `file://${process.argv[1]}`) {
  runValidation()
  showRouteDetails()
  showRedirects()
}

export {
  runValidation,
  showRouteDetails,
  showRedirects
}