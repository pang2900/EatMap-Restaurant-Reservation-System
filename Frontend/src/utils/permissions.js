/**
 * 權限系統核心模組
 * 實作階層式權限檢查和角色管理
 */

import User from '@/models/User'

// 角色常數定義
export const ROLES = {
  CUSTOMER: 'customer',
  MEMBER: 'member',
  RESTAURANT_ADMIN: 'restaurantowner', // 修正為與後端一致的小寫格式
  ADMIN: 'admin',
  SYSTEM_ADMIN: 'systemadmin', // 修正為小寫格式
};

// 權限階層定義 - 數字越大權限越高
export const ROLE_HIERARCHY = {
  [ROLES.CUSTOMER]: 0,
  [ROLES.MEMBER]: 1,
  [ROLES.RESTAURANT_ADMIN]: 2,
  [ROLES.ADMIN]: 3,
  [ROLES.SYSTEM_ADMIN]: 4, // SystemAdmin 權限最高
};

// 角色對應的舊系統角色名稱（向後兼容）
export const LEGACY_ROLE_MAPPING = {
  'admin': ROLES.ADMIN,
  'member': ROLES.MEMBER,
  'customer': ROLES.CUSTOMER,
  'restaurantowner': ROLES.RESTAURANT_ADMIN,
  'RestaurantOwner': ROLES.RESTAURANT_ADMIN, // 向後兼容大寫格式
  'systemadmin': ROLES.SYSTEM_ADMIN,
  'SystemAdmin': ROLES.SYSTEM_ADMIN // 向後兼容大寫格式
};

/**
 * 權限檢查類別
 */
export class PermissionChecker {
  /**
   * 檢查用戶是否具有指定角色
   * @param {Array|string} userRoles - 用戶角色列表或單一角色
   * @param {string} requiredRole - 需要的角色
   * @returns {boolean}
   */
  static hasRole(userRoles, requiredRole) {
    if (!userRoles) return false;

    const roles = Array.isArray(userRoles) ? userRoles : [userRoles];
    const normalizedRoles = this.normalizeRoles(roles);

    return normalizedRoles.includes(requiredRole);
  }

  /**
   * 檢查用戶是否具有足夠的權限等級（階層式檢查）
   * @param {Array|string} userRoles - 用戶角色列表或單一角色
   * @param {string} requiredRole - 需要的最低角色
   * @returns {boolean}
   */
  static hasPermission(userRoles, requiredRole) {
    if (!userRoles) return false;

    const roles = Array.isArray(userRoles) ? userRoles : [userRoles];
    const normalizedRoles = this.normalizeRoles(roles);

    // 獲取用戶的最高權限等級
    const userLevel = this.getHighestRoleLevel(normalizedRoles);
    const requiredLevel = ROLE_HIERARCHY[requiredRole] || 0;

    return userLevel >= requiredLevel;
  }

  /**
   * 獲取用戶的最高權限等級
   * @param {Array} userRoles - 用戶角色列表
   * @returns {number}
   */
  static getHighestRoleLevel(userRoles) {
    if (!userRoles || userRoles.length === 0) return 0;

    const normalizedRoles = this.normalizeRoles(userRoles);
    return Math.max(...normalizedRoles.map(role => ROLE_HIERARCHY[role] || 0));
  }

  /**
   * 標準化角色名稱（處理舊系統兼容性）
   * @param {Array} roles - 原始角色列表
   * @returns {Array} 標準化後的角色列表
   */
  static normalizeRoles(roles) {
    return roles.map(role => {
      const roleStr = String(role);
      // 先檢查是否有直接映射
      if (LEGACY_ROLE_MAPPING[roleStr]) {
        return LEGACY_ROLE_MAPPING[roleStr];
      }
      // 再檢查小寫版本
      const lowerRole = roleStr.toLowerCase();
      return LEGACY_ROLE_MAPPING[lowerRole] || lowerRole;
    });
  }

  /**
   * 檢查用戶是否可以訪問特定角色的功能
   * @param {Array|string} userRoles - 用戶角色列表
   * @param {string} targetRole - 目標角色
   * @returns {boolean}
   */
  static canAccessRole(userRoles, targetRole) {
    return this.hasPermission(userRoles, targetRole);
  }

  /**
   * 獲取用戶可訪問的所有角色
   * @param {Array|string} userRoles - 用戶角色列表
   * @returns {Array} 可訪問的角色列表
   */
  static getAccessibleRoles(userRoles) {
    if (!userRoles) return [ROLES.CUSTOMER];

    const normalizedRoles = this.normalizeRoles(
      Array.isArray(userRoles) ? userRoles : [userRoles]
    );
    const userLevel = this.getHighestRoleLevel(normalizedRoles);

    return Object.keys(ROLE_HIERARCHY).filter(role =>
      ROLE_HIERARCHY[role] <= userLevel
    );
  }

  /**
   * 檢查是否為訪客（未登入用戶）
   * @param {*} user - 用戶物件
   * @returns {boolean}
   */
  static isGuest(user) {
    return !user || !user.token;
  }

  /**
   * 檢查是否為會員
   * @param {Array|string} userRoles - 用戶角色列表
   * @returns {boolean}
   */
  static isMember(userRoles) {
    return this.hasRole(userRoles, ROLES.MEMBER);
  }

  /**
   * 檢查是否為餐廳管理者
   * @param {Array|string} userRoles - 用戶角色列表
   * @returns {boolean}
   */
  static isRestaurantAdmin(userRoles) {
    return this.hasRole(userRoles, ROLES.RESTAURANT_ADMIN);
  }

  /**
   * 檢查是否為系統管理員
   * @param {Array|string} userRoles - 用戶角色列表
   * @returns {boolean}
   */
  static isAdmin(userRoles) {
    return this.hasRole(userRoles, ROLES.ADMIN);
  }
}

// User 類別已移至 @/models/User.js
// 為了向後兼容，這裡重新導出
export { default as User } from '@/models/User'

export default {
  ROLES,
  ROLE_HIERARCHY,
  LEGACY_ROLE_MAPPING,
  PermissionChecker,
  User
};