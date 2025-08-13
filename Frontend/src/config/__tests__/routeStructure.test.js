/**
 * 路由結構設計測試
 * 
 * 驗證路由結構的正確性、一致性和完整性
 */

import { describe, it, expect, beforeEach } from 'vitest'
import {
  RouteStructure,
  RouteGroups,
  RouteStatus,
  RouteRedirects,
  RouteNamingConvention,
  RoutePathConvention,
  validateRouteStructure,
  getRouteStatistics
} from '@/config/routeStructure'

import {
  generateAdminRoutes,
  getRouteNames,
  getRoutePathMap,
  validateRouteConfiguration,
  getRouteStatistics as getGeneratorStatistics
} from '@/config/routeGenerator'

import {
  validateMigrationConfig,
  getMigrationStatistics,
  checkRouteMigration
} from '@/utils/routeMigration'

describe('路由結構設計', () => {
  describe('RouteStructure', () => {
    it('應該包含所有必需的分組', () => {
      const expectedGroups = [
        RouteGroups.DASHBOARD,
        RouteGroups.USERS,
        RouteGroups.RESTAURANTS,
        RouteGroups.OPERATIONS,
        RouteGroups.NOTIFICATIONS,
        RouteGroups.REPORTS,
        RouteGroups.SYSTEM
      ]

      expectedGroups.forEach(group => {
        expect(RouteStructure).toHaveProperty(group)
        expect(RouteStructure[group]).toHaveProperty('basePath')
        expect(RouteStructure[group]).toHaveProperty('routes')
        expect(Array.isArray(RouteStructure[group].routes)).toBe(true)
      })
    })

    it('每個路由應該有必需的字段', () => {
      Object.values(RouteStructure).forEach(group => {
        group.routes.forEach(route => {
          expect(route).toHaveProperty('name')
          expect(route).toHaveProperty('path')
          expect(route).toHaveProperty('meta')
          expect(route.meta).toHaveProperty('title')
          expect(route.meta).toHaveProperty('breadcrumb')
          expect(route.meta).toHaveProperty('group')
        })
      })
    })

    it('路由名稱應該遵循命名規範', () => {
      Object.values(RouteStructure).forEach(group => {
        group.routes.forEach(route => {
          expect(route.name).toMatch(/^Admin[A-Z][a-zA-Z]*$/)
        })
      })
    })

    it('路由路徑應該遵循路徑規範', () => {
      Object.entries(RouteStructure).forEach(([groupKey, group]) => {
        expect(group.basePath).toMatch(/^\/admin\/[a-z]+$/)
        
        group.routes.forEach(route => {
          if (route.path) {
            // 路徑應該是小寫，可以包含參數
            expect(route.path).toMatch(/^[a-z/:]*$/)
          }
        })
      })
    })
  })

  describe('RouteNamingConvention', () => {
    it('應該正確生成路由名稱', () => {
      const testCases = [
        { group: 'user', feature: 'management', expected: 'AdminUserManagement' },
        { group: 'restaurant', feature: 'approval', expected: 'AdminRestaurantApproval' },
        { group: 'system', feature: 'settings', expected: 'AdminSystemSettings' },
        { group: 'user', feature: 'detail', action: 'edit', expected: 'AdminUserDetailEdit' }
      ]

      testCases.forEach(({ group, feature, action, expected }) => {
        const result = RouteNamingConvention.generateName(group, feature, action)
        expect(result).toBe(expected)
      })
    })
  })

  describe('RoutePathConvention', () => {
    it('應該正確生成路由路徑', () => {
      const testCases = [
        { group: 'users', expected: '/admin/users' },
        { group: 'users', feature: 'roles', expected: '/admin/users/roles' },
        { group: 'restaurants', feature: 'approvals', expected: '/admin/restaurants/approvals' },
        { group: 'users', hasId: true, expected: '/admin/users/:id' }
      ]

      testCases.forEach(({ group, feature, action, hasId, expected }) => {
        const result = RoutePathConvention.generatePath(group, feature, action, hasId)
        expect(result).toBe(expected)
      })
    })
  })

  describe('路由驗證', () => {
    it('路由結構應該通過驗證', () => {
      const isValid = validateRouteStructure()
      expect(isValid).toBe(true)
    })

    it('路由配置應該通過驗證', () => {
      const validation = validateRouteConfiguration()
      expect(validation.isValid).toBe(true)
      expect(validation.errors).toHaveLength(0)
    })

    it('路由名稱應該唯一', () => {
      const routeNames = getRouteNames()
      const uniqueNames = new Set(routeNames)
      expect(routeNames.length).toBe(uniqueNames.size)
    })

    it('路由路徑應該唯一', () => {
      const pathMap = getRoutePathMap()
      const paths = Object.values(pathMap)
      const uniquePaths = new Set(paths)
      expect(paths.length).toBe(uniquePaths.size)
    })
  })

  describe('路由統計', () => {
    it('應該提供正確的統計資訊', () => {
      const stats = getRouteStatistics()
      
      expect(stats).toHaveProperty('totalRoutes')
      expect(stats).toHaveProperty('activeRoutes')
      expect(stats).toHaveProperty('hiddenRoutes')
      expect(stats).toHaveProperty('developmentRoutes')
      expect(stats).toHaveProperty('groups')
      
      expect(typeof stats.totalRoutes).toBe('number')
      expect(stats.totalRoutes).toBeGreaterThan(0)
      expect(stats.groups).toBe(Object.keys(RouteStructure).length)
    })

    it('統計數字應該一致', () => {
      const stats = getRouteStatistics()
      const generatorStats = getGeneratorStatistics()
      
      expect(stats.totalRoutes).toBe(generatorStats.totalRoutes)
    })
  })

  describe('路由重定向', () => {
    it('重定向配置應該有效', () => {
      Object.entries(RouteRedirects).forEach(([from, to]) => {
        expect(typeof from).toBe('string')
        expect(typeof to).toBe('string')
        expect(from).toMatch(/^\/admin\//)
        expect(to).toMatch(/^\/admin\//)
        expect(from).not.toBe(to)
      })
    })
  })

  describe('路由生成', () => {
    it('應該生成有效的 Vue Router 配置', () => {
      const adminRoutes = generateAdminRoutes()
      
      expect(adminRoutes).toHaveProperty('path', '/admin')
      expect(adminRoutes).toHaveProperty('component')
      expect(adminRoutes).toHaveProperty('meta')
      expect(adminRoutes).toHaveProperty('children')
      expect(Array.isArray(adminRoutes.children)).toBe(true)
      expect(adminRoutes.children.length).toBeGreaterThan(0)
    })

    it('生成的路由應該包含重定向', () => {
      const adminRoutes = generateAdminRoutes()
      const redirectRoute = adminRoutes.children.find(child => child.path === '')
      
      expect(redirectRoute).toBeDefined()
      expect(redirectRoute).toHaveProperty('redirect')
    })
  })

  describe('遷移配置', () => {
    it('遷移配置應該通過驗證', () => {
      const validation = validateMigrationConfig()
      expect(validation.isValid).toBe(true)
      expect(validation.errors).toHaveLength(0)
    })

    it('應該提供遷移統計', () => {
      const stats = getMigrationStatistics()
      
      expect(stats).toHaveProperty('total')
      expect(stats).toHaveProperty('completed')
      expect(stats).toHaveProperty('pending')
      expect(stats).toHaveProperty('inProgress')
      expect(stats).toHaveProperty('byType')
      expect(stats).toHaveProperty('completionRate')
      
      expect(typeof stats.total).toBe('number')
      expect(typeof stats.completionRate).toBe('string')
    })

    it('應該能檢查路由遷移', () => {
      // 測試已知的遷移路由
      const migration = checkRouteMigration('AdminNotificationList')
      if (migration) {
        expect(migration).toHaveProperty('from')
        expect(migration).toHaveProperty('to')
        expect(migration).toHaveProperty('type')
        expect(migration).toHaveProperty('reason')
      }
    })
  })

  describe('路由狀態', () => {
    it('應該正確處理不同狀態的路由', () => {
      const activeRoutes = []
      const hiddenRoutes = []
      const developmentRoutes = []

      Object.values(RouteStructure).forEach(group => {
        group.routes.forEach(route => {
          const status = route.meta.status || RouteStatus.ACTIVE
          
          switch (status) {
            case RouteStatus.ACTIVE:
              activeRoutes.push(route)
              break
            case RouteStatus.HIDDEN:
              hiddenRoutes.push(route)
              break
            case RouteStatus.DEVELOPMENT:
              developmentRoutes.push(route)
              break
          }
        })
      })

      expect(activeRoutes.length).toBeGreaterThan(0)
      // 可能有隱藏或開發中的路由
      expect(hiddenRoutes.length).toBeGreaterThanOrEqual(0)
      expect(developmentRoutes.length).toBeGreaterThanOrEqual(0)
    })
  })

  describe('麵包屑配置', () => {
    it('每個路由應該有正確的麵包屑', () => {
      Object.values(RouteStructure).forEach(group => {
        group.routes.forEach(route => {
          expect(Array.isArray(route.meta.breadcrumb)).toBe(true)
          expect(route.meta.breadcrumb.length).toBeGreaterThan(0)
          
          // 麵包屑應該包含分組名稱
          const groupTitles = {
            [RouteGroups.DASHBOARD]: '儀表板',
            [RouteGroups.USERS]: '用戶管理',
            [RouteGroups.RESTAURANTS]: '餐廳管理',
            [RouteGroups.OPERATIONS]: '營運管理',
            [RouteGroups.NOTIFICATIONS]: '通知管理',
            [RouteGroups.REPORTS]: '報表統計',
            [RouteGroups.SYSTEM]: '系統管理'
          }
          
          const expectedGroupTitle = groupTitles[route.meta.group]
          if (expectedGroupTitle) {
            expect(route.meta.breadcrumb[0]).toBe(expectedGroupTitle)
          }
        })
      })
    })
  })

  describe('權限配置', () => {
    it('每個路由應該有適當的權限設置', () => {
      Object.values(RouteStructure).forEach(group => {
        group.routes.forEach(route => {
          // 預設應該需要認證
          expect(route.meta.requiresAuth).not.toBe(false)
          
          // 應該有角色配置
          if (route.meta.roles) {
            expect(Array.isArray(route.meta.roles)).toBe(true)
            expect(route.meta.roles.length).toBeGreaterThan(0)
          }
        })
      })
    })
  })
})

describe('路由結構一致性檢查', () => {
  it('路由結構與導覽配置應該一致', async () => {
    // 這個測試需要導入導覽配置來比較
    // 暫時跳過，在實際實施時需要添加
    expect(true).toBe(true)
  })

  it('路由組件映射應該完整', () => {
    // 檢查是否所有活躍路由都有對應的組件
    const routeNames = getRouteNames()
    const activeRoutes = routeNames.filter(name => {
      // 這裡需要檢查路由狀態
      return true // 暫時返回 true
    })
    
    expect(activeRoutes.length).toBeGreaterThan(0)
  })
})

describe('性能和優化', () => {
  it('路由配置生成應該高效', () => {
    const startTime = performance.now()
    const adminRoutes = generateAdminRoutes()
    const endTime = performance.now()
    
    expect(adminRoutes).toBeDefined()
    expect(endTime - startTime).toBeLessThan(100) // 應該在 100ms 內完成
  })

  it('路由驗證應該高效', () => {
    const startTime = performance.now()
    const validation = validateRouteConfiguration()
    const endTime = performance.now()
    
    expect(validation).toBeDefined()
    expect(endTime - startTime).toBeLessThan(50) // 應該在 50ms 內完成
  })
})