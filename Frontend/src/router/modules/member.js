// 會員路由模組
import { ROLES } from '@/utils/permissions'

// 會員頁面組件
const MemberLayout = () => import('@/components/member/layout/MemberLayout.vue')
const MemberDashboard = () => import('@/views/member/dashboard/MemberDashboard.vue')

// 個人資料
const MemberProfile = () => import('@/views/member/profile/MemberProfile.vue')
const PersonalInfo = () => import('@/views/member/profile/PersonalInfo.vue')
const AccountSettings = () => import('@/views/member/profile/AccountSettings.vue')
const PrivacySettings = () => import('@/views/member/profile/PrivacySettings.vue')

// 預約管理
const MyReservations = () => import('@/views/member/reservations/MyReservations.vue')
const ReservationDetail = () => import('@/views/member/reservations/ReservationDetail.vue')
const ReservationEdit = () => import('@/views/member/reservations/ReservationEdit.vue')
const ReservationCancel = () => import('@/views/member/reservations/ReservationCancel.vue')
const ReservationHistory = () => import('@/views/member/reservations/ReservationHistory.vue')
const ReservationList = () => import('@/views/member/reservations/ReservationList.vue')

// 積分管理 - 功能暫停
const FeatureUnavailable = () => import('@/views/member/points/FeatureUnavailable.vue')

// 通知中心
const NotificationCenter = () => import('@/views/member/notifications/NotificationCenter.vue')
const NotificationSettings = () => import('@/views/member/notifications/NotificationSettings.vue')

// 餐廳申請
const ApplicationForm = () => import('@/views/member/application/ApplicationForm.vue')
const ApplicationStatus = () => import('@/views/member/application/ApplicationStatus.vue')
const ApplicationHistory = () => import('@/views/member/application/ApplicationHistory.vue')

// 認證相關
const Login = () => import('@/views/member/auth/Login.vue')
const Register = () => import('@/views/member/auth/Register.vue')
const ForgotPassword = () => import('@/views/member/auth/ForgotPassword.vue')
const ResetPassword = () => import('@/views/member/auth/ResetPassword.vue')
const VerifyEmail = () => import('@/views/member/auth/VerifyEmail.vue')

export const memberRoutes = {
  path: '/member',
  component: MemberLayout,
  meta: { 
    requiresAuth: true, 
    role: ROLES.MEMBER,
    title: '會員中心',
    icon: 'fas fa-user'
  },
  children: [
    {
      path: '',
      redirect: { name: 'MemberDashboard' }
    },
    {
      path: 'dashboard',
      name: 'MemberDashboard',
      component: MemberDashboard,
      meta: {
        title: '會員儀表板',
        icon: 'fas fa-tachometer-alt',
        breadcrumb: ['會員中心', '儀表板']
      }
    },
    
    // 個人資料
    {
      path: 'profile',
      meta: {
        title: '個人資料',
        icon: 'fas fa-user-edit',
        breadcrumb: ['會員中心', '個人資料']
      },
      children: [
        {
          path: '',
          name: 'MemberProfile',
          component: MemberProfile,
          meta: {
            title: '基本資料',
            breadcrumb: ['會員中心', '個人資料', '基本資料']
          }
        },
        {
          path: 'personal',
          name: 'MemberPersonalInfo',
          component: PersonalInfo,
          meta: {
            title: '個人資訊',
            breadcrumb: ['會員中心', '個人資料', '個人資訊']
          }
        },
        {
          path: 'account',
          name: 'MemberAccountSettings',
          component: AccountSettings,
          meta: {
            title: '帳號設定',
            breadcrumb: ['會員中心', '個人資料', '帳號設定']
          }
        },
        {
          path: 'privacy',
          name: 'MemberPrivacySettings',
          component: PrivacySettings,
          meta: {
            title: '隱私設定',
            breadcrumb: ['會員中心', '個人資料', '隱私設定']
          }
        }
      ]
    },
    
    // 預約管理
    {
      path: 'reservations',
      meta: {
        title: '預約管理',
        icon: 'fas fa-calendar-alt',
        breadcrumb: ['會員中心', '預約管理']
      },
      children: [
        {
          path: '',
          name: 'MyReservations',
          component: MyReservations,
          meta: {
            title: '我的預約',
            breadcrumb: ['會員中心', '預約管理', '我的預約']
          }
        },
        {
          path: 'list',
          name: 'MemberReservationList',
          component: ReservationList,
          meta: {
            title: '預約列表',
            breadcrumb: ['會員中心', '預約管理', '預約列表']
          }
        },
        {
          path: 'history',
          name: 'MemberReservationHistory',
          component: ReservationHistory,
          meta: {
            title: '預約歷史',
            breadcrumb: ['會員中心', '預約管理', '預約歷史']
          }
        },
        {
          path: ':id',
          name: 'MemberReservationDetail',
          component: ReservationDetail,
          props: true,
          meta: {
            title: '預約詳情',
            breadcrumb: ['會員中心', '預約管理', '預約詳情']
          }
        },
        {
          path: ':id/edit',
          name: 'MemberReservationEdit',
          component: ReservationEdit,
          props: true,
          meta: {
            title: '修改預約',
            breadcrumb: ['會員中心', '預約管理', '修改預約']
          }
        },
        {
          path: ':id/cancel',
          name: 'MemberReservationCancel',
          component: ReservationCancel,
          props: true,
          meta: {
            title: '取消預約',
            breadcrumb: ['會員中心', '預約管理', '取消預約']
          }
        }
      ]
    },
    

    
    // 積分管理 - 功能暫停
    // {
    //   path: 'points',
    //   name: 'MemberPoints',
    //   component: FeatureUnavailable,
    //   meta: {
    //     title: '積分管理（暫停服務）',
    //     icon: 'fas fa-coins',
    //     breadcrumb: ['會員中心', '積分管理']
    //   }
    // },
    
    // 通知中心
    {
      path: 'notifications',
      meta: {
        title: '通知中心',
        icon: 'fas fa-bell',
        breadcrumb: ['會員中心', '通知中心']
      },
      children: [
        {
          path: '',
          name: 'MemberNotificationCenter',
          component: NotificationCenter,
          meta: {
            title: '通知列表',
            breadcrumb: ['會員中心', '通知中心', '通知列表']
          }
        },
        {
          path: 'settings',
          name: 'MemberNotificationSettings',
          component: NotificationSettings,
          meta: {
            title: '通知設定',
            breadcrumb: ['會員中心', '通知中心', '通知設定']
          }
        }
      ]
    },
    
    // 餐廳申請
    {
      path: 'restaurant-application',
      meta: {
        title: '餐廳申請',
        icon: 'fas fa-store-alt',
        breadcrumb: ['會員中心', '餐廳申請']
      },
      children: [
        {
          path: '',
          name: 'MemberApplicationForm',
          component: ApplicationForm,
          meta: {
            title: '申請表單',
            breadcrumb: ['會員中心', '餐廳申請', '申請表單']
          }
        },
        {
          path: 'status',
          name: 'MemberApplicationStatus',
          component: ApplicationStatus,
          meta: {
            title: '申請狀態',
            breadcrumb: ['會員中心', '餐廳申請', '申請狀態']
          }
        },
        {
          path: 'history',
          name: 'MemberApplicationHistory',
          component: ApplicationHistory,
          meta: {
            title: '申請歷史',
            breadcrumb: ['會員中心', '餐廳申請', '申請歷史']
          }
        }
      ]
    },

    // 我的評論管理
    {
      path: 'comments',
      name: 'MemberCommentManagement',
      component: () => import('@/views/member/records/MemberCommentManagement.vue'),
      meta: {
        title: '我的評論'
      }
    },


  ]
}

// 我的網誌 (獨立路由，不使用 MemberLayout)
export const memberBlogRoutes = {
  path: '/member/blogs',
  name: 'MemberBlogList',
  component: () => import('@/views/member/BlogList.vue'),
  meta: { 
    requiresAuth: true, 
    role: ROLES.MEMBER,
    title: '我的網誌'
  }
}

// 認證相關路由 (不需要登入)
export const authRoutes = [
  {
    path: '/login',
    name: 'Login',
    component: Login,
    meta: {
      title: '會員登入',
      guest: true
    }
  },
  {
    path: '/register',
    name: 'Register',
    component: Register,
    meta: {
      title: '會員註冊',
      guest: true
    }
  },
  {
    path: '/forgot-password',
    name: 'ForgotPassword',
    component: ForgotPassword,
    meta: {
      title: '忘記密碼'
    }
  },
  {
    path: '/reset-password',
    name: 'ResetPassword',
    component: ResetPassword,
    meta: {
      title: '重設密碼'
    }
  },
  {
    path: '/verify-email',
    name: 'VerifyEmail',
    component: VerifyEmail,
    meta: {
      title: '驗證信箱',
      guest: true
    }
  }
]