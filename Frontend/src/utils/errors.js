/**
 * 統一錯誤處理系統
 * 定義各種錯誤類型和處理邏輯
 */

/**
 * 認證錯誤
 */
export class AuthenticationError extends Error {
  constructor(message = '認證失敗') {
    super(message);
    this.name = 'AuthenticationError';
    this.code = 'AUTH_FAILED';
  }
}

/**
 * 授權錯誤
 */
export class AuthorizationError extends Error {
  constructor(message = '權限不足') {
    super(message);
    this.name = 'AuthorizationError';
    this.code = 'PERMISSION_DENIED';
  }
}

/**
 * 驗證錯誤
 */
export class ValidationError extends Error {
  constructor(message = '資料驗證失敗', fields = {}) {
    super(message);
    this.name = 'ValidationError';
    this.code = 'VALIDATION_FAILED';
    this.fields = fields;
  }
}

/**
 * 網路錯誤
 */
export class NetworkError extends Error {
  constructor(message = '網路連線錯誤') {
    super(message);
    this.name = 'NetworkError';
    this.code = 'NETWORK_ERROR';
  }
}

/**
 * 路由錯誤
 */
export class RouteError extends Error {
  constructor(message = '路由錯誤', code = 'ROUTE_ERROR') {
    super(message);
    this.name = 'RouteError';
    this.code = code;
  }
}

/**
 * 全域錯誤處理器
 */
export class ErrorHandler {
  /**
   * 處理錯誤的主要方法
   * @param {Error} error - 錯誤物件
   * @param {string} context - 錯誤發生的上下文
   */
  static handle(error, context = '') {
    console.error(`[${context}]`, error);
    
    switch (error.constructor) {
      case AuthenticationError:
        return this.handleAuthError(error);
      case AuthorizationError:
        return this.handleAuthzError(error);
      case ValidationError:
        return this.handleValidationError(error);
      case NetworkError:
        return this.handleNetworkError(error);
      case RouteError:
        return this.handleRouteError(error);
      default:
        return this.handleGenericError(error);
    }
  }

  /**
   * 處理認證錯誤
   */
  static handleAuthError(error) {
    // 這裡會在路由守衛中處理，不直接操作 store
    return {
      type: 'auth',
      message: error.message,
      action: 'redirect_login'
    };
  }

  /**
   * 處理授權錯誤
   */
  static handleAuthzError(error) {
    return {
      type: 'authorization',
      message: error.message,
      action: 'show_message'
    };
  }

  /**
   * 處理驗證錯誤
   */
  static handleValidationError(error) {
    return {
      type: 'validation',
      message: error.message,
      fields: error.fields,
      action: 'show_validation_errors'
    };
  }

  /**
   * 處理網路錯誤
   */
  static handleNetworkError(error) {
    return {
      type: 'network',
      message: error.message,
      action: 'show_message'
    };
  }

  /**
   * 處理路由錯誤
   */
  static handleRouteError(error) {
    return {
      type: 'route',
      message: error.message,
      code: error.code,
      action: 'redirect_error_page'
    };
  }

  /**
   * 處理一般錯誤
   */
  static handleGenericError(error) {
    return {
      type: 'generic',
      message: error.message || '發生未知錯誤',
      action: 'show_message'
    };
  }

  /**
   * 根據 HTTP 狀態碼創建對應的錯誤
   */
  static createErrorFromStatus(status, message, data = null) {
    switch (status) {
      case 401:
        return new AuthenticationError(message || '認證失敗，請重新登入');
      case 403:
        return new AuthorizationError(message || '權限不足，無法訪問此資源');
      case 422:
        return new ValidationError(message || '資料驗證失敗', data?.errors);
      case 404:
        return new RouteError(message || '找不到請求的資源', 'NOT_FOUND');
      case 500:
        return new NetworkError(message || '伺服器內部錯誤');
      default:
        return new NetworkError(message || '網路請求失敗');
    }
  }
}

/**
 * 錯誤訊息常數
 */
export const ERROR_MESSAGES = {
  // 認證相關
  AUTH_REQUIRED: '請先登入以訪問此功能',
  AUTH_EXPIRED: '登入已過期，請重新登入',
  AUTH_INVALID: '認證資訊無效',
  
  // 授權相關
  PERMISSION_DENIED: '權限不足，無法訪問此功能',
  ROLE_REQUIRED: '需要特定角色權限才能訪問',
  
  // 路由相關
  ROUTE_NOT_FOUND: '找不到指定的頁面',
  ROUTE_UNAUTHORIZED: '無權訪問此頁面',
  
  // 一般錯誤
  NETWORK_ERROR: '網路連線異常，請檢查網路設定',
  SERVER_ERROR: '伺服器發生錯誤，請稍後再試',
  UNKNOWN_ERROR: '發生未知錯誤'
};

export default {
  AuthenticationError,
  AuthorizationError,
  ValidationError,
  NetworkError,
  RouteError,
  ErrorHandler,
  ERROR_MESSAGES
};