using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Order
{
    /// <summary>
    /// 建立新訂單的 DTO
    /// </summary>
    public class CreateOrderDto
    {
        /// <summary>
        /// 餐廳 ID
        /// </summary>
        public int RestaurantId { get; set; }

        /// <summary>
        /// 訂單品項列表
        /// </summary>
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
