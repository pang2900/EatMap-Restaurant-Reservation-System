// 後端端口自動檢測工具
export const detectBackendPort = async () => {
  const possibleEndpoints = [
    '/api',
    '/api/v1',
    '/api/v2'
  ];

  console.log('🔍 開始檢測後端端點...');

  for (const endpoint of possibleEndpoints) {
    try {
      console.log(`📡 測試端點: ${endpoint}`);
      
      const response = await fetch(`${endpoint}/api/AdminMember?pageNumber=1&pageSize=1`, {
        method: 'GET',
        headers: {
          'Content-Type': 'application/json'
        }
      });

      // 401 表示端點存在但需要授權，這是正常的
      if (response.status === 401 || response.status === 200) {
        console.log(`✅ 找到可用的後端端點: ${endpoint}`);
        return {
          success: true,
          endpoint,
          status: response.status,
          message: response.status === 401 ? '需要授權（正常）' : '連接成功'
        };
      }
    } catch (error) {
      console.log(`❌ 端點 ${endpoint} 不可用: ${error.message}`);
    }
  }

  console.log('❌ 未找到可用的後端端點');
  return {
    success: false,
    endpoint: null,
    message: '未找到可用的後端端點'
  };
};

// 檢測並更新 API 配置
export const autoConfigureBackend = async () => {
  const detection = await detectBackendPort();
  
  if (detection.success) {
    // 可以在這裡動態更新 axios 配置
    console.log(`🔧 建議使用後端端點: ${detection.endpoint}`);
    return detection.endpoint;
  } else {
    console.warn('⚠️ 無法自動檢測後端端點，使用預設配置');
    return null;
  }
};

// 在瀏覽器控制台中可用的全域函數
if (typeof window !== 'undefined') {
  window.detectBackendPort = detectBackendPort;
  window.autoConfigureBackend = autoConfigureBackend;
}