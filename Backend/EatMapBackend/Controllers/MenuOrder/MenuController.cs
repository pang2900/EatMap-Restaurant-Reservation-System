using EatMapBackend.Dtos.Menu;
using EatMapBackend.Models;
using EatMapBackend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly EatMapV2Context _context;
    private readonly MenuService _menuService;

    public MenuController(EatMapV2Context context, MenuService menuService)
    {
        _context = context;
        _menuService = menuService;
    }

    // 取得所有餐點（不含加購詳細）
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MenuDto>>> GetMenus()
    {
        var menus = await _context.Menus.ToListAsync();
        var categories = await _context.MenuCategories.ToListAsync();

        var result = menus.Select(m => new MenuDto
        {
            MenuId = m.MenuId,
            Name = m.Name,
            Description = m.Description,
            Price = m.Price,
            ImageUrl = m.ImageUrl,
            IsAvailable = m.IsAvailable,
            MenuCategoryId = m.MenuCategoryId,
            OptionGroups = new List<OptionGroupDto>() // 不載入加購群組
        }).ToList();

        return Ok(result);
    }

    // 取得單一道，包含加購選項
    [HttpGet("{id}")]
    public async Task<ActionResult<MenuDto>> GetMenu(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu == null) return NotFound();

        var category = await _context.MenuCategories.FindAsync(menu.MenuCategoryId);

        var optionGroupIds = await _context.MenuOptionGroups
            .Where(mg => mg.MenuId == id)
            .Select(mg => mg.OptionGroupId)
            .ToListAsync();

        var optionGroups = await _context.ItemOptionGroups
            .Where(g => optionGroupIds.Contains(g.OptionGroupId))
            .Select(g => new OptionGroupDto
            {
                OptionGroupId = g.OptionGroupId,
                GroupName = g.GroupName,
                SelectionType = g.SelectionType,
                Options = _context.ItemOptions
                    .Where(o => o.OptionGroupId == g.OptionGroupId)
                    .Select(o => new ItemOptionDto
                    {
                        ItemOptionId = o.ItemOptionId,
                        OptionName = o.OptionName,
                        Price = o.Price,
                        IsDefault = o.IsDefault
                    }).ToList()
            }).ToListAsync();

        var dto = new MenuDto
        {
            MenuId = menu.MenuId,
            Name = menu.Name,
            Description = menu.Description,
            Price = menu.Price,
            ImageUrl = menu.ImageUrl,
            IsAvailable = menu.IsAvailable,
            MenuCategoryId = category?.MenuCategoryId,
            OptionGroups = optionGroups
        };

        return Ok(dto);
    }

    // 建立菜單
    [HttpPost]
    public async Task<ActionResult<Menu>> CreateMenu([FromBody] CreateMenuDto createMenuDto)
    {
        var menu = await _menuService.CreateMenuAsync(createMenuDto);
        return CreatedAtAction(nameof(GetMenu), new { id = menu.MenuId }, menu);
    }

    // 編輯菜單
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMenu(int id, [FromBody] UpdateMenuDto updateMenuDto)
    {
        var result = await _menuService.UpdateMenuAsync(id, updateMenuDto);
        if (!result) return NotFound();
        return NoContent();
    }

    // 刪除菜單
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMenu(int id)
    {
        var result = await _menuService.DeleteMenuAsync(id);
        if (!result) return NotFound();
        return NoContent();
    }
}