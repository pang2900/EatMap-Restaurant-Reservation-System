using System.Collections.Generic;

namespace EatMapBackend.Dtos.Order
{
    /// <summary>
    /// 用於顯示訂單項目的 DTO
    /// </summary>
    public class OrderDetailViewModelDto
    {
        /// <summary>
        /// 菜單項目名稱
        /// </summary>
        public string MenuItemName { get; set; }

        /// <summary>
        /// 數量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 此項目的單價快照 (包含選項)
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 所選的客製化選項名稱列表
        /// </summary>
        public List<string> SelectedOptions { get; set; }
    }
}
