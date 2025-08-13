/**
 * Dashboard 組件庫匯出檔案
 * 
 * 此檔案匯出所有 dashboard 相關組件，提供統一的引入介面
 * 使用方式：
 * import { DashboardCard, StatCard, QuickActions, EmptyState, DashboardGrid } from '@/components/common/dashboard'
 */

// 基礎組件
export { default as DashboardCard } from './DashboardCard.vue'
export { default as StatCard } from './StatCard.vue'
export { default as QuickActions } from './QuickActions.vue'
export { default as EmptyState } from './EmptyState.vue'
export { default as DashboardGrid } from './DashboardGrid.vue'

// 組件組合匯出 (方便批量引入)
export const DashboardComponents = {
  DashboardCard: () => import('./DashboardCard.vue'),
  StatCard: () => import('./StatCard.vue'),
  QuickActions: () => import('./QuickActions.vue'),
  EmptyState: () => import('./EmptyState.vue'),
  DashboardGrid: () => import('./DashboardGrid.vue')
}

// 組件安裝函數 (用於全局註冊)
export const installDashboardComponents = (app) => {
  const components = [
    'DashboardCard',
    'StatCard', 
    'QuickActions',
    'EmptyState',
    'DashboardGrid'
  ]
  
  components.forEach(async (name) => {
    const component = await DashboardComponents[name]()
    app.component(name, component.default)
  })
}

// 預設匯出 (包含所有組件)
export default {
  DashboardCard: () => import('./DashboardCard.vue'),
  StatCard: () => import('./StatCard.vue'),
  QuickActions: () => import('./QuickActions.vue'),
  EmptyState: () => import('./EmptyState.vue'),
  DashboardGrid: () => import('./DashboardGrid.vue'),
  install: installDashboardComponents
}