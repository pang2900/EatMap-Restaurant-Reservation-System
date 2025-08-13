using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Models;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public TestController(EatMapV2Context context)
        {
            _context = context;
        }

        [HttpGet("database-connection")]
        public async Task<IActionResult> TestDatabaseConnection()
        {
            try
            {
                // 測試資料庫連線
                var canConnect = await _context.Database.CanConnectAsync();
                
                if (canConnect)
                {
                    // 嘗試查詢一個簡單的資料表
                    var restaurantCount = await _context.Restaurants.CountAsync();
                    
                    return Ok(new
                    {
                        success = true,
                        message = "資料庫連線成功！",
                        restaurantCount = restaurantCount,
                        databaseName = _context.Database.GetDbConnection().Database,
                        serverName = _context.Database.GetDbConnection().DataSource
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "無法連接到資料庫"
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "資料庫連線測試失敗",
                    error = ex.Message
                });
            }
        }

        [HttpGet("tables")]
        public async Task<IActionResult> GetTables()
        {
            try
            {
                var tables = await _context.Database.SqlQueryRaw<string>(
                    "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'"
                ).ToListAsync();

                return Ok(new
                {
                    success = true,
                    tables = tables
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "無法取得資料表清單",
                    error = ex.Message
                });
            }
        }

        
    }
} 