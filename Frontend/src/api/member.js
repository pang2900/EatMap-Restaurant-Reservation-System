// D:/iSpanProject/EatMap_FrontEnd/src/api/member.js
import api from './api';

// Base URLs for different API sections
const ACCOUNT_BASE_URL = '/MemberAccount';
const MEMBER_CENTER_BASE_URL = '/MemberCenter';
const ADMIN_MEMBER_BASE_URL = '/AdminMember';
const ROLE_BASE_URL = '/Role';

// --- Customer/Public facing APIs ---

// 正式會員註冊
export const register = (data) => {
  const payload = {
    nickname: data.nickname,
    loginProvider: data.loginProvider, // "email" or "phone"
    providerKey: data.providerKey,     // email or phone number
    password: data.password,
    phoneNumber: data.phoneNumber
  };
  return api.post(`${ACCOUNT_BASE_URL}/register`, payload);
};

// 手機快速註冊
export const quickRegister = (data) => {
  const payload = {
    nickname: data.nickname,
    phone: data.phone
  };
  return api.post(`${ACCOUNT_BASE_URL}/quick-register`, payload);
};

// 發送驗證碼 (for registration or other purposes)
export const sendVerificationCode = (data) => {
  const payload = {
    phoneNumber: data.phoneNumber,
    email: data.email || null,
    type: data.type, // 從 data 參數中獲取 type
  };
  return api.post(`${ACCOUNT_BASE_URL}/send-verification-code`, payload);
};

// 驗證手機驗證碼
export const verifyCode = (data) => {
  const payload = {
    phoneNumber: data.phoneNumber,
    code: data.code
  };
  return api.post(`${ACCOUNT_BASE_URL}/verify-code`, payload);
};

// 完成社群註冊 (補全資料)
export const completeSocialRegistration = (data) => {
  const payload = {
    tempToken: data.tempToken,
    nickname: data.nickname,
    phoneNumber: data.phoneNumber,
    code: data.code, // 新增 code 欄位
  };
  return api.post(`${ACCOUNT_BASE_URL}/complete-social-registration`, payload);
};

// 登入
export const login = (data) => {
  const payload = {
    loginProvider: data.loginProvider, // "phone", "email", "google", "facebook"
    providerKey: data.providerKey,     // phone, email, or 3rd-party id
    password: data.password            // only for password-based login
  };
  return api.post(`${ACCOUNT_BASE_URL}/login`, payload);
};

// 社群登入 (Google, Facebook, etc.)
export const socialLogin = (data) => {
  const payload = {
    provider: data.provider, // "Google", "Facebook"
    idToken: data.idToken
  };
  return api.post(`${ACCOUNT_BASE_URL}/social-login`, payload);
};

// 登出
export const logout = () => {
  return api.post(`${ACCOUNT_BASE_URL}/logout`);
};

// 登出所有設備
export const logoutAll = () => {
  return api.post(`${ACCOUNT_BASE_URL}/logout-all`);
};

// 忘記密碼 (請求發送重設碼)
export const forgotPassword = (data) => {
  // data should be { EmailOrPhone: '...' }
  return api.post(`${ACCOUNT_BASE_URL}/forgot-password`, data);
};

// 重設密碼
export const resetPassword = (data) => {
  // data should be { Token: '...', NewPassword: '...' }
  return api.post(`${ACCOUNT_BASE_URL}/reset-password`, data);
};


// --- Authenticated Member APIs ---

// 會員中心 - 取得個人資料
export const fetchMyProfile = () => {
  return api.get(`${MEMBER_CENTER_BASE_URL}/profile`);
};

// 會員中心 - 更新個人資料
export const updateMyProfile = (data) => {
  return api.put(`${MEMBER_CENTER_BASE_URL}/profile`, data);
};

// 會員中心 - 取得預約紀錄
export const fetchMyReservations = () => {
  return api.get(`${MEMBER_CENTER_BASE_URL}/reservations`);
};

// 會員中心 - 取得評論紀錄
export const fetchMyComments = () => {
  return api.get(`${MEMBER_CENTER_BASE_URL}/comments`);
};

// 點數記錄查詢
export const fetchPointLogs = (params) => {
  return api.get('/Point/history', { params }); // Corrected path based on member-api.md
};


// --- Admin APIs ---

// 系統管理員查看所有會員
export const getAllMembers = (params) => {
  return api.get(ADMIN_MEMBER_BASE_URL, { params }); // Corrected path
};

// 系統管理員賦予會員角色
export const assignRoleToMember = (data) => {
  return api.post(`${ADMIN_MEMBER_BASE_URL}/assign-role`, data);
};

// 獲取會員統計資料
export const getMemberStatistics = (params) => {
  return api.get(`${ADMIN_MEMBER_BASE_URL}/statistics`, { params });
};

// 獲取所有角色列表
export const fetchAllRoles = () => {
  return api.get(ROLE_BASE_URL);
};

// (Legacy or Undocumented, kept for compatibility)
// 查詢特定會員資料
export const fetchUserProfile = (memberId) => {
  return api.get(`${ACCOUNT_BASE_URL}/profile`, { 
    params: { memberId } 
  });
};

// 修改特定會員資料 (This seems to be an admin function, consider moving)
export const updateUserProfile = (memberId, data) => {
  return api.put(`${ADMIN_MEMBER_BASE_URL}/${memberId}`, data);
};


// --- Avatar APIs ---

// 上傳會員頭像
export const uploadAvatar = (file) => {
  const formData = new FormData();
  formData.append('file', file);
  return api.post('/member/avatar/upload', formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  });
};

// 刪除會員頭像
export const deleteAvatar = () => {
  return api.delete('/member/avatar');
};

// 獲取會員頭像
export const getAvatar = (memberId) => {
  return api.get(`/member/avatar/${memberId}`);
};


// --- Helper Functions ---

// 輔助函數：將舊格式登入資料轉換為新格式
export const convertLegacyLoginData = (legacyData) => {
  if (legacyData.email) {
    return {
      loginProvider: 'email',
      providerKey: legacyData.email,
      password: legacyData.password
    };
  }
  if (legacyData.phone) {
    return {
      loginProvider: 'phone',
      providerKey: legacyData.phone,
      password: legacyData.password
    };
  }
  return legacyData;
};

// 輔助函數：將舊格式註冊資料轉換為新格式
export const convertLegacyRegisterData = (legacyData) => {
  const loginProvider = legacyData.email ? 'email' : 'phone';
  const providerKey = legacyData.email || legacyData.phone;
  
  return {
    nickname: legacyData.nickname,
    loginProvider,
    providerKey,
    password: legacyData.password,
    phone: legacyData.phone,
    birthDate: legacyData.birthDate
  };
};