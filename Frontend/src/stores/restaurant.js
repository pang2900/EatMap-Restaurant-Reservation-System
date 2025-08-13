// src/stores/restaurant.js
import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { ElMessage } from 'element-plus'; // 假設您使用 Element Plus 的 ElMessage 作為 Toast
import {
  fetchMyRestaurants,
  updateRestaurantVisibility,
  fetchRestaurant
} from '@/api/restaurant'; // 引入 API 模組
import { useAuthStore } from '@/stores/auth';

export const useRestaurantStore = defineStore('restaurant', () => {
  // State
  const myRestaurant = ref(null); // 儲存餐廳管理員的餐廳資料
  const currentRestaurant = ref(null); // 儲存當前查看的餐廳詳情
  const loading = ref(false); // 載入狀態
  const error = ref(null); // 錯誤訊息
  const viewedRestaurants = ref({}); // 記錄已查看的餐廳

  const authStore = useAuthStore();

  // Getters
  const isRestaurantActive = computed(() => myRestaurant.value?.isActive || false);
  const hasRestaurantData = computed(() => !!myRestaurant.value);

  // Actions
  const fetchMyRestaurant = async () => {
    // 僅餐廳管理員可呼叫
    if (!authStore.user || !authStore.user.isRestaurantAdmin || !authStore.user.isRestaurantAdmin()) {
      return;
    }
    loading.value = true;
    error.value = null;
    try {
      const response = await fetchMyRestaurants();
      if (response.status >= 200 && response.status < 300) {
        // 後端 /Restaurants/MyRestaurants 可能返回一個陣列，我們取第一個
        if (response.data && response.data.length > 0) {
          myRestaurant.value = response.data[0];
        } else {
          myRestaurant.value = null; // 沒有餐廳資料
        }
      } else {
        error.value = response.data?.message || '載入餐廳資料失敗。';
        ElMessage.error(error.value);
      }
    } catch (err) {
      console.error('Error fetching my restaurant:', err);
      error.value = err.response?.data?.message || '載入餐廳資料時發生錯誤，請稍後再試。';
      ElMessage.error(error.value);
      // 處理 JWT 失效：假設 Axios 攔截器會處理 401 並導向登入頁
      if (err.response?.status === 401) {
        // 這裡不需要額外導航，因為全局攔截器會處理
      }
    } finally {
      loading.value = false;
    }
  };

  const toggleRestaurantVisibility = async (newIsActive) => {
    if (!myRestaurant.value || !myRestaurant.value.restaurantId) {
      ElMessage.error('無法更新餐廳公開狀態：缺少餐廳ID。');
      return;
    }
    loading.value = true;
    error.value = null;
    try {
      const response = await updateRestaurantVisibility(myRestaurant.value.restaurantId, newIsActive);
      if (response.status >= 200 && response.status < 300) {
        myRestaurant.value.isActive = newIsActive; // 本地更新狀態
        ElMessage.success(`餐廳已${newIsActive ? '公開' : '取消公開'}！`);
      } else {
        error.value = response.data?.message || '更新餐廳公開狀態失敗。';
        ElMessage.error(error.value);
      }
    } catch (err) {
      console.error('Error toggling restaurant visibility:', err);
      error.value = err.response?.data?.message || '更新公開狀態時發生錯誤，請稍後再試。';
      ElMessage.error(error.value);
      if (err.response?.status === 401) {
        // 這裡不需要額外導航，因為全局攔截器會處理
      }
    } finally {
      loading.value = false;
    }
  };

  // 獲取餐廳詳情
  const getRestaurantDetails = async (id) => {
    loading.value = true;
    error.value = null;

    try {
      // 驗證餐廳ID
      if (!id) {
        throw new Error('餐廳ID不能為空');
      }

      const response = await fetchRestaurant(id);

      if (response.status === 200) {
        // 檢查返回的數據是否有效
        if (!response.data || Object.keys(response.data).length === 0) {
          error.value = '返回的餐廳資料無效或為空';
          currentRestaurant.value = null;
          ElMessage.error(error.value);
          return null;
        }

        currentRestaurant.value = response.data;

        // 記錄餐廳瀏覽
        if (!viewedRestaurants.value[id]) {
          viewedRestaurants.value[id] = 0;
        }
        viewedRestaurants.value[id]++;

        // 將瀏覽數據保存到 localStorage
        try {
          localStorage.setItem('eatmap_viewed_restaurants', JSON.stringify(viewedRestaurants.value));
        } catch (e) {
          console.error('無法保存瀏覽記錄到 localStorage:', e);
        }

        return response.data;
      } else if (response.status === 404) {
        error.value = '找不到該餐廳資訊。請確認餐廳ID是否正確。';
        currentRestaurant.value = null;
        ElMessage.error(error.value);
        return null;
      } else {
        error.value = `載入餐廳資料失敗: ${response.status} ${response.statusText}`;
        currentRestaurant.value = null;
        ElMessage.error(error.value);
        return null;
      }
    } catch (err) {
      console.error('獲取餐廳資料失敗:', err);

      // 處理不同類型的錯誤
      if (err.response) {
        // 服務器回應了錯誤
        if (err.response.status === 404) {
          error.value = '找不到該餐廳資訊。請確認餐廳ID是否正確或該餐廳可能已被刪除。';
        } else if (err.response.status === 401) {
          error.value = '您需要登入才能查看此餐廳資訊。';
        } else if (err.response.status === 403) {
          error.value = '您沒有權限查看此餐廳資訊。';
        } else if (err.response.status >= 500) {
          error.value = '服務器暫時無法處理您的請求，請稍後再試。';
        } else {
          error.value = err.response.data?.message || `服務器錯誤 (${err.response.status})`;
        }
      } else if (err.request) {
        // 請求已發送但沒有收到回應
        error.value = '無法連接到服務器，請檢查您的網絡連接並稍後再試。';
      } else if (err.message && err.message.includes('timeout')) {
        // 請求超時
        error.value = '請求超時，服務器響應時間過長，請稍後再試。';
      } else if (err.message && err.message.includes('Network Error')) {
        // 網絡錯誤
        error.value = '網絡連接錯誤，請檢查您的網絡連接並稍後再試。';
      } else {
        // 其他錯誤
        error.value = err.message || '載入餐廳資料時發生未知錯誤，請稍後再試。';
      }

      // 顯示錯誤提示
      ElMessage({
        message: error.value,
        type: 'error',
        duration: 5000, // 顯示時間更長，讓用戶有足夠時間閱讀
        showClose: true // 允許用戶手動關閉
      });

      currentRestaurant.value = null;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  // 清除當前餐廳資料
  const clearCurrentRestaurant = () => {
    currentRestaurant.value = null;
    error.value = null;
  };

  // 清除錯誤狀態
  const clearError = () => {
    error.value = null;
  };

  // 處理餐廳不存在的情況
  const handleRestaurantNotFound = (id) => {
    currentRestaurant.value = null;
    error.value = `找不到ID為 ${id} 的餐廳資訊。該餐廳可能不存在或已被刪除。`;

    // 記錄到控制台以便調試
    console.warn(`Restaurant not found: ID ${id}`);

    // 顯示用戶友好的錯誤訊息
    ElMessage({
      message: error.value,
      type: 'warning',
      duration: 5000,
      showClose: true
    });

    return null;
  };

  // 初始化 - 從 localStorage 載入已瀏覽餐廳記錄
  const initViewedRestaurants = () => {
    try {
      const savedData = localStorage.getItem('eatmap_viewed_restaurants');
      if (savedData) {
        viewedRestaurants.value = JSON.parse(savedData);
      }
    } catch (e) {
      console.error('無法從 localStorage 載入瀏覽記錄:', e);
    }
  };

  // 初始化瀏覽記錄
  initViewedRestaurants();

  return {
    myRestaurant,
    currentRestaurant,
    loading,
    error,
    viewedRestaurants,
    isRestaurantActive,
    hasRestaurantData,
    fetchMyRestaurant,
    toggleRestaurantVisibility,
    getRestaurantDetails,
    clearCurrentRestaurant,
    clearError,
    handleRestaurantNotFound
  };
});