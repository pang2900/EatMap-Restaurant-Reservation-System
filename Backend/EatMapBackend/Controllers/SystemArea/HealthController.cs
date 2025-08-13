using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Get()
        {
            return Ok(new { status = "Healthy" });
        }

        [HttpGet("db")]
        [AllowAnonymous]
        public IActionResult Db()
        {
            // 這裡可以加上資料庫檢查邏輯，暫時直接回傳 OK
            return Ok(new { status = "DB Healthy" });
        }

        [HttpGet("cache")]
        [AllowAnonymous]
        public IActionResult Cache()
        {
            // 這裡可以加上快取檢查邏輯，暫時直接回傳 OK
            return Ok(new { status = "Cache Healthy" });
        }
    }
} 