
using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Order
{
    /// <summary>
    /// 用於店家後台顯示訂單資訊的 DTO
    /// </summary>
    public class RestaurantOrderViewDto
    {
        /// <summary>
        /// 訂單 ID
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// 顧客 ID
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// 訂單日期
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// 訂單總金額
        /// </summary>
        public int TotalAmount { get; set; }

        /// <summary>
        /// 訂單狀態 (例如: 已成立, 準備中, 已完成, 已取消)
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 付款狀態 (例如: 待付款, 已付款)
        /// </summary>
        public string PaymentStatus { get; set; }

        /// <summary>
        /// 訂單項目列表
        /// </summary>
        public List<OrderDetailViewModelDto> OrderDetails { get; set; }
    }
}
