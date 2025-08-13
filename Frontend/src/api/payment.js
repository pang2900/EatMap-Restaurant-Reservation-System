// D:/iSpanProject/EatMap_FrontEnd/src/api/payment.js
import api from './api';

/**
 * 獲取訂金方案列表
 * @returns {Promise} API 響應
 */
export const getAdvancePaymentPlans = () => {
  return api.get('/payment/advance-payment-plans');
};

/**
 * 建立支付訂單
 * @param {object} payload - 包含訂單資訊的物件
 * @returns {Promise} API 響應
 */
export const createPaymentOrder = (payload) => {
  return api.post('/payment/create-order', payload);
};

/**
 * 獲取付款狀態
 * @param {string} paymentId - 付款 ID
 * @returns {Promise} API 響應
 */
export const getPaymentStatus = (paymentId) => {
  return api.get(`/payment/status/${paymentId}`);
};

/**
 * 獲取預約的付款記錄
 * @param {string} reservationId - 預約 ID
 * @returns {Promise} API 響應
 */
export const getReservationPayments = (reservationId) => {
  return api.get(`/payment/reservation/${reservationId}`);
};

/**
 * 獲取支付重定向的 URL
 * @param {string} paymentId - 付款 ID
 * @returns {string} 重定向 URL
 */
export const getPaymentRedirectUrl = (paymentId) => {
  return `/payment/redirect/${paymentId}`;
};

/**
 * 檢查預約是否需要支付
 * @param {string} reservationId - 預約 ID
 * @returns {Promise} API 響應
 */
export const checkReservationPaymentRequired = (reservationId) => {
  return api.get(`/payment/check-required/${reservationId}`);
};

/**
 * 獲取支付結果
 * @param {string} transactionId - 交易 ID
 * @returns {Promise} API 響應
 */
export const getPaymentResult = (transactionId) => {
  return api.get(`/payment/result/${transactionId}`);
};

/**
 * 取消待處理的支付
 * @param {string} paymentId - 付款 ID
 * @returns {Promise} API 響應
 */
export const cancelPendingPayment = (paymentId) => {
  return api.post(`/payment/cancel/${paymentId}`);
};

/**
 * 獲取支付方式列表
 * @returns {Promise} API 響應
 */
export const getPaymentMethods = () => {
  return api.get('/payment/methods');
};

/**
 * 驗證支付金額
 * @param {string} reservationId - 預約 ID
 * @param {number} amount - 金額
 * @returns {Promise} API 響應
 */
export const validatePaymentAmount = (reservationId, amount) => {
  return api.post('/payment/validate-amount', { reservationId, amount });
};