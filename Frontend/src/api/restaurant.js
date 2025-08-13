// D:/iSpanProject/EatMap_FrontEnd/src/api/restaurant.js
import api from './api';

// --- Customer/Public facing APIs ---

// 獲取所有餐廳 (可選篩選條件)
export const fetchRestaurants = (params) => api.get('/customer/restaurants', { params });

// 獲取單一餐廳詳細資訊
export const fetchRestaurant = (id) => api.get(`/customer/restaurants/${id}`);

// 獲取所有餐廳分類
export const fetchAllCategories = () => api.get('/customer/restaurants/Categories');

// 獲取餐廳可用預約時段
export const fetchAvailableSlots = (restaurantId) => api.get(`/customer/restaurants/${restaurantId}/AvailableSlots`);


// --- Authenticated Member APIs ---

// 申請成為餐廳管理員
export const applyForRestaurantManager = (data) => api.post('/Restaurants/apply', data);

// 獲取餐廳管理員自己的餐廳資料
export const fetchMyRestaurants = () => api.get('/owner/restaurants');

// 更新餐廳管理員自己的餐廳資料
export const updateMyRestaurant = (id, restaurantData) => api.put(`/admin/restaurants/${id}`, restaurantData);

// --- Admin APIs ---

// 獲取所有餐廳 (Admin)
export const adminFetchRestaurants = (params) => api.get('/admin/restaurants', { params });

// 獲取餐廳管理員申請列表
export const fetchRestaurantApplications = (status) => api.get('/admin/restaurant-applications', { params: { status } });

// 審核餐廳管理員申請
export const reviewRestaurantApplication = (id, data) => api.put(`/admin/restaurant-applications/${id}/review`, data);

// 獲取待審核餐廳申請數量
export const fetchPendingApplicationsCount = () => api.get('/admin/restaurant-applications/pending-count');

// 更新餐廳資訊 (Admin or Owner)
export const updateRestaurant = (id, data) => api.put(`/admin/restaurants/${id}`, data);

// 刪除餐廳 (Admin)
export const deleteRestaurant = (id) => api.delete(`/admin/restaurants/${id}`);

// 更新餐廳可見性 (Admin or Owner)
export const updateRestaurantVisibility = (restaurantId, isVisible) => api.put(`/admin/restaurants/my-restaurant/${restaurantId}/visibility`, null, { params: { isVisible } });


// --- Restaurant Manager APIs ---

// 獲取餐廳菜單
export const fetchRestaurantMenu = (restaurantId) => api.get(`/restaurants/${restaurantId}/menu`);

// 更新餐廳菜單
export const updateRestaurantMenu = (restaurantId, menuData) => api.put(`/restaurants/${restaurantId}/menu`, menuData);

// 獲取餐廳員工
export const fetchRestaurantEmployees = (restaurantId) => api.get(`/restaurants/${restaurantId}/employees`);

// 新增餐廳員工
export const addRestaurantEmployee = (restaurantId, employeeData) => api.post(`/restaurants/${restaurantId}/employees`, employeeData);

// 移除餐廳員工
export const removeRestaurantEmployee = (restaurantId, employeeId) => api.delete(`/restaurants/${restaurantId}/employees/${employeeId}`);

// 更新餐廳敘述
export const updateRestaurantDescription = (restaurantId, description) => api.put(`owner/restaurants/${restaurantId}/description`, {
    description: description
})

// 獲取餐廳所有類別(包含類別ID)
export const fetchAllCategoryDetails = () => api.get('/owner/restaurants/categories');

// 更新餐廳類別
export const updateCategories = (restaurantId, categoryIds) => api.put(`owner/restaurants/${restaurantId}/categories`, categoryIds)

// 獲取所有用餐規則
export const fetchAllPolicy = () => api.get('/owner/restaurants/policies');

// 更新餐廳規則
export const updatePolicices = (restaurantId, PolicyIds) => api.put(`owner/restaurants/${restaurantId}/policies`, PolicyIds)

// 更新餐廳營業時間
export const saveOpenHours = (restaurantId, hours) => api.post(`/owner/restaurants/${restaurantId}/hours`, hours)

// 更新餐廳營業模式
export const updateServiceMode = (restaurantId, serviceMode) => api.patch(`/owner/restaurants/${restaurantId}/service-mode`, { serviceMode })

// 上傳餐廳圖片
export const uploadRestaurantImage = (restaurantId, formData) => {
    return api.put(`/owner/restaurants/${restaurantId}/image`, formData, {
        headers: {
            'Content-Type': 'multipart/form-data'
        }
    });
}

// 刪除餐廳非主圖圖片
export const deleteRestaurantImage = (restaurantId, photoId) => {
    return api.delete(`/owner/restaurants/${restaurantId}/image/${photoId}`)
}

// 獲取餐廳預約
export const fetchRestaurantReservations = (restaurantId) => api.get(`/restaurants/${restaurantId}/reservations`);

// 獲取餐廳可預約(月)資訊
export const fetchCalendarSettings = (restaurantId, year, month) =>
    api.get(`/restaurant/reservations/${restaurantId}/monthly-settings`, {
        params: { year, month }
    });

// 更新餐廳可預約(日)資訊
export const updateDailySettings = (restaurantId, date, timeSlots) =>
    api.post(`/restaurant/reservations/${restaurantId}/daily-settings/${date}`, timeSlots);

// 獲取餐廳所設定的"通用"可預約時段
export const fetchRestaurantTimeSlots = (restaurantId) => api.get(`/restaurant/reservations/${restaurantId}/timeslots`)

// 新增餐廳所設定的"通用"可預約時段
export const addRestaurantTimeSlots = (restaurantId, dto) => api.post(`/restaurant/reservations/${restaurantId}/timeslots`, dto)

// 刪除餐廳所設定的"通用"可預約時段
export const deleteRestaurantTimeSlots = (restaurantId, timeSlotId) => api.delete(`/restaurant/reservations/${restaurantId}/timeslots/${timeSlotId}`);

// 獲取餐廳單月預約統計資訊
export const fetchMonthlyReservationCount = async (restaurantId, year, month) => {
    try {
        const response = await api.get(`/restaurant/reservations/${restaurantId}/monthly-reservations`, {
            params: { year, month }
        })
        return response
    } catch (error) {
        console.error('獲取月份預約筆數失敗:', error)
        throw error
    }
}

// 切換餐廳公開狀態
export const toggleRestaurantVisibility = async (restaurantId, isActive) => {
    try {
        const response = await api.patch(`/owner/restaurants/${restaurantId}/activation`, isActive);
        return response.data.success;
    } catch (error) {
        const msg = error?.response?.data?.message || '切換餐廳公開狀態失敗';
        ElMessage.error(msg); // 🔔 顯示後端錯誤訊息給使用者
        console.error('切換餐廳公開狀態失敗:', error);
        return error?.response?.data?.success ?? false;
    }
}