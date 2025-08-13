using System.Collections.Generic;

namespace EatMapBackend.Dtos.Customer
{
    /// <summary>
    /// 訪客查看菜單用的 DTO
    /// </summary>
    public class CustomerMenuDto
    {
        /// <summary>
        /// 菜單項目 ID
        /// </summary>
        public int MenuId { get; set; }

        /// <summary>
        /// 菜單項目名稱
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 菜單項目描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 圖片網址
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 是否可用
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// 菜單分類 ID
        /// </summary>
        public int? MenuCategoryId { get; set; }

        /// <summary>
        /// 菜單分類名稱
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 排序順序
        /// </summary>
        public int? SortOrder { get; set; }

        /// <summary>
        /// 加購選項群組
        /// </summary>
        public List<CustomerOptionGroupDto> OptionGroups { get; set; } = new List<CustomerOptionGroupDto>();
    }

    /// <summary>
    /// 訪客查看加購選項群組用的 DTO
    /// </summary>
    public class CustomerOptionGroupDto
    {
        /// <summary>
        /// 選項群組 ID
        /// </summary>
        public int OptionGroupId { get; set; }

        /// <summary>
        /// 群組名稱
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 群組描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 選擇類型 (single/multiple)
        /// </summary>
        public string SelectionType { get; set; }

        /// <summary>
        /// 最大可選擇數量
        /// </summary>
        public int? MaxSelectable { get; set; }

        /// <summary>
        /// 排序順序
        /// </summary>
        public int? SortOrder { get; set; }

        /// <summary>
        /// 選項列表
        /// </summary>
        public List<CustomerItemOptionDto> Options { get; set; } = new List<CustomerItemOptionDto>();
    }

    /// <summary>
    /// 訪客查看加購選項用的 DTO
    /// </summary>
    public class CustomerItemOptionDto
    {
        /// <summary>
        /// 選項 ID
        /// </summary>
        public int ItemOptionId { get; set; }

        /// <summary>
        /// 選項名稱
        /// </summary>
        public string OptionName { get; set; }

        /// <summary>
        /// 價格
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 是否為預設選項
        /// </summary>
        public bool IsDefault { get; set; }

        /// <summary>
        /// 排序順序
        /// </summary>
        public int? SortOrder { get; set; }
    }

    /// <summary>
    /// 訪客查看菜單分類用的 DTO
    /// </summary>
    public class CustomerMenuCategoryDto
    {
        /// <summary>
        /// 分類 ID
        /// </summary>
        public int MenuCategoryId { get; set; }

        /// <summary>
        /// 分類名稱
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 該分類下的菜單項目
        /// </summary>
        public List<CustomerMenuDto> Menus { get; set; } = new List<CustomerMenuDto>();
    }
} 