using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Order
{
    /// <summary>
    /// 用於顯示訂單資訊的 DTO
    /// </summary>
    public class OrderViewModelDto
    {
        /// <summary>
        /// 訂單 ID
        /// </summary>
        public int OrderId { get; set; }

        /// <summary>
        /// 餐廳名稱
        /// </summary>
        public string RestaurantName { get; set; }

        /// <summary>
        /// 訂單日期
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// 訂單總金額
        /// </summary>
        public int TotalAmount { get; set; }

        /// <summary>
        /// 訂單狀態
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 訂單項目列表
        /// </summary>
        public List<OrderDetailViewModelDto> OrderDetails { get; set; }
    }
}
