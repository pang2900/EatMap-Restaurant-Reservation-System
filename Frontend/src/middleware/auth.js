/**
 * 認證和授權中間件
 * 實作階層式權限檢查的路由守衛
 */

import { PermissionChecker, ROLES } from '@/utils/permissions';
import { AuthenticationError, AuthorizationError, ErrorHandler } from '@/utils/errors';

/**
 * 主要的路由守衛函數
 * @param {Object} to - 目標路由
 * @param {Object} from - 來源路由
 * @param {Function} next - 路由導航函數
 * @param {Object} authStore - 認證 store
 */
export const roleGuard = (to, from, next, authStore) => {
  try {
    // 檢查認證狀態
    const authResult = checkAuthentication(to, authStore);
    if (!authResult.success) {
      return handleAuthenticationFailure(authResult, to, next, authStore);
    }

    // 檢查角色權限
    const authzResult = checkAuthorization(to, authStore);
    if (!authzResult.success) {
      return handleAuthorizationFailure(authzResult, to, next);
    }

    // 處理特殊路由重定向
    const redirectResult = handleSpecialRoutes(to, authStore);
    if (redirectResult.shouldRedirect) {
      return next(redirectResult.target);
    }

    // 通過所有檢查，允許訪問
    next();
  } catch (error) {
    console.error('Route guard error:', error);
    const errorResult = ErrorHandler.handle(error, 'RouteGuard');

    if (errorResult.action === 'redirect_login') {
      authStore.redirectUrl = to.fullPath;
      return next({ name: 'Login' });
    } else if (errorResult.action === 'redirect_error_page') {
      return next({ name: 'Unauthorized' });
    } else {
      return next({ name: 'Home' });
    }
  }
};

/**
 * 檢查認證狀態
 */
function checkAuthentication(to, authStore) {
  // 如果路由不需要認證，直接通過
  if (!to.meta.requiresAuth) {
    return { success: true };
  }

  // 檢查用戶是否已登入
  if (!authStore.isAuthenticated) {
    return {
      success: false,
      error: new AuthenticationError('請先登入以訪問此功能'),
      action: 'redirect_login'
    };
  }

  // 檢查 token 是否有效
  if (!authStore.user?.token) {
    return {
      success: false,
      error: new AuthenticationError('認證資訊無效，請重新登入'),
      action: 'redirect_login'
    };
  }

  return { success: true };
}

/**
 * 檢查授權權限
 */
function checkAuthorization(to, authStore) {
  // 如果路由沒有指定角色要求，直接通過
  if (!to.meta.role && !to.meta.roles) {
    return { success: true };
  }

  const userRoles = authStore.user?.roles || [];

  // 處理單一角色要求
  if (to.meta.role) {
    if (!PermissionChecker.hasPermission(userRoles, to.meta.role)) {
      return {
        success: false,
        error: new AuthorizationError(`需要 ${to.meta.role} 權限才能訪問此頁面`),
        action: 'redirect_unauthorized'
      };
    }
  }

  // 處理多角色要求（任一符合即可）
  if (to.meta.roles) {
    const hasAnyRole = to.meta.roles.some(role =>
      PermissionChecker.hasPermission(userRoles, role)
    );

    if (!hasAnyRole) {
      return {
        success: false,
        error: new AuthorizationError(`需要以下任一權限才能訪問：${to.meta.roles.join(', ')}`),
        action: 'redirect_unauthorized'
      };
    }
  }

  return { success: true };
}

/**
 * 處理認證失敗
 */
function handleAuthenticationFailure(authResult, to, next, authStore) {
  console.warn('Authentication failed:', authResult.error.message);

  // 記錄目標 URL 以便登入後重定向
  authStore.redirectUrl = to.fullPath;

  // 重定向到登入頁面
  return next({ name: 'Login' });
}

/**
 * 處理授權失敗
 */
function handleAuthorizationFailure(authzResult, to, next) {
  console.warn('Authorization failed:', authzResult.error.message);

  // 重定向到未授權頁面
  return next({ name: 'Unauthorized' });
}

/**
 * 處理特殊路由重定向邏輯
 */
function handleSpecialRoutes(to, authStore) {
  const userRoles = authStore.user?.roles || [];

  // 處理根路徑重定向
  if (to.path === '/') {
    return handleRootRedirect(userRoles);
  }

  // 處理角色專區的根路徑重定向
  if (to.path === '/member') {
    return { shouldRedirect: true, target: { name: 'MemberDashboard' } };
  }

  if (to.path === '/admin') {
    return { shouldRedirect: true, target: { name: 'AdminRestaurantManagement', replace: true } };
  }

  if (to.path === '/restaurant-admin') {
    return { shouldRedirect: true, target: { name: 'RestaurantDashboard', replace: true } };
  }

  return { shouldRedirect: false };
}

/**
 * 處理根路徑的智能重定向
 */
function handleRootRedirect(userRoles) {
  // 根據用戶的最高權限重定向到對應的儀表板
  if (PermissionChecker.hasPermission(userRoles, ROLES.ADMIN)) {
    return { shouldRedirect: true, target: { name: 'AdminRestaurantManagement' } };
  }

  if (PermissionChecker.hasPermission(userRoles, ROLES.RESTAURANT_ADMIN)) {
    return { shouldRedirect: true, target: { name: 'RestaurantDashboard' } };
  }

  if (PermissionChecker.hasPermission(userRoles, ROLES.MEMBER)) {
    return { shouldRedirect: true, target: { name: 'MemberDashboard' } };
  }

  // 訪客或未登入用戶保持在首頁
  return { shouldRedirect: false };
}

/**
 * 檢查路由是否需要特定權限
 */
export function requiresPermission(permission) {
  return (to, from, next) => {
    // 這個函數會在路由守衛中被調用，此時 authStore 需要從參數傳入
    // 或者在使用時動態獲取
    console.warn('requiresPermission: 請在路由守衛中直接使用 roleGuard');
    next({ name: 'Unauthorized' });
  };
}

/**
 * 檢查路由是否需要認證
 */
export function requiresAuth(to, from, next) {
  // 這個函數會在路由守衛中被調用，此時 authStore 需要從參數傳入
  console.warn('requiresAuth: 請在路由守衛中直接使用 roleGuard');
  next({ name: 'Login' });
}

/**
 * 檢查是否為訪客專用路由
 */
export function guestOnly(to, from, next) {
  // 需要動態導入 authStore
  import('@/stores/auth').then(({ useAuthStore }) => {
    const authStore = useAuthStore();

    if (!authStore.isAuthenticated) {
      next();
    } else {
      // 已登入用戶重定向到適當的儀表板
      const userRoles = authStore.user?.roles || [];
      const redirectResult = handleRootRedirect(userRoles);

      if (redirectResult.shouldRedirect) {
        next(redirectResult.target);
      } else {
        next({ name: 'Home' });
      }
    }
  });
}

export default {
  roleGuard,
  requiresPermission,
  requiresAuth,
  guestOnly
};