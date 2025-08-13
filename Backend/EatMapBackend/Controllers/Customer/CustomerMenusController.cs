using EatMapBackend.Dtos.Customer;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Services;
using EatMapBackend.Dtos.Menu;
using EatMapBackend.Dtos;

namespace EatMapBackend.Controllers.Customer
{
    /// <summary>
    /// 訪客查看菜單的 Controller
    /// </summary>
    [Route("api/customer/menus")]
    [ApiController]
    [AllowAnonymous]
    public class CustomerMenusController : ControllerBase
    {
        private readonly MenuService _menuService;
        private readonly EatMapV2Context _context;

        public CustomerMenusController(MenuService menuService, EatMapV2Context context)
        {
            _menuService = menuService;
            _context = context;
        }

        /// <summary>
        /// 取得所有菜單項目（支援篩選和分頁）
        /// </summary>
        /// <param name="restaurantId">餐廳ID（可選）</param>
        /// <param name="categoryId">分類ID（可選）</param>
        /// <param name="searchTerm">搜尋關鍵字（可選）</param>
        /// <param name="onlyAvailable">是否只顯示可用的菜單（預設為true）</param>
        /// <param name="pageNumber">頁碼（預設為1）</param>
        /// <param name="pageSize">每頁數量（預設為20）</param>
        /// <returns>菜單列表</returns>
        [HttpGet]
        public async Task<ActionResult<PagedResult<MenuDto>>> GetAllMenus(
            [FromQuery] int? restaurantId = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool onlyAvailable = true,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var query = _context.Menus
                    .Include(m => m.MenuOptionGroups)
                        .ThenInclude(mog => mog.ItemOptionGroup)
                            .ThenInclude(og => og.ItemOptions)
                    .Include(m => m.MenuCategory)
                    .Include(m => m.Restaurant)
                    .AsQueryable();

                // 篩選條件
                if (restaurantId.HasValue)
                {
                    query = query.Where(m => m.RestaurantId == restaurantId.Value);
                }

                if (categoryId.HasValue)
                {
                    query = query.Where(m => m.MenuCategoryId == categoryId.Value);
                }

                if (onlyAvailable)
                {
                    query = query.Where(m => m.IsAvailable);
                }

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(m => m.Name.Contains(searchTerm) || 
                                           m.Description.Contains(searchTerm) ||
                                           m.MenuCategory.CategoryName.Contains(searchTerm));
                }

                // 取得總數
                var totalCount = await query.CountAsync();

                // 分頁
                var menus = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(m => new MenuDto
                    {
                        MenuId = m.MenuId,
                        Name = m.Name,
                        Description = m.Description,
                        Price = m.Price,
                        ImageUrl = m.ImageUrl,
                        IsAvailable = m.IsAvailable,
                        MenuCategoryId = m.MenuCategoryId,
                        OptionGroups = m.MenuOptionGroups.Select(mog => new OptionGroupDto
                        {
                            OptionGroupId = mog.OptionGroupId,
                            GroupName = mog.ItemOptionGroup.GroupName,
                            SelectionType = mog.ItemOptionGroup.SelectionType,
                            Options = mog.ItemOptionGroup.ItemOptions.Select(io => new ItemOptionDto
                            {
                                ItemOptionId = io.ItemOptionId,
                                OptionName = io.OptionName,
                                Price = io.Price,
                                IsDefault = io.IsDefault
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                var result = new PagedResult<MenuDto>(menus, totalCount, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "取得菜單時發生錯誤", error = ex.Message });
            }
        }

        /// <summary>
        /// 取得指定餐廳的完整菜單（按分類分組）
        /// </summary>
        /// <param name="restaurantId">餐廳 ID</param>
        /// <returns>按分類分組的菜單</returns>
        [HttpGet("restaurant/{restaurantId}")]
        public async Task<ActionResult<List<CustomerMenuCategoryDto>>> GetRestaurantMenus(int restaurantId)
        {
            try
            {
                // 驗證餐廳是否存在
                var restaurant = await _context.Restaurants
                    .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId && r.IsActive == "Active");

                if (restaurant == null)
                {
                    return NotFound(new { message = "找不到指定的餐廳或餐廳未啟用" });
                }

                // 取得該餐廳的所有菜單分類
                var categories = await _context.MenuCategories
                    .Where(mc => _context.Menus
                        .Any(m => m.RestaurantId == restaurantId && 
                                 m.MenuCategoryId == mc.MenuCategoryId && 
                                 m.IsAvailable))
                    .OrderBy(mc => mc.MenuCategoryId)
                    .ToListAsync();

                var result = new List<CustomerMenuCategoryDto>();

                foreach (var category in categories)
                {
                    // 取得該分類下的所有可用菜單
                    var menus = await _context.Menus
                        .Where(m => m.RestaurantId == restaurantId && 
                                   m.MenuCategoryId == category.MenuCategoryId && 
                                   m.IsAvailable)
                        .OrderBy(m => m.SortOrder ?? int.MaxValue)
                        .ThenBy(m => m.MenuId)
                        .ToListAsync();

                    var menuDtos = new List<CustomerMenuDto>();

                    foreach (var menu in menus)
                    {
                        // 取得菜單的加購選項群組
                        var optionGroups = await GetMenuOptionGroups(menu.MenuId);
                        
                        var menuDto = new CustomerMenuDto
                        {
                            MenuId = menu.MenuId,
                            Name = menu.Name,
                            Description = menu.Description ?? "",
                            Price = menu.Price,
                            ImageUrl = menu.ImageUrl ?? "",
                            IsAvailable = menu.IsAvailable,
                            MenuCategoryId = menu.MenuCategoryId,
                            CategoryName = category.CategoryName,
                            SortOrder = menu.SortOrder,
                            OptionGroups = optionGroups
                        };

                        menuDtos.Add(menuDto);
                    }

                    var categoryDto = new CustomerMenuCategoryDto
                    {
                        MenuCategoryId = category.MenuCategoryId,
                        CategoryName = category.CategoryName,
                        Menus = menuDtos
                    };

                    result.Add(categoryDto);
                }

                // 處理未分類的菜單
                var uncategorizedMenus = await _context.Menus
                    .Where(m => m.RestaurantId == restaurantId && 
                               m.MenuCategoryId == null && 
                               m.IsAvailable)
                    .OrderBy(m => m.SortOrder ?? int.MaxValue)
                    .ThenBy(m => m.MenuId)
                    .ToListAsync();

                if (uncategorizedMenus.Any())
                {
                    var uncategorizedMenuDtos = new List<CustomerMenuDto>();

                    foreach (var menu in uncategorizedMenus)
                    {
                        var optionGroups = await GetMenuOptionGroups(menu.MenuId);
                        
                        var menuDto = new CustomerMenuDto
                        {
                            MenuId = menu.MenuId,
                            Name = menu.Name,
                            Description = menu.Description ?? "",
                            Price = menu.Price,
                            ImageUrl = menu.ImageUrl ?? "",
                            IsAvailable = menu.IsAvailable,
                            MenuCategoryId = null,
                            CategoryName = "其他",
                            SortOrder = menu.SortOrder,
                            OptionGroups = optionGroups
                        };

                        uncategorizedMenuDtos.Add(menuDto);
                    }

                    var uncategorizedCategory = new CustomerMenuCategoryDto
                    {
                        MenuCategoryId = 0,
                        CategoryName = "其他",
                        Menus = uncategorizedMenuDtos
                    };

                    result.Add(uncategorizedCategory);
                }

                return Ok(new { 
                    success = true, 
                    message = "取得菜單成功", 
                    data = result,
                    restaurantName = restaurant.Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    success = false, 
                    message = "取得菜單時發生錯誤", 
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// 取得指定餐廳的簡化菜單（不含加購選項）
        /// </summary>
        /// <param name="restaurantId">餐廳 ID</param>
        /// <returns>簡化的菜單列表</returns>
        [HttpGet("restaurant/{restaurantId}/simple")]
        public async Task<ActionResult<List<CustomerMenuDto>>> GetRestaurantSimpleMenus(int restaurantId)
        {
            try
            {
                // 驗證餐廳是否存在
                var restaurant = await _context.Restaurants
                    .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId && r.IsActive == "Active");

                if (restaurant == null)
                {
                    return NotFound(new { message = "找不到指定的餐廳或餐廳未啟用" });
                }

                // 取得該餐廳的所有可用菜單（不含加購選項）
                var menus = await _context.Menus
                    .Where(m => m.RestaurantId == restaurantId && m.IsAvailable)
                    .OrderBy(m => m.MenuCategoryId ?? int.MaxValue)
                    .ThenBy(m => m.SortOrder ?? int.MaxValue)
                    .ThenBy(m => m.MenuId)
                    .Select(m => new CustomerMenuDto
                    {
                        MenuId = m.MenuId,
                        Name = m.Name,
                        Description = m.Description ?? "",
                        Price = m.Price,
                        ImageUrl = m.ImageUrl ?? "",
                        IsAvailable = m.IsAvailable,
                        MenuCategoryId = m.MenuCategoryId,
                        SortOrder = m.SortOrder,
                        OptionGroups = new List<CustomerOptionGroupDto>() // 不載入加購選項
                    })
                    .ToListAsync();

                return Ok(new { 
                    success = true, 
                    message = "取得簡化菜單成功", 
                    data = menus,
                    restaurantName = restaurant.Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    success = false, 
                    message = "取得簡化菜單時發生錯誤", 
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// 取得指定餐廳的菜單分類
        /// </summary>
        /// <param name="restaurantId">餐廳 ID</param>
        /// <returns>菜單分類列表</returns>
        [HttpGet("restaurant/{restaurantId}/categories")]
        public async Task<ActionResult<List<CustomerMenuCategoryDto>>> GetRestaurantMenuCategories(int restaurantId)
        {
            try
            {
                // 驗證餐廳是否存在
                var restaurant = await _context.Restaurants
                    .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId && r.IsActive == "Active");

                if (restaurant == null)
                {
                    return NotFound(new { message = "找不到指定的餐廳或餐廳未啟用" });
                }

                // 取得該餐廳的所有菜單分類
                var categories = await _context.MenuCategories
                    .Where(mc => _context.Menus
                        .Any(m => m.RestaurantId == restaurantId && 
                                 m.MenuCategoryId == mc.MenuCategoryId && 
                                 m.IsAvailable))
                    .OrderBy(mc => mc.MenuCategoryId)
                    .Select(mc => new CustomerMenuCategoryDto
                    {
                        MenuCategoryId = mc.MenuCategoryId,
                        CategoryName = mc.CategoryName,
                        Menus = new List<CustomerMenuDto>() // 不載入菜單項目
                    })
                    .ToListAsync();

                // 檢查是否有未分類的菜單
                var hasUncategorizedMenus = await _context.Menus
                    .AnyAsync(m => m.RestaurantId == restaurantId && 
                                  m.MenuCategoryId == null && 
                                  m.IsAvailable);

                if (hasUncategorizedMenus)
                {
                    categories.Add(new CustomerMenuCategoryDto
                    {
                        MenuCategoryId = 0,
                        CategoryName = "其他",
                        Menus = new List<CustomerMenuDto>()
                    });
                }

                return Ok(new { 
                    success = true, 
                    message = "取得菜單分類成功", 
                    data = categories,
                    restaurantName = restaurant.Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    success = false, 
                    message = "取得菜單分類時發生錯誤", 
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// 取得單一菜單項目的詳細資訊
        /// </summary>
        /// <param name="menuId">菜單項目 ID</param>
        /// <returns>菜單詳細資訊</returns>
        [HttpGet("{menuId}")]
        public async Task<ActionResult<CustomerMenuDto>> GetMenuDetail(int menuId)
        {
            try
            {
                var menu = await _context.Menus
                    .Include(m => m.MenuCategory)
                    .FirstOrDefaultAsync(m => m.MenuId == menuId && m.IsAvailable);

                if (menu == null)
                {
                    return NotFound(new { message = "找不到指定的菜單項目或項目不可用" });
                }

                // 取得加購選項群組
                var optionGroups = await GetMenuOptionGroups(menu.MenuId);

                var menuDto = new CustomerMenuDto
                {
                    MenuId = menu.MenuId,
                    Name = menu.Name,
                    Description = menu.Description ?? "",
                    Price = menu.Price,
                    ImageUrl = menu.ImageUrl ?? "",
                    IsAvailable = menu.IsAvailable,
                    MenuCategoryId = menu.MenuCategoryId,
                    CategoryName = menu.MenuCategory?.CategoryName ?? "其他",
                    SortOrder = menu.SortOrder,
                    OptionGroups = optionGroups
                };

                return Ok(new { 
                    success = true, 
                    message = "取得菜單詳細資訊成功", 
                    data = menuDto 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    success = false, 
                    message = "取得菜單詳細資訊時發生錯誤", 
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// 取得指定菜單項目（使用 MenuService）
        /// </summary>
        /// <param name="id">菜單ID</param>
        /// <returns>菜單詳細資訊</returns>
        [HttpGet("detail/{id}")]
        public async Task<ActionResult<MenuDto>> GetMenu(int id)
        {
            try
            {
                var menu = await _menuService.GetMenuAsync(id);
                if (menu == null)
                {
                    return NotFound(new { success = false, message = "找不到指定的菜單項目" });
                }

                return Ok(new { success = true, data = menu });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "取得菜單時發生錯誤", error = ex.Message });
            }
        }

        /// <summary>
        /// 取得指定餐廳的所有菜單（使用 MenuDto）
        /// </summary>
        /// <param name="restaurantId">餐廳ID</param>
        /// <param name="onlyAvailable">是否只顯示可用的菜單（預設為true）</param>
        /// <returns>餐廳菜單列表</returns>
        [HttpGet("restaurant/{restaurantId}/all")]
        public async Task<ActionResult<IEnumerable<MenuDto>>> GetMenusByRestaurant(int restaurantId, [FromQuery] bool onlyAvailable = true)
        {
            try
            {
                var query = _context.Menus
                    .Include(m => m.MenuOptionGroups)
                        .ThenInclude(mog => mog.ItemOptionGroup)
                            .ThenInclude(og => og.ItemOptions)
                    .Where(m => m.RestaurantId == restaurantId);

                if (onlyAvailable)
                {
                    query = query.Where(m => m.IsAvailable);
                }

                var menus = await query
                    .Select(m => new MenuDto
                    {
                        MenuId = m.MenuId,
                        Name = m.Name,
                        Description = m.Description,
                        Price = m.Price,
                        ImageUrl = m.ImageUrl,
                        IsAvailable = m.IsAvailable,
                        MenuCategoryId = m.MenuCategoryId,
                        OptionGroups = m.MenuOptionGroups.Select(mog => new OptionGroupDto
                        {
                            OptionGroupId = mog.OptionGroupId,
                            GroupName = mog.ItemOptionGroup.GroupName,
                            SelectionType = mog.ItemOptionGroup.SelectionType,
                            Options = mog.ItemOptionGroup.ItemOptions.Select(io => new ItemOptionDto
                            {
                                ItemOptionId = io.ItemOptionId,
                                OptionName = io.OptionName,
                                Price = io.Price,
                                IsDefault = io.IsDefault
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = menus });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "取得餐廳菜單時發生錯誤", error = ex.Message });
            }
        }

        /// <summary>
        /// 取得所有菜單分類
        /// </summary>
        /// <returns>菜單分類列表</returns>
        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<MenuCategoryDto>>> GetMenuCategories()
        {
            try
            {
                var categories = await _context.MenuCategories
                    .Select(mc => new MenuCategoryDto
                    {
                        MenuCategoryId = mc.MenuCategoryId,
                        CategoryName = mc.CategoryName
                    })
                    .ToListAsync();

                return Ok(new { success = true, data = categories });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "取得菜單分類時發生錯誤", error = ex.Message });
            }
        }

        /// <summary>
        /// 搜尋菜單項目
        /// </summary>
        /// <param name="searchTerm">搜尋關鍵字</param>
        /// <param name="restaurantId">餐廳ID（可選）</param>
        /// <param name="pageNumber">頁碼（預設為1）</param>
        /// <param name="pageSize">每頁數量（預設為20）</param>
        /// <returns>搜尋結果</returns>
        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<MenuDto>>> SearchMenus(
            [FromQuery] string searchTerm,
            [FromQuery] int? restaurantId = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(new { success = false, message = "搜尋關鍵字不能為空" });
                }

                var query = _context.Menus
                    .Include(m => m.MenuOptionGroups)
                        .ThenInclude(mog => mog.ItemOptionGroup)
                            .ThenInclude(og => og.ItemOptions)
                    .Include(m => m.MenuCategory)
                    .Where(m => m.IsAvailable && 
                               (m.Name.Contains(searchTerm) || 
                                m.Description.Contains(searchTerm) ||
                                m.MenuCategory.CategoryName.Contains(searchTerm)));

                if (restaurantId.HasValue)
                {
                    query = query.Where(m => m.RestaurantId == restaurantId.Value);
                }

                var totalCount = await query.CountAsync();

                var menus = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(m => new MenuDto
                    {
                        MenuId = m.MenuId,
                        Name = m.Name,
                        Description = m.Description,
                        Price = m.Price,
                        ImageUrl = m.ImageUrl,
                        IsAvailable = m.IsAvailable,
                        MenuCategoryId = m.MenuCategoryId,
                        OptionGroups = m.MenuOptionGroups.Select(mog => new OptionGroupDto
                        {
                            OptionGroupId = mog.OptionGroupId,
                            GroupName = mog.ItemOptionGroup.GroupName,
                            SelectionType = mog.ItemOptionGroup.SelectionType,
                            Options = mog.ItemOptionGroup.ItemOptions.Select(io => new ItemOptionDto
                            {
                                ItemOptionId = io.ItemOptionId,
                                OptionName = io.OptionName,
                                Price = io.Price,
                                IsDefault = io.IsDefault
                            }).ToList()
                        }).ToList()
                    })
                    .ToListAsync();

                var result = new PagedResult<MenuDto>(menus, totalCount, pageNumber, pageSize);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "搜尋菜單時發生錯誤", error = ex.Message });
            }
        }

        /// <summary>
        /// 取得菜單的加購選項群組
        /// </summary>
        /// <param name="menuId">菜單 ID</param>
        /// <returns>加購選項群組列表</returns>
        private async Task<List<CustomerOptionGroupDto>> GetMenuOptionGroups(int menuId)
        {
            var optionGroups = new List<CustomerOptionGroupDto>();

            // 取得菜單關聯的選項群組
            var menuOptionGroups = await _context.MenuOptionGroups
                .Where(mog => mog.MenuId == menuId)
                .Select(mog => mog.OptionGroupId)
                .ToListAsync();

            if (!menuOptionGroups.Any())
            {
                return optionGroups;
            }

            // 取得選項群組詳細資訊
            var groups = await _context.ItemOptionGroups
                .Where(og => menuOptionGroups.Contains(og.OptionGroupId))
                .OrderBy(og => og.SortOrder ?? int.MaxValue)
                .ThenBy(og => og.OptionGroupId)
                .ToListAsync();

            foreach (var group in groups)
            {
                // 取得該群組下的所有選項
                var options = await _context.ItemOptions
                    .Where(io => io.OptionGroupId == group.OptionGroupId)
                    .OrderBy(io => io.SortOrder ?? int.MaxValue)
                    .ThenBy(io => io.ItemOptionId)
                    .Select(io => new CustomerItemOptionDto
                    {
                        ItemOptionId = io.ItemOptionId,
                        OptionName = io.OptionName,
                        Price = io.Price,
                        IsDefault = io.IsDefault,
                        SortOrder = io.SortOrder
                    })
                    .ToListAsync();

                var optionGroupDto = new CustomerOptionGroupDto
                {
                    OptionGroupId = group.OptionGroupId,
                    GroupName = group.GroupName,
                    Description = group.Description ?? "",
                    SelectionType = group.SelectionType ?? "multiple",
                    MaxSelectable = group.MaxSelectable,
                    SortOrder = group.SortOrder,
                    Options = options
                };

                optionGroups.Add(optionGroupDto);
            }

            return optionGroups;
        }
    }
}
