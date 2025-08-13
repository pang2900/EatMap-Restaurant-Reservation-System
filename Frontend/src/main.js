// src/main.js
import { createApp } from 'vue';
import { createPinia } from 'pinia';
import ElementPlus from 'element-plus';
import 'element-plus/dist/index.css';
import * as ElementPlusIconsVue from '@element-plus/icons-vue';
import App from './App.vue';
import router from './router';
import { useAuthStore } from '@/stores/auth';
import { useReservationStore } from '@/stores/reservation';
import { useNotificationStore } from '@/stores/notification';
import { useFeedbackStore } from '@/stores/feedback';
import vue3GoogleLogin from 'vue3-google-login';
import { handleError } from '@/utils/errorHandler';
import { initializeFeedbackInterceptor } from '@/utils/apiInterceptor';

// 導入統一設計系統樣式
import '@/styles/index.scss'
import '@/styles/chopsticks-cursor.css'

import 'bootstrap/dist/css/bootstrap.min.css'
import 'bootstrap/dist/js/bootstrap.min.js'
import 'bootstrap-icons/font/bootstrap-icons.min.css'

import '@fortawesome/fontawesome-free/css/all.min.css'
import '@/styles/error-handler.css'


const app = createApp(App);
const pinia = createPinia();

app.use(pinia);

// 初始化認證狀態 - 必須在路由初始化之前完成
const authStore = useAuthStore();
authStore.initAuth().catch(error => {
  console.error('Auth initialization failed:', error);
  handleError(error, 'Auth Initialization');
});

// 初始化游標設置
import { useCursorStore } from '@/stores/cursor';
const cursorStore = useCursorStore();

app.use(vue3GoogleLogin, {
  clientId: '312655292585-d1114fm2sjoqvd52ho3n9lkh6t9p157a.apps.googleusercontent.com'
});

// 初始化其他 store
const reservationStore = useReservationStore();
const notificationStore = useNotificationStore();
const feedbackStore = useFeedbackStore();

// 初始化反饋系統攔截器
initializeFeedbackInterceptor();

// 設置全局錯誤處理
app.config.errorHandler = (err, vm, info) => {
  console.error('Vue Error:', err, info);
  handleError(err, `Vue Component: ${vm?.$options?.name || 'Unknown'}`);
};

// 捕獲未處理的 Promise 錯誤
window.addEventListener('unhandledrejection', event => {
  console.error('Unhandled Promise Rejection:', event.reason);
  handleError(event.reason, 'Unhandled Promise');
  event.preventDefault();
});

app.use(router);
app.use(ElementPlus);

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component);
}

// 在開發環境載入測試工具
if (import.meta.env.DEV) {
  import('@/utils/testLogoutNow')
}

app.mount('#app');