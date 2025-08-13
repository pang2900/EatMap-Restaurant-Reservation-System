// src/api/api.js
import axios from 'axios';
import { jwtDecode } from 'jwt-decode';

// 建議用環境變數控制 baseURL
const API_BASE_URL = import.meta.env.VITE_API_BASEURL || '/api'; // Use environment variable, fallback to /api for proxy  

const api = axios.create({
  baseURL: API_BASE_URL,
  timeout: 30000,
  headers: { 'Content-Type': 'application/json' }
});

// request 攔截器（可加 token、顯示 loading...）
api.interceptors.request.use(
  config => {
    const token = localStorage.getItem('token');
    const tempToken = localStorage.getItem('tempToken');

    if (token) {
      // 檢查 token 是否過期
      try {
        const decodedToken = jwtDecode(token);
        const currentTime = Math.floor(Date.now() / 1000);
        if (decodedToken.exp && decodedToken.exp < currentTime) {
          console.warn('API Request - Token expired, removing from localStorage');
          localStorage.removeItem('token');
          // 不設置 Authorization header，讓後端返回 401
          return config;
        }
        config.headers.Authorization = `Bearer ${token}`;
      } catch (error) {
        console.error('API Request - Failed to decode token:', error);
        localStorage.removeItem('token');
        return config;
      }
    } else if (tempToken) {
      // 如果沒有正式 token，但有臨時 token，則使用臨時 token
      config.headers.Authorization = `Bearer ${tempToken}`;
    }
    return config;
  },
  error => Promise.reject(error)
);

// 引入錯誤處理工具
import { parseError } from '@/utils/errorHandler';
import { ElMessage } from 'element-plus';
import router from '@/router';

// response 攔截器
api.interceptors.response.use(
  response => response,
  error => {
    // 使用錯誤處理工具解析錯誤
    const { type, message } = parseError(error);

    // 全域處理 http 錯誤（可導頁、跳通知等）
    if (error.response) {
      const { status, data } = error.response;
      console.error('API Response Error:', status, data);

      switch (status) {
        case 401:
          ElMessage({
            message: message || '登入過期或未授權，請重新登入',
            type: 'warning',
            showClose: true,
            duration: 5000
          });

          // 清除本地存儲的令牌
          localStorage.removeItem('token');
          localStorage.removeItem('tempToken');

          // 自動導頁到登入頁
          setTimeout(() => {
            router.push('/login');
          }, 1500);
          break;

        case 403:
          ElMessage({
            message: message || '您沒有權限執行此操作',
            type: 'warning',
            showClose: true,
            duration: 5000
          });
          break;

        case 500:
          ElMessage({
            message: message || '伺服器發生錯誤，請稍後再試',
            type: 'error',
            showClose: true,
            duration: 5000
          });
          break;

        default:
          ElMessage({
            message: data.message || '發生錯誤，請稍後再試',
            type: 'error',
            showClose: true,
            duration: 5000
          });
          break;
      }
    } else if (error.request) {
      console.error('No API response:', error.request);
      ElMessage({
        message: '網路連線失敗，請檢查您的網路',
        type: 'error',
        showClose: true,
        duration: 5000
      });
    } else {
      console.error('API Setup Error:', error.message);
      ElMessage({
        message: '應用程式發生未知錯誤',
        type: 'error',
        showClose: true,
        duration: 5000
      });
    }
    return Promise.reject(error);
  }
);

export default api;