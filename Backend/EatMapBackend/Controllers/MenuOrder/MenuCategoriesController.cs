
using EatMapBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Dtos.Menu;

namespace EatMapBackend.Controllers.Menus
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuCategoriesController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public MenuCategoriesController(EatMapV2Context context)
        {
            _context = context;
        }

        // GET: api/MenuCategories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuCategoryDto>>> GetMenuCategories()
        {
            return await _context.MenuCategories
                .Select(mc => new MenuCategoryDto
                {
                    MenuCategoryId = mc.MenuCategoryId,
                    CategoryName = mc.CategoryName
                })
                .ToListAsync();
        }

        // POST: api/MenuCategories
        [HttpPost]
        public async Task<ActionResult<MenuCategoryDto>> PostMenuCategory(MenuCategoryDto menuCategoryDto)
        {
            var menuCategory = new MenuCategory
            {
                CategoryName = menuCategoryDto.CategoryName
            };

            _context.MenuCategories.Add(menuCategory);
            await _context.SaveChangesAsync();

            menuCategoryDto.MenuCategoryId = menuCategory.MenuCategoryId;

            return CreatedAtAction(nameof(GetMenuCategories), new { id = menuCategory.MenuCategoryId }, menuCategoryDto);
        }

        // PUT: api/MenuCategories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMenuCategory(int id, MenuCategoryDto menuCategoryDto)
        {
            if (id != menuCategoryDto.MenuCategoryId)
            {
                return BadRequest();
            }

            var menuCategory = await _context.MenuCategories.FindAsync(id);
            if (menuCategory == null)
            {
                return NotFound();
            }

            menuCategory.CategoryName = menuCategoryDto.CategoryName;
            _context.Entry(menuCategory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MenuCategoryExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/MenuCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuCategory(int id)
        {
            var menuCategory = await _context.MenuCategories.FindAsync(id);
            if (menuCategory == null)
            {
                return NotFound();
            }

            _context.MenuCategories.Remove(menuCategory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MenuCategoryExists(int id)
        {
            return _context.MenuCategories.Any(e => e.MenuCategoryId == id);
        }
    }
}
