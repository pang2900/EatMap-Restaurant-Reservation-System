// HTTPS 連接測試工具
import api from '@/api/api';

export const testHttpsConnection = async () => {
  try {
    console.log('🔒 測試 HTTPS API 連接...');
    console.log('🎯 目標端點:', import.meta.env.VITE_API_BASEURL || '/api', '/AdminMember');
    
    const response = await api.get('/AdminMember?pageNumber=1&pageSize=1');
    
    console.log('✅ HTTPS API 連接成功!');
    console.log('📊 回應狀態:', response.status);
    console.log('📋 回應資料:', response.data);
    
    return {
      success: true,
      status: response.status,
      data: response.data,
      message: 'HTTPS 連接成功'
    };
  } catch (error) {
    console.error('❌ HTTPS API 連接失敗:', error);
    
    if (error.response) {
      const status = error.response.status;
      if (status === 401) {
        console.log('🔐 收到 401 未授權回應 - 這是正常的，表示 API 端點存在但需要登入');
        return {
          success: true,
          status: 401,
          message: 'HTTPS 端點可用，需要授權（正常）',
          needsAuth: true
        };
      } else {
        return {
          success: false,
          status: status,
          message: `HTTP 錯誤: ${status} - ${error.response.statusText}`,
          error: error.response.data
        };
      }
    } else if (error.request) {
      console.log('🌐 網路錯誤 - 可能的原因:');
      console.log('- 後端服務未啟動');
      console.log('- HTTPS 證書問題');
      console.log('- 代理配置錯誤');
      
      return {
        success: false,
        message: '網路連接失敗',
        suggestions: [
          '確認後端服務正在運行',
          '檢查 HTTPS 證書設定',
          '驗證代理配置'
        ]
      };
    } else {
      return {
        success: false,
        message: `配置錯誤: ${error.message}`
      };
    }
  }
};

// 測試 HTTPS 證書
export const testHttpsCertificate = async () => {
  try {
    console.log('🔒 測試 HTTPS 證書...');
    
          const response = await fetch(`${import.meta.env.VITE_API_BASEURL || '/api'}/AdminMember?pageNumber=1&pageSize=1`, {
      method: 'GET',
      headers: {
        'Content-Type': 'application/json'
      }
    });
    
    console.log('✅ HTTPS 證書驗證成功');
    return {
      success: true,
      status: response.status,
      message: '證書驗證成功'
    };
  } catch (error) {
    console.error('❌ HTTPS 證書問題:', error);
    
    if (error.message.includes('certificate') || error.message.includes('SSL')) {
      return {
        success: false,
        message: 'HTTPS 證書問題',
        suggestion: '執行: dotnet dev-certs https --trust'
      };
    }
    
    return {
      success: false,
      message: error.message
    };
  }
};

// 在瀏覽器控制台中可用的全域函數
if (typeof window !== 'undefined') {
  window.testHttpsConnection = testHttpsConnection;
  window.testHttpsCertificate = testHttpsCertificate;
}