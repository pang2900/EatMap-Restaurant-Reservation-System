using System;
using System.Collections.Generic;

namespace EatMapBackend.Dtos.Order
{
    /// <summary>
    /// 訂單中的單一品項 DTO
    /// </summary>
    public class OrderItemDto
    {
        /// <summary>
        /// 菜單項目 ID
        /// </summary>
        public int MenuItemId { get; set; }

        /// <summary>
        /// 所選的客製化選項 ID 列表
        /// </summary>
        public List<int> OptionIds { get; set; } = new List<int>();
    }
}
