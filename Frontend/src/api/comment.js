// D:/iSpanProject/EatMap_FrontEnd/src/api/comment.js
import api from './api';

const CUSTOMER_BASE_URL = '/customer/comments';
const MEMBER_BASE_URL = '/member/comments';
const ADMIN_BASE_URL = '/admin/comments';

export default {
  // Customer APIs
  getAllComments() {
    return api.get(CUSTOMER_BASE_URL);
  },

  getCommentById(id) {
    return api.get(`${CUSTOMER_BASE_URL}/${id}`);
  },

  getCommentsByRestaurantId(restaurantId) {
    return api.get(`${CUSTOMER_BASE_URL}?restaurantId=${restaurantId}`);
  },

  getRejectedCommentsByRestaurantId(restaurantId) {
    return api.get(`${CUSTOMER_BASE_URL}/rejected?restaurantId=${restaurantId}`);
  },

  // Member APIs
  createComment(comment) {
    return api.post(MEMBER_BASE_URL, comment);
  },

  updateComment(id, comment) {
    return api.put(`${MEMBER_BASE_URL}/${id}`, comment);
  },

  deleteMyComment(id) {
    return api.delete(`${MEMBER_BASE_URL}/${id}`);
  },

  getMyComments() {
    return api.get(`${MEMBER_BASE_URL}`); // Corrected based on member-api.md
  },

  // Admin APIs
  adminGetAllComments() {
    return api.get(ADMIN_BASE_URL);
  },

  adminDeleteComment(id) {
    return api.delete(`${ADMIN_BASE_URL}/${id}`);
  },

  
};

// 餐廳管理員獲取自己餐廳的評論
export const getRestaurantManagerComments = async () => {
  try {
    const response = await api.get('/restaurantmanager/comments')
    return response.data
  } catch (error) {
    console.error('獲取餐廳評論失敗:', error)
    throw error
  }
}