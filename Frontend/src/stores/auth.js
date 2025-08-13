import { defineStore } from 'pinia';
import { jwtDecode } from 'jwt-decode';
import { ref, computed } from 'vue';
import { googleLogout } from 'vue3-google-login';
import {
  login as apiLogin,
  socialLogin as apiSocialLogin,
  register as apiRegister,
  quickRegister as apiQuickRegister,
  fetchMyProfile as apiFetchUserProfile, // Corrected import
  updateMyProfile as apiUpdateUserProfile, // Corrected import
  fetchPointLogs as apiFetchPointLogs,
  verifyCode as apiVerifyCode,
  completeSocialRegistration as apiCompleteSocialRegistration,
} from '@/api/member';
import { fetchMyRestaurants } from '@/api/restaurant';
import { PermissionChecker, ROLES } from '@/utils/permissions';
import { ModelFactory } from '@/models';

export const useAuthStore = defineStore('auth', () => {
  const user = ref(null); // 現在將存儲User模型實例
  const restaurantId = ref(null);
  const isInitialized = ref(false);
  const currentActiveRole = ref(null); // 單獨管理活動角色

  const tempToken = ref(localStorage.getItem('tempToken') || null);
  const redirectUrl = ref(null);

  const needsVerification = ref(false);
  const phoneForVerification = ref('');
  const passwordForVerification = ref('');

  const isAuthenticated = computed(() => !!user.value?.token);
  const isAwaitingVerification = computed(() => !!tempToken.value);
  const isAdmin = computed(() => user.value?.isAdmin() || false);

  // 新的權限檢查 computed 屬性 - 使用User模型的方法
  const userRoles = computed(() => user.value?.roles || []);
  const normalizedRoles = computed(() => user.value?.roles || []);
  const highestRoleLevel = computed(() => user.value?.getHighestRoleLevel() || 0);
  const accessibleRoles = computed(() => user.value?.getAccessibleRoles() || [ROLES.CUSTOMER]);
  const activeRole = computed(() => currentActiveRole.value || user.value?.activeRole || ROLES.CUSTOMER);

  // 角色檢查方法 - 使用User模型的方法
  const hasRole = (role) => user.value?.hasRole(role) || false;
  const hasPermission = (role) => user.value?.hasPermission(role) || false;
  const canAccessRole = (role) => user.value?.canAccessRole(role) || false;
  const setActiveRole = (role) => {
    if (user.value?.setActiveRole(role)) {
      currentActiveRole.value = role; // 同步更新響應式的活動角色
      console.log('Active role changed to:', role);
      return true;
    }
    console.warn('Failed to set active role:', role);
    return false;
  };

  // 便利的角色檢查 - 使用User模型的方法
  const isGuest = computed(() => user.value?.isGuest() || true);
  const isMember = computed(() => user.value?.isMember() || false);
  const isRestaurantAdmin = computed(() => user.value?.isRestaurantAdmin() || false);
  const isSystemAdmin = computed(() => user.value?.isAdmin() || false);

  const fetchMyRestaurant = async () => {
    // 檢查用戶是否有餐廳管理員角色
    if (user.value?.hasRole(ROLES.RESTAURANT_ADMIN)) {
      try {
        const response = await fetchMyRestaurants();
        console.log('fetchMyRestaurant - API Response:', response);
        
        // 檢查回應格式，後端可能直接回傳陣列或包裝在 data 中
        let restaurantData = null;
        if (response.data && Array.isArray(response.data) && response.data.length > 0) {
          restaurantData = response.data[0];
        } else if (response.data && response.data.data && Array.isArray(response.data.data) && response.data.data.length > 0) {
          restaurantData = response.data.data[0];
        }

        if (restaurantData) {
          restaurantId.value = restaurantData.restaurantId || restaurantData.id;

          // 更新用戶模型中的餐廳資訊
          if (user.value) {
            user.value.update({
              restaurantId: restaurantData.restaurantId || restaurantData.id,
              restaurantInfo: restaurantData
            });
          }

          console.log('fetchMyRestaurant - Restaurant ID set:', restaurantId.value);
        } else {
          console.log('fetchMyRestaurant - No restaurant data found in response');
        }
      } catch (error) {
        console.error('fetchMyRestaurant - Error fetching restaurant data:', error);
        // 如果是 403 錯誤，說明用戶沒有餐廳管理權限，這是正常的
        if (error.response?.status === 403) {
          console.log('fetchMyRestaurant - User does not have restaurant admin permissions');
        }
      }
    } else {
      console.log('fetchMyRestaurant - User is not a restaurant admin, skipping restaurant data fetch');
    }
  };

  const startSocialVerification = (token) => {
    localStorage.setItem('tempToken', token);
    tempToken.value = token;
    user.value = ModelFactory.createUser(defaultUser);
    localStorage.removeItem('token');
    console.log('startSocialVerification - Temp token set:', token);
  };

  const completeSocialRegistration = async (nickname, phoneNumber, code) => {
    try {
      const response = await apiCompleteSocialRegistration({
        tempToken: tempToken.value, // 從 store 中獲取 tempToken
        nickname,
        phoneNumber,
        code, // 新增驗證碼欄位
      });
      console.log('Complete Social Registration Payload:', { tempToken: tempToken.value, nickname, phoneNumber });
      const { success, message, data } = response.data;
      if (success) {
        // 後端直接回傳正式 token
        await setAuthTokenAndUser(data.token);
        return { success: true, message: message || '資料補全成功，已自動登入', user: user.value };
      } else {
        return { success: false, message };
      }
    } catch (error) {
      console.error('completeSocialRegistration Action - Error:', error.message, error.stack);
      return {
        success: false,
        message: error.response?.data?.message || '資料補全失敗',
      };
    }
  };

  const login = async (loginData) => {
    try {
      if (typeof loginData === 'string') {
        const phone = loginData;
        const password = arguments[1];
        loginData = {
          loginProvider: 'phone',
          providerKey: phone,
          password: password,
        };
      }

      const response = await apiLogin(loginData);
      console.log('Login API Response:', response);
      console.log('Login API Response Data:', response.data);
      const { success, message, data: responseData } = response.data; // Rename data to responseData to avoid conflict
      if (success) {
        const token = responseData.token; // Access token from responseData.token
        console.log('Login Token:', token);
        await setAuthTokenAndUser(token);
        console.log('Login Action - Roles:', user.value?.roles);
        if (user.value?.roles?.length === 0) {
          console.warn('Login Action - No roles assigned for user:', user.value.memberId);
        }
        return { success: true, message, roles: user.value?.roles || [], user: user.value };
      } else {
        return { success: false, message };
      }
    } catch (error) {
      if (error.response?.status === 401 && error.response?.data?.message?.includes('驗證')) {
        return {
          success: false,
          message: error.response.data.message || '請先完成手機驗證',
        };
      }
      console.error('Login Action - Error:', error.message, error.stack);
      return {
        success: false,
        message: error.response?.data?.message || '登入失敗',
      };
    }
  };

  const handleSocialLogin = async (socialData) => {
    try {
      const response = await apiSocialLogin(socialData);
      console.log('Social Login - Full API Response:', response);
      console.log('Social Login - API Response Data (response.data):', response.data);
      const { success, message, data: apiPayload } = response.data;
      console.log('Social Login - API Payload (response.data.data):', apiPayload);
      const token = apiPayload?.token;
      const backendNeedsVerification = apiPayload?.needsVerification;
      const isNewMember = apiPayload?.isNewMember;

      if (success) {
        const decodedToken = jwtDecode(token);
        console.log('Social Login - Decoded Token:', decodedToken);

        if (backendNeedsVerification) {
          // 如果後端回傳 needsVerification，表示用戶處於臨時狀態，需要完成註冊流程 (補全資料 + 驗證)
          startSocialVerification(token); // 這會設定 tempToken 和 isAwaitingVerification
          console.log('Social Login - Returning needsVerification: true');
          return { success: true, needsVerification: true, message: message || '請完成手機驗證以啟用帳戶' };
        } else if (isNewMember) {
          // 新社群用戶，需要補全資料
          startSocialVerification(token); // 仍然設定 tempToken 以便補全資料
          console.log('Social Login - Returning needsCompletion: true');
          return { success: true, needsCompletion: true, message: message || '請補全資料以啟用帳戶' };
        } else {
          // 正常登入
          await setAuthTokenAndUser(token);
          console.log('Social Login - Returning success: true, needsVerification: false, needsCompletion: false');
          return { success: true, needsVerification: false, needsCompletion: false, message, roles: user.value.roles, user: user.value };
        }
      } else {
        console.log('Social Login - Returning success: false');
        return { success: false, message };
      }
    } catch (error) {
      console.error('Social Login - Error:', error.message, error.stack);
      console.log('Social Login - Returning success: false from catch block');
      return {
        success: false,
        message: error.response?.data?.message || '社群登入失敗',
      };
    }
  };

  const register = async (registerData) => {
    try {
      const response = await apiRegister(registerData);
      const { success, message } = response.data;
      if (success) {
        needsVerification.value = true;
        phoneForVerification.value = registerData.phoneNumber;
        passwordForVerification.value = registerData.password;
        return { success: true, message: '註冊成功，請驗證您的手機' };
      } else {
        return { success: false, message };
      }
    } catch (error) {
      console.error('Register Action - Error:', error.message, error.stack);
      return {
        success: false,
        message: error.response?.data?.message || '註冊失敗',
      };
    }
  };

  const verifyCode = async (code) => {
    try {
      const phone = phoneForVerification.value;

      if (!phone) {
        return { success: false, message: '驗證資訊已過期，請重新註冊' };
      }

      const response = await apiVerifyCode({ phoneNumber: phone, code });
      const { success, message, data } = response.data;
      const token = data.token;

      if (success && token) {
        // 使用統一的 token 設定邏輯
        await setAuthTokenAndUser(token);

        needsVerification.value = false;
        phoneForVerification.value = '';
        passwordForVerification.value = '';

        return { success: true, message: '驗證成功，已自動登入', user: user.value };
      } else {
        return { success: false, message: message || '驗證碼錯誤' };
      }
    } catch (error) {
      console.error('VerifyCode Action - Error:', error.message, error.stack);
      return {
        success: false,
        message: error.response?.data?.message || '驗證失敗',
      };
    }
  };

  const logout = async () => {
    try {
      // 如果有 token，先調用後端登出 API
      if (user.value?.token) {
        const { logout: apiLogout } = await import('@/api/member');
        await apiLogout();
        console.log('Logout Action - Backend logout successful');
      }
    } catch (error) {
      console.warn('Logout Action - Backend logout failed:', error);
      // 即使後端登出失敗，也要清除前端狀態
    } finally {
      // 清除前端狀態
      googleLogout();
      user.value = ModelFactory.createUser(defaultUser);
      restaurantId.value = null;
      currentActiveRole.value = null; // 清除活動角色
      tempToken.value = null;
      localStorage.removeItem('token');
      localStorage.removeItem('tempToken');
      console.log('Logout Action - User and tokens cleared');
    }
  };

  const fetchUserProfile = async () => {
    try {
      const response = await apiFetchUserProfile();
      const { success, message, data } = response.data;
      if (success) {
        // 使用User模型的update方法更新資料
        if (user.value) {
          user.value.update({
            id: data.memberId,
            name: data.nickname,
            phone: data.phone,
            email: data.email,
            profile: {
              ...user.value.profile,
              birthday: data.birthDate,
              points: data.points,
              level: data.level
            }
          });
        }
        return { success: true, data, user: user.value };
      } else {
        console.error('FetchUserProfile - Failed:', message);
        return { success: false, message };
      }
    } catch (error) {
      console.error('FetchUserProfile - Error:', error);
      return {
        success: false,
        message: error.response?.data?.message || '獲取用戶資料失敗',
      };
    }
  };

  const updateUserProfile = async (profileData) => {
    try {
      const response = await apiUpdateUserProfile(profileData);
      const { success, message } = response.data;
      if (success) {
        await fetchUserProfile(); // 更新成功後，重新獲取一次資料
        return { success: true, message };
      } else {
        console.error('UpdateUserProfile - Failed:', message);
        return { success: false, message };
      }
    } catch (error) {
      console.error('UpdateUserProfile - Error:', error);
      return {
        success: false,
        message: error.response?.data?.message || '更新用戶資料失敗',
      };
    }
  };

  const fetchPointLogs = async (params) => {
    try {
      const response = await apiFetchPointLogs(params);
      const { success, message, data } = response.data;
      if (success) {
        console.log('FetchPointLogs - Success:', data);
        return { success: true, data };
      } else {
        console.error('FetchPointLogs - Failed:', message);
        return { success: false, message };
      }
    } catch (error) {
      console.error('FetchPointLogs - Error:', error.message, error.stack);
      return {
        success: false,
        message: error.response?.data?.message || '獲取點數紀錄失敗',
      };
    }
  };

  const initAuth = async () => {
    if (isInitialized.value) return;

    const token = localStorage.getItem('token');
    const temporaryToken = localStorage.getItem('tempToken');
    console.log('InitAuth - Token from localStorage:', token);

    try {
      if (token) {
        await setAuthTokenAndUser(token);
      } else if (temporaryToken) {
        tempToken.value = temporaryToken;
        user.value = ModelFactory.createUser(defaultUser);
        console.log('InitAuth - Temporary token found:', temporaryToken);
      } else {
        console.log('InitAuth - No token found in localStorage');
        // 確保設定預設用戶狀態，使用 ModelFactory 創建 User 實例
        user.value = ModelFactory.createUser(defaultUser);
        tempToken.value = null;
        console.log('InitAuth - Default user set:', user.value);
      }
    } catch (error) {
      console.error('InitAuth - Failed to process token:', error.message, error.stack);
      // 即使 token 處理失敗，也要設定預設狀態而不是拋出錯誤
      logout();
    }
    isInitialized.value = true;
  };

  const setAuthTokenAndUser = async (token) => {
    if (token) {
      localStorage.setItem('token', token);
      console.log('setAuthTokenAndUser - Token saved to localStorage');
      try {
        const decodedToken = jwtDecode(token);
        console.log('setAuthTokenAndUser - Decoded Token:', decodedToken);

        // 檢查 token 是否過期
        const currentTime = Math.floor(Date.now() / 1000);
        if (decodedToken.exp && decodedToken.exp < currentTime) {
          console.warn('setAuthTokenAndUser - Token expired:', new Date(decodedToken.exp * 1000));
          logout();
          return;
        }

        // 檢查必要欄位 - 支援多種名稱格式
        const nickname = decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] ||
          decodedToken.unique_name ||
          decodedToken.name;

        if (!decodedToken.sub || !nickname) {
          console.warn('setAuthTokenAndUser - Incomplete token data:', decodedToken);
          throw new Error('Token missing required fields');
        }

        // 處理角色 - 檢查多種可能的欄位名稱
        let roles = [];
        if (decodedToken['http://schemas.microsoft.com/ws/2008/06/identity/claims/role']) {
          const roleData = decodedToken['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
          roles = Array.isArray(roleData) ? roleData.map(r => String(r).toLowerCase()) : [String(roleData).toLowerCase()];
        } else if (decodedToken.role) {
          const roleData = decodedToken.role;
          roles = Array.isArray(roleData) ? roleData.map(r => String(r).toLowerCase()) : [String(roleData).toLowerCase()];
        }
        console.log('roles after toLowerCase:', roles);

        // 使用ModelFactory創建User實例
        const userData = {
          id: decodedToken.sub,
          name: nickname,
          email: decodedToken.email || '',
          phone: decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone'] || decodedToken.Phone || '',
          roles: roles,
          token: token,
          lastLoginAt: new Date().toISOString()
        };

        user.value = ModelFactory.createUser(userData);

        // 初始化活動角色
        if (!currentActiveRole.value) {
          currentActiveRole.value = user.value.getDefaultRole();
        }

        // 安全地獲取餐廳資訊，不要讓錯誤中斷整個流程
        try {
          await fetchMyRestaurant();
        } catch (restaurantError) {
          console.warn('setAuthTokenAndUser - Failed to fetch restaurant data:', restaurantError);
          // 不要因為餐廳資訊獲取失敗而中斷整個認證流程
        }

        // 清除臨時 token（如果存在）
        if (tempToken.value) {
          tempToken.value = null;
          localStorage.removeItem('tempToken');
        }

        console.log('setAuthTokenAndUser - User model created:', user.value);
        if (user.value.roles.length === 0) {
          console.warn('setAuthTokenAndUser - No roles assigned for user:', user.value.id);
        }
      } catch (error) {
        console.error('setAuthTokenAndUser - Failed to decode token:', error.message, error.stack);
        logout();
        throw error; // 重新拋出錯誤以便上層處理
      }
    } else {
      logout();
      console.log('setAuthTokenAndUser - Token cleared');
    }
  };

  const defaultUser = {
    id: null,
    name: '',
    email: '',
    roles: ['customer'], // 一般大眾預設為 customer
    token: '',
    isEmailVerified: false,
    isPhoneVerified: false,
    status: 'active',
    profile: {},
  };

  return {
    user,
    restaurantId,
    isAuthenticated,
    isAdmin,
    needsVerification,
    phoneForVerification,
    redirectUrl,
    login,
    register,
    logout,
    verifyCode,
    fetchUserProfile,
    updateUserProfile,
    fetchPointLogs,
    initAuth,
    setAuthTokenAndUser,
    tempToken,
    isAwaitingVerification,
    startSocialVerification,
    completeSocialRegistration,
    handleSocialLogin,
    // 新的權限相關屬性和方法
    userRoles,
    normalizedRoles,
    highestRoleLevel,
    accessibleRoles,
    activeRole,
    hasRole,
    hasPermission,
    canAccessRole,
    setActiveRole,
    isGuest,
    isMember,
    isRestaurantAdmin,
    isSystemAdmin,
  };
});