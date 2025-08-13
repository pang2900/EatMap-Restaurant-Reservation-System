using EatMapBackend.Dtos.Menu;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EatMapBackend.Services
{
    public class MenuService
    {
        private readonly EatMapV2Context _context;

        public MenuService(EatMapV2Context context)
        {
            _context = context;
        }

        public async Task<Menu> CreateMenuAsync(CreateMenuDto createMenuDto)
        {
            var menu = new Menu
            {
                Name = createMenuDto.Name,
                Description = createMenuDto.Description,
                Price = createMenuDto.Price,
                ImageUrl = createMenuDto.ImageUrl,
                IsAvailable = createMenuDto.IsAvailable,
                MenuCategoryId = createMenuDto.MenuCategoryId,
                RestaurantId = createMenuDto.RestaurantId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Menus.Add(menu);
            await _context.SaveChangesAsync();

            if (createMenuDto.OptionGroups != null)
            {
                foreach (var groupDto in createMenuDto.OptionGroups)
                {
                    var optionGroup = new ItemOptionGroup
                    {
                        GroupName = groupDto.GroupName,
                        SelectionType = groupDto.SelectionType,
                    };
                    _context.ItemOptionGroups.Add(optionGroup);
                    await _context.SaveChangesAsync();

                    var menuOptionGroup = new MenuOptionGroup
                    {
                        MenuId = menu.MenuId,
                        OptionGroupId = optionGroup.OptionGroupId
                    };
                    _context.MenuOptionGroups.Add(menuOptionGroup);

                    foreach (var optionDto in groupDto.Options)
                    {
                        var itemOption = new ItemOption
                        {
                            OptionGroupId = optionGroup.OptionGroupId,
                            OptionName = optionDto.OptionName,
                            Price = optionDto.Price,
                            IsDefault = optionDto.IsDefault
                        };
                        _context.ItemOptions.Add(itemOption);
                    }
                }
                await _context.SaveChangesAsync();
            }

            return menu;
        }

        public async Task<bool> UpdateMenuAsync(int id, UpdateMenuDto updateMenuDto)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu == null) return false;

            menu.Name = updateMenuDto.Name;
            menu.Description = updateMenuDto.Description;
            menu.Price = updateMenuDto.Price;
            menu.ImageUrl = updateMenuDto.ImageUrl;
            menu.IsAvailable = updateMenuDto.IsAvailable;
            menu.MenuCategoryId = updateMenuDto.MenuCategoryId;
            menu.UpdatedAt = DateTime.UtcNow;

            var existingOptionGroups = _context.MenuOptionGroups.Where(mog => mog.MenuId == id);
            _context.MenuOptionGroups.RemoveRange(existingOptionGroups);

            if (updateMenuDto.OptionGroups != null)
            {
                foreach (var groupDto in updateMenuDto.OptionGroups)
                {
                    var optionGroup = new ItemOptionGroup
                    {
                        GroupName = groupDto.GroupName,
                        SelectionType = groupDto.SelectionType,
                    };
                    _context.ItemOptionGroups.Add(optionGroup);
                    await _context.SaveChangesAsync();

                    var menuOptionGroup = new MenuOptionGroup
                    {
                        MenuId = menu.MenuId,
                        OptionGroupId = optionGroup.OptionGroupId
                    };
                    _context.MenuOptionGroups.Add(menuOptionGroup);

                    foreach (var optionDto in groupDto.Options)
                    {
                        var itemOption = new ItemOption
                        {
                            OptionGroupId = optionGroup.OptionGroupId,
                            OptionName = optionDto.OptionName,
                            Price = optionDto.Price,
                            IsDefault = optionDto.IsDefault
                        };
                        _context.ItemOptions.Add(itemOption);
                    }
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Menus.Any(e => e.MenuId == id))
                {
                    return false;
                }
                else
                {
                    throw;
                }
            }
            return true;
        }

        public async Task<bool> DeleteMenuAsync(int id)
        {
            var menu = await _context.Menus.FindAsync(id);
            if (menu == null) return false;

            var menuOptionGroups = _context.MenuOptionGroups.Where(mog => mog.MenuId == id);
            _context.MenuOptionGroups.RemoveRange(menuOptionGroups);

            _context.Menus.Remove(menu);
            await _context.SaveChangesAsync();

            return true;
        }
    public async Task<MenuDto> GetMenuAsync(int id)
        {
            var menu = await _context.Menus
                .Include(m => m.MenuOptionGroups)
                    .ThenInclude(mog => mog.ItemOptionGroup)
                        .ThenInclude(og => og.ItemOptions)
                .Where(m => m.MenuId == id)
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
                .FirstOrDefaultAsync();

            return menu;
        }

        public async Task<List<MenuDto>> GetAllMenusAsync()
        {
            var menus = await _context.Menus
                .Include(m => m.MenuOptionGroups)
                    .ThenInclude(mog => mog.ItemOptionGroup)
                        .ThenInclude(og => og.ItemOptions)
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

            return menus;
        }
    }
}