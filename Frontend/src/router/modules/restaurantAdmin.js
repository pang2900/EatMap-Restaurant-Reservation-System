// 餐廳管理者路由模組
import { ROLES } from '@/utils/permissions'

// 餐廳管理者頁面組件
const RestaurantAdminLayout = () => import('@/views/restaurantAdmin/RestaurantAdminLayout.vue')
const RestaurantDashboard = () => import('@/views/restaurantAdmin/dashboard/RestaurantDashboard.vue')

// 桌位管理
const TableManagement = () => import('@/views/restaurantAdmin/tables/TableManagement.vue')
const TableLayout = () => import('@/views/restaurantAdmin/tables/TableLayout.vue')
const TableSettings = () => import('@/views/restaurantAdmin/tables/TableSettings.vue')

// 員工管理
const StaffManagement = () => import('@/views/restaurantAdmin/staff/StaffManagement.vue')
const StaffSchedule = () => import('@/views/restaurantAdmin/staff/StaffSchedule.vue')
const StaffPermissions = () => import('@/views/restaurantAdmin/staff/StaffPermissions.vue')

// 營運分析
const BusinessAnalytics = () => import('@/views/restaurantAdmin/analytics/BusinessAnalytics.vue')
const ReservationAnalytics = () => import('@/views/restaurantAdmin/analytics/ReservationAnalytics.vue')
const RevenueAnalytics = () => import('@/views/restaurantAdmin/analytics/RevenueAnalytics.vue')

// 餐廳設定
const RestaurantSettings = () => import('@/views/restaurantAdmin/settings/RestaurantSettings.vue')
const BusinessHours = () => import('@/views/restaurantAdmin/settings/BusinessHours.vue')
const ContactInfo = () => import('@/views/restaurantAdmin/settings/ContactInfo.vue')

// 菜單管理
const MenuManagement = () => import('@/views/restaurantAdmin/menu/MenuManagement.vue')
const MenuCategories = () => import('@/views/restaurantAdmin/menu/MenuCategories.vue')
const MenuItems = () => import('@/views/restaurantAdmin/menu/MenuItems.vue')

// 預約管理
const ReservationManagement = () => import('@/views/restaurantAdmin/reservations/ReservationManagement.vue')
const ReservationCalendar = () => import('@/views/restaurantAdmin/reservations/ReservationCalendar.vue')
const ReservationSettings = () => import('@/views/restaurantAdmin/reservations/ReservationSettings.vue')

export const restaurantAdminRoutes = {
  path: '/restaurant-admin',
  component: RestaurantAdminLayout,
  meta: { 
    requiresAuth: true, 
    role: ROLES.RESTAURANT_ADMIN,
    title: '餐廳管理',
    icon: 'fas fa-store'
  },
  children: [
    {
      path: '',
      redirect: { name: 'RestaurantDashboard' }
    },
    {
      path: 'dashboard',
      name: 'RestaurantDashboard',
      component: RestaurantDashboard,
      meta: {
        title: '餐廳儀表板',
        icon: 'fas fa-tachometer-alt',
        breadcrumb: ['餐廳管理', '儀表板']
      }
    },
    
    // 預約管理
    {
      path: 'reservations',
      meta: {
        title: '預約管理',
        icon: 'fas fa-calendar-alt',
        breadcrumb: ['餐廳管理', '預約管理']
      },
      children: [
        {
          path: '',
          name: 'RestaurantReservationManagement',
          component: ReservationManagement,
          meta: {
            title: '預約列表',
            breadcrumb: ['餐廳管理', '預約管理', '預約列表']
          }
        },
        {
          path: 'calendar',
          name: 'RestaurantReservationCalendar',
          component: ReservationCalendar,
          meta: {
            title: '預約日曆',
            breadcrumb: ['餐廳管理', '預約管理', '預約日曆']
          }
        },
        {
          path: 'settings',
          name: 'RestaurantReservationSettings',
          component: ReservationSettings,
          meta: {
            title: '預約設定',
            breadcrumb: ['餐廳管理', '預約管理', '預約設定']
          }
        }
      ]
    },
    
    // 桌位管理
    {
      path: 'tables',
      meta: {
        title: '桌位管理',
        icon: 'fas fa-chair',
        breadcrumb: ['餐廳管理', '桌位管理']
      },
      children: [
        {
          path: '',
          name: 'RestaurantTableManagement',
          component: TableManagement,
          meta: {
            title: '桌位列表',
            breadcrumb: ['餐廳管理', '桌位管理', '桌位列表']
          }
        },
        {
          path: 'layout',
          name: 'RestaurantTableLayout',
          component: TableLayout,
          meta: {
            title: '桌位配置',
            breadcrumb: ['餐廳管理', '桌位管理', '桌位配置']
          }
        },
        {
          path: 'settings',
          name: 'RestaurantTableSettings',
          component: TableSettings,
          meta: {
            title: '桌位設定',
            breadcrumb: ['餐廳管理', '桌位管理', '桌位設定']
          }
        }
      ]
    },
    
    // 菜單管理
    {
      path: 'menu',
      meta: {
        title: '菜單管理',
        icon: 'fas fa-utensils',
        breadcrumb: ['餐廳管理', '菜單管理']
      },
      children: [
        {
          path: '',
          name: 'RestaurantMenuManagement',
          component: MenuManagement,
          meta: {
            title: '菜單總覽',
            breadcrumb: ['餐廳管理', '菜單管理', '菜單總覽']
          }
        },
        {
          path: 'categories',
          name: 'RestaurantMenuCategories',
          component: MenuCategories,
          meta: {
            title: '分類管理',
            breadcrumb: ['餐廳管理', '菜單管理', '分類管理']
          }
        },
        {
          path: 'items',
          name: 'RestaurantMenuItems',
          component: MenuItems,
          meta: {
            title: '菜品管理',
            breadcrumb: ['餐廳管理', '菜單管理', '菜品管理']
          }
        }
      ]
    },
    
    // 員工管理
    {
      path: 'staff',
      meta: {
        title: '員工管理',
        icon: 'fas fa-users',
        breadcrumb: ['餐廳管理', '員工管理']
      },
      children: [
        {
          path: '',
          name: 'RestaurantStaffManagement',
          component: StaffManagement,
          meta: {
            title: '員工列表',
            breadcrumb: ['餐廳管理', '員工管理', '員工列表']
          }
        },
        {
          path: 'schedule',
          name: 'RestaurantStaffSchedule',
          component: StaffSchedule,
          meta: {
            title: '排班管理',
            breadcrumb: ['餐廳管理', '員工管理', '排班管理']
          }
        },
        {
          path: 'permissions',
          name: 'RestaurantStaffPermissions',
          component: StaffPermissions,
          meta: {
            title: '權限設定',
            breadcrumb: ['餐廳管理', '員工管理', '權限設定']
          }
        }
      ]
    },
    
    // 營運分析
    {
      path: 'analytics',
      meta: {
        title: '營運分析',
        icon: 'fas fa-chart-line',
        breadcrumb: ['餐廳管理', '營運分析']
      },
      children: [
        {
          path: '',
          name: 'RestaurantBusinessAnalytics',
          component: BusinessAnalytics,
          meta: {
            title: '營運總覽',
            breadcrumb: ['餐廳管理', '營運分析', '營運總覽']
          }
        },
        {
          path: 'reservations',
          name: 'RestaurantReservationAnalytics',
          component: ReservationAnalytics,
          meta: {
            title: '預約分析',
            breadcrumb: ['餐廳管理', '營運分析', '預約分析']
          }
        },
        {
          path: 'revenue',
          name: 'RestaurantRevenueAnalytics',
          component: RevenueAnalytics,
          meta: {
            title: '營收分析',
            breadcrumb: ['餐廳管理', '營運分析', '營收分析']
          }
        }
      ]
    },
    
    // 通知中心
    {
      path: 'notifications',
      meta: {
        title: '通知中心',
        icon: 'fas fa-bell',
        breadcrumb: ['餐廳管理', '通知中心']
      },
      children: [
        {
          path: '',
          name: 'RestaurantNotificationCenter',
          component: () => import('@/views/member/notifications/NotificationCenter.vue'),
          meta: {
            title: '通知列表',
            breadcrumb: ['餐廳管理', '通知中心', '通知列表']
          }
        },
        {
          path: 'settings',
          name: 'RestaurantNotificationSettings',
          component: () => import('@/views/member/notifications/NotificationSettings.vue'),
          meta: {
            title: '通知設定',
            breadcrumb: ['餐廳管理', '通知中心', '通知設定']
          }
        }
      ]
    },
    
    // 餐廳設定
    {
      path: 'settings',
      meta: {
        title: '餐廳設定',
        icon: 'fas fa-cog',
        breadcrumb: ['餐廳管理', '餐廳設定']
      },
      children: [
        {
          path: '',
          name: 'RestaurantSettings',
          component: RestaurantSettings,
          meta: {
            title: '基本設定',
            breadcrumb: ['餐廳管理', '餐廳設定', '基本設定']
          }
        },
        {
          path: 'hours',
          name: 'RestaurantBusinessHours',
          component: BusinessHours,
          meta: {
            title: '營業時間',
            breadcrumb: ['餐廳管理', '餐廳設定', '營業時間']
          }
        },
        {
          path: 'contact',
          name: 'RestaurantContactInfo',
          component: ContactInfo,
          meta: {
            title: '聯絡資訊'
          }
        }
      ]
    }
  ]
}