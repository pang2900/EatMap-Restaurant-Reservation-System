using EatMapBackend.Dtos.Customer;
using EatMapBackend.Models;
using EatMapBackend.Services;
using EatMapBackend.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Controllers.Customer
{
    [Route("api/customer/comments")]
    [ApiController]
    [AllowAnonymous]
    public class CustomerCommentsController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly WeatherArchiveService _weatherService;

        public CustomerCommentsController(EatMapV2Context context, WeatherArchiveService weatherService)
        {
            _context = context;
            _weatherService = weatherService;
        }

        // 顯示多筆評論（依餐廳ID查詢）
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerCommentsDto>>> GetComments([FromQuery] int restaurantId)
        {
            var comments = await _context.Comments
                .Include(c => c.Restaurant) // 包含餐廳資訊以取得地址
                .Where(c => c.RestaurantId == restaurantId && c.State != false) // 顯示已通過和待審核的評論，false的顯示違反規定卡片
                .AsNoTracking()
                .ToListAsync();

            if (comments == null || comments.Count == 0)
                return Ok(new List<CustomerCommentsDto>());

            var commentIds = comments.Select(c => c.CommentId).ToList();
            var likes = await _context.CommentLikes
                .Where(cl => cl.CommentId.HasValue && commentIds.Contains(cl.CommentId.Value))
                .ToListAsync();
            var photos = await _context.CommentPhotos
                .Where(p => p.CommentId.HasValue && commentIds.Contains(p.CommentId.Value) && p.PhotoUrl != null)
                .ToListAsync();

            var result = new List<CustomerCommentsDto>();

            foreach (var comment in comments)
            {
                // 從餐廳地址提取地區資訊
                string district = "高雄市";
                if (comment.Restaurant?.Address != null)
                {
                    district = WeatherHelper.ExtractDistrictFromAddress(comment.Restaurant.Address);
                }

                // 查詢訪問日期的天氣資料（智能快取）
                string weatherInfo = "";
                if (comment.CommentDate.HasValue)
                {
                    // 只查詢資料庫中的歷史資料，不呼叫 API
                    var weather = await _weatherService.GetWeatherForDate(district, comment.CommentDate.Value);
                    
                    // 格式化天氣資訊
                    if (weather != null)
                    {
                        weatherInfo = WeatherHelper.FormatWeatherInfo(
                            weather.District, 
                            weather.Date, 
                            weather.WeatherDescription ?? "", 
                            weather.WeatherTemperature ?? ""
                        );
                    }
                }

                result.Add(new CustomerCommentsDto
                {
                    CommentId = comment.CommentId,
                    RestaurantId = comment.RestaurantId,
                    MemberId = comment.MemberId,
                    Title = comment.Title,
                    Content = comment.Content,
                    EnvironmentStar = comment.EnvironmentStar,
                    FoodStar = comment.FoodStar,
                    ServiceStar = comment.ServiceStar,
                    MoneyRange = comment.MoneyRange,
                    CommentDate = comment.CommentDate,
                    Good = likes.Count(l => l.CommentId == comment.CommentId),
                    IsDeleted = false, // 已通過和待審核的評論都不是已刪除狀態
                    IsPending = comment.State == true, // 標記待審核的評論 (true = 待審核)
                    WeatherInfo = weatherInfo, // 添加天氣資訊
                    Photos = photos
                        .Where(p => p.CommentId == comment.CommentId)
                        .Select(p => new CustomerCommentsDto.CustomerCommentPhotoDto
                        {
                            PhotoUrl = p.PhotoUrl ?? string.Empty,
                            IsPrimary = p.IsPrimary ?? false
                        }).ToList()
                });
            }

            return Ok(result);
        }

        // 顯示已下架的評論（違反規定）
        [HttpGet("rejected")]
        public async Task<ActionResult<IEnumerable<CustomerCommentsDto>>> GetRejectedComments([FromQuery] int restaurantId)
        {
            var comments = await _context.Comments
                .Where(c => c.RestaurantId == restaurantId && c.State == false) // 只顯示已下架的評論
                .AsNoTracking()
                .ToListAsync();

            if (comments == null || comments.Count == 0)
                return Ok(new List<CustomerCommentsDto>());

            var result = comments.Select(comment => new CustomerCommentsDto
            {
                CommentId = comment.CommentId,
                RestaurantId = comment.RestaurantId,
                MemberId = comment.MemberId,
                Title = "該評論已被刪除",
                Content = "此評論因違反社群規範已被移除。",
                EnvironmentStar = 0,
                FoodStar = 0,
                ServiceStar = 0,
                MoneyRange = 0,
                CommentDate = comment.CommentDate,
                Good = 0,
                IsDeleted = true, // 標記為已刪除狀態
                IsPending = false,
                Photos = new List<CustomerCommentsDto.CustomerCommentPhotoDto>()
            }).ToList();

            return Ok(result);
        }

        // 修改評論
        // [HttpPut("{id}")]
        // public async Task<IActionResult> UpdateComment(int id, [FromBody] CustomerCommentsDto dto)
        // {
        //     if (id != dto.CommentId)
        //         return BadRequest();

        //     var comment = await _context.Comments.FindAsync(id);
        //     if (comment == null)
        //         return NotFound();

        //     // 只允許修改部分欄位
        //     comment.Title = dto.Title;
        //     comment.Content = dto.Content;
        //     comment.EnvironmentStar = dto.EnvironmentStar;
        //     comment.FoodStar = dto.FoodStar;
        //     comment.ServiceStar = dto.ServiceStar;
        //     comment.MoneyRange = dto.MoneyRange;
        //     // 不允許修改 Good、CommentDate、MemberId、RestaurantId

        //     await _context.SaveChangesAsync();
        //     return NoContent();
        // }
    }
}