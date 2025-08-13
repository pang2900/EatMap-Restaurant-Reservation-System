// API 連接測試工具
import api from '@/api/api';

export const testApiConnection = async () => {
  try {
    console.log('🔍 測試 API 連接...');
    
    // 測試基本連接
    const response = await api.get('/AdminMember?pageNumber=1&pageSize=1');
    console.log('✅ API 連接成功:', response.status);
    return { success: true, data: response.data };
  } catch (error) {
    console.error('❌ API 連接失敗:', error);
    
    if (error.response) {
      console.log('📊 錯誤詳情:');
      console.log('- 狀態碼:', error.response.status);
      console.log('- 錯誤訊息:', error.response.data);
      console.log('- 請求 URL:', error.config?.url);
      console.log('- 基礎 URL:', error.config?.baseURL);
    } else if (error.request) {
      console.log('🌐 網路錯誤 - 無法連接到伺服器');
      console.log('- 請確認後端服務是否運行');
      console.log('- 請確認代理配置是否正確');
    } else {
      console.log('⚙️ 配置錯誤:', error.message);
    }
    
    return { success: false, error: error.message };
  }
};

export const testApiWithAuth = async (token) => {
  try {
    console.log('🔐 測試帶授權的 API 連接...');
    
    // 暫時設置 token
    const originalAuth = api.defaults.headers.Authorization;
    api.defaults.headers.Authorization = `Bearer ${token}`;
    
    const response = await api.get('/AdminMember?pageNumber=1&pageSize=1');
    console.log('✅ 授權 API 連接成功:', response.status);
    
    // 恢復原始設置
    if (originalAuth) {
      api.defaults.headers.Authorization = originalAuth;
    } else {
      delete api.defaults.headers.Authorization;
    }
    
    return { success: true, data: response.data };
  } catch (error) {
    console.error('❌ 授權 API 連接失敗:', error);
    return { success: false, error: error.message };
  }
};

// 在瀏覽器控制台中可用的全域測試函數
if (typeof window !== 'undefined') {
  window.testApiConnection = testApiConnection;
  window.testApiWithAuth = testApiWithAuth;
}