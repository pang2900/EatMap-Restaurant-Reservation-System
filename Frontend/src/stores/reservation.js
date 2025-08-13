import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import reservationApi from '@/api/reservation';
import { handleLoadingError, parseError, handleStoreError, handleComponentError } from '@/utils/errorHandler';
import { createPaymentOrder as createPaymentOrderApi } from '@/api/payment.js';

export const useReservationStore = defineStore('reservation', () => {
  // 狀態
  const myReservations = ref([]);
  const currentReservation = ref(null);
  const loading = ref(false);
  const error = ref(null);
  const pagination = ref({
    totalCount: 0,
    pageSize: 10,
    currentPage: 1,
    totalPages: 0
  });
  const filters = ref({
    status: null,
    startDate: null,
    endDate: null
  });

  // 計算屬性
  const hasReservations = computed(() => myReservations.value.length > 0);
  const pendingReservations = computed(() =>
    myReservations.value.filter(r => r.status === 0) // 待確認
  );
  const confirmedReservations = computed(() =>
    myReservations.value.filter(r => r.status === 1) // 已確認
  );
  const cancelledReservations = computed(() =>
    myReservations.value.filter(r => r.status === 2) // 已取消
  );
  const unpaidReservations = computed(() =>
    myReservations.value.filter(r => r.status !== 2 && !r.hasPayment) // 未取消且未付款
  );

  // 動作
  const fetchMyReservations = async (page = 1, pageSize = 10) => {
    loading.value = true;
    error.value = null;

    try {
      const params = {
        page,
        pageSize,
        ...filters.value
      };

      const response = await reservationApi.getMyReservations(params);
      console.log('fetchMyReservations - API Response:', response);
      console.log('fetchMyReservations - Response Data:', response.data);

      // 根據後端 ApiResponse 結構，資料在 response.data.data 中
      let reservationsData = [];
      let paginationData = {};

      if (response.data && response.data.success) {
        // 成功回應，資料在 data 屬性中
        const apiData = response.data.data;
        console.log('fetchMyReservations - API Data:', apiData);

        if (Array.isArray(apiData)) {
          // 如果 data 直接是陣列
          reservationsData = apiData;
          paginationData = {
            totalCount: apiData.length,
            pageSize,
            currentPage: page,
            totalPages: Math.ceil(apiData.length / pageSize)
          };
        } else if (apiData && typeof apiData === 'object') {
          // 如果 data 是物件，可能包含 reservations 和 pagination
          reservationsData = apiData.reservations || apiData.items || [];
          paginationData = apiData.pagination || {
            totalCount: apiData.totalCount || reservationsData.length,
            pageSize: apiData.pageSize || pageSize,
            currentPage: apiData.currentPage || page,
            totalPages: apiData.totalPages || Math.ceil((apiData.totalCount || reservationsData.length) / pageSize)
          };
        }
      } else {
        // 失敗回應或舊格式
        reservationsData = response.data.reservations || response.data || [];
        paginationData = response.data.pagination || {
          totalCount: reservationsData.length,
          pageSize,
          currentPage: page,
          totalPages: Math.ceil(reservationsData.length / pageSize)
        };
      }

      myReservations.value = reservationsData;
      pagination.value = paginationData;

      console.log('fetchMyReservations - Final Reservations:', myReservations.value);
      console.log('fetchMyReservations - Final Pagination:', pagination.value);

      return response.data;
    } catch (err) {
      const errorInfo = handleStoreError(err, '載入預約列表', {
        silent: true, // Store層級載入錯誤使用靜默處理
        context: 'store'
      });
      error.value = errorInfo.message;

      // 設置空數據以避免UI錯誤
      myReservations.value = [];
      pagination.value = {
        totalCount: 0,
        pageSize,
        currentPage: page,
        totalPages: 0
      };

      throw err;
    } finally {
      loading.value = false;
    }
  };

  const fetchReservationById = async (id) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await reservationApi.getReservation(id);
      currentReservation.value = response.data;
      console.log('fetchReservationById - API Response:', currentReservation.value);
      return response.data;
    } catch (err) {
      const errorInfo = handleStoreError(err, '載入預約詳情', {
        silent: true,
        context: 'store'
      });
      error.value = errorInfo.message;
      currentReservation.value = null;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const createReservation = async (reservationData) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await reservationApi.createReservation(reservationData);
      // 更新預約列表
      await fetchMyReservations(pagination.value.currentPage, pagination.value.pageSize);
      return response.data;
    } catch (err) {
      const errorInfo = parseError(err, '建立預約');
      error.value = errorInfo.message;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const createUnifiedReservation = async (reservationData) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await reservationApi.createUnifiedReservation(reservationData);
      // 如果是會員預約，更新預約列表
      if (response.data?.isExistingMember && !response.data?.isTemp) {
        await fetchMyReservations(pagination.value.currentPage, pagination.value.pageSize);
      }
      return response.data;
    } catch (err) {
      const errorInfo = parseError(err, '建立統一預約');
      error.value = errorInfo.message;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const updateReservation = async (id, updateData) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await reservationApi.updateReservation(id, updateData);

      // 更新本地狀態
      if (currentReservation.value && currentReservation.value.id === id) {
        currentReservation.value = { ...currentReservation.value, ...response.data };
      }

      // 更新預約列表中的對應項目
      const index = myReservations.value.findIndex(r => r.id === id || r.reservationId === id);
      if (index !== -1) {
        myReservations.value[index] = { ...myReservations.value[index], ...response.data };
      }

      return response.data;
    } catch (err) {
      const errorInfo = handleStoreError(err, '更新預約', {
        silent: false, // 更新操作需要顯示錯誤給用戶
        context: 'store'
      });
      error.value = errorInfo.message;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const cancelReservation = async (id, cancelReason) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await reservationApi.cancelReservation(id, { cancelReason });

      // 更新本地狀態
      if (currentReservation.value && currentReservation.value.id === id) {
        currentReservation.value = { ...currentReservation.value, ...response.data, status: 2 };
      }

      // 更新預約列表中的對應項目
      const index = myReservations.value.findIndex(r => r.id === id || r.reservationId === id);
      if (index !== -1) {
        myReservations.value[index] = {
          ...myReservations.value[index],
          ...response.data,
          status: 2 // 確保狀態更新為已取消
        };
      }

      return response.data;
    } catch (err) {
      const errorInfo = handleStoreError(err, '取消預約', {
        silent: false, // 取消操作需要顯示錯誤給用戶
        context: 'store'
      });
      error.value = errorInfo.message;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const getAvailableTimeSlots = async (restaurantId, date) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await reservationApi.getAvailableTimeSlots(restaurantId, date);
      return response.data.data || []; // 直接回傳 data 屬性，其中包含時間槽陣列
    } catch (err) {
      const errorInfo = handleStoreError(err, '獲取可用時段', {
        silent: false, // 獲取時段失敗需要通知用戶
        context: 'store'
      });
      error.value = errorInfo.message;
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const createPaymentOrder = async (reservationId, amount) => {
    loading.value = true;
    error.value = null;

    try {
      const response = await createPaymentOrderApi({
        reservationId,
        amount
      });

      // 如果當前預約是正在查看的預約，更新其支付信息
      if (currentReservation.value && currentReservation.value.id === reservationId) {
        await fetchReservationById(reservationId);
      }

      return response;
    } catch (err) {
      console.error('建立支付訂單失敗:', err);
      error.value = err.response?.data?.message || '建立支付訂單失敗';
      throw err;
    } finally {
      loading.value = false;
    }
  };

  const applyFilters = async (newFilters) => {
    try {
      filters.value = { ...filters.value, ...newFilters };
      return await fetchMyReservations(1, pagination.value.pageSize); // 重置到第一頁
    } catch (err) {
      const errorInfo = handleStoreError(err, '應用篩選條件', {
        silent: false, // 篩選失敗需要通知用戶
        context: 'store'
      });
      error.value = errorInfo.message;
      throw err;
    }
  };

  const clearFilters = async () => {
    try {
      filters.value = {
        status: null,
        startDate: null,
        endDate: null
      };
      return await fetchMyReservations(1, pagination.value.pageSize); // 重置到第一頁
    } catch (err) {
      const errorInfo = handleStoreError(err, '清除篩選條件', {
        silent: true, // 清除篩選條件失敗使用靜默處理
        context: 'store'
      });
      error.value = errorInfo.message;
      throw err;
    }
  };

  return {
    // 狀態
    myReservations,
    currentReservation,
    loading,
    error,
    pagination,
    filters,

    // 計算屬性
    hasReservations,
    pendingReservations,
    confirmedReservations,
    cancelledReservations,
    unpaidReservations,

    // 動作
    fetchMyReservations,
    fetchReservationById,
    createReservation,
    createUnifiedReservation,
    updateReservation,
    cancelReservation,
    getAvailableTimeSlots,
    createPaymentOrder,
    applyFilters,
    clearFilters
  };
});