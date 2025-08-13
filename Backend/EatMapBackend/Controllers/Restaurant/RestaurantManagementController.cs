using EatMapBackend.Dtos;
using EatMapBackend.Dtos.Customer;
using EatMapBackend.Dtos.RestaurantAdmin;
using EatMapBackend.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Restaurant {
    [Route("api/owner/restaurants")]
    [ApiController]
    public class RestaurantManagementController : ControllerBase {
        private readonly IWebHostEnvironment _env;
        private readonly EatMapV2Context _context;

        public RestaurantManagementController(IWebHostEnvironment env, EatMapV2Context context) {
            _env = env;
            _context = context;
        }

        private int? GetMemberIdFromToken() {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var mid) ? mid : (int?)null;
        }

        /* ---------- GET: api/owner/restaurants ---------- */

        [HttpGet]
        [Authorize(Roles = "restaurantowner")]
        public async Task<ActionResult<IEnumerable<MyRestaurantDTO>>> GetMyRestaurants() {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            var restaurantIds = await _context.RestaurantStaff
                .Where(rs => rs.MemberId == memberId && rs.StaffRoleId == 1)
                .Select(rs => rs.RestaurantId)
                .ToListAsync();

            if (!restaurantIds.Any())
                return NotFound(new { message = "You do not manage any restaurants." });

            var ownerName = await _context.Members
                .Where(m => m.MemberId.Equals(memberId))
                .Select(m => m.Nickname)
                .FirstOrDefaultAsync();

            string[] WeekDayName = {
                 "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六"
            };

            var restaurants = await _context.Restaurants
                .AsNoTracking()
                .AsSplitQuery()
                .Include(r => r.RestaurantCategoryMaps).ThenInclude(rc => rc.Category)
                .Include(r => r.RestaurantPhotos)
                .Include(r => r.Comments)
                .Include(r => r.RestaurantDescriptions)
                .Include(r => r.RestaurantHours)
                .Where(r => restaurantIds.Contains(r.RestaurantId))
                .ToListAsync();

            var policies = await _context.RestaurantPolicyMaps
                .Where(rp => restaurantIds.Contains(rp.RestaurantId))
                .Join(_context.Policies,
                      rp => rp.PolicyId,
                      p => p.PolicyId,
                      (rp, p) => new RestaurantPolicyDto {
                          PolicyId = p.PolicyId,
                          PolicyName = p.PolicyName,
                          PolicyDescription = p.PolicyDescription,
                          PolicyPhoto = p.PolicyPhoto ?? ""
                      })
                .ToListAsync();

            var result = restaurants
                .Select(r => new MyRestaurantDTO {
                    RestaurantId = r.RestaurantId,
                    OwnerName = ownerName,
                    Name = r.Name,
                    Address = r.Address,
                    Phone = r.Phone,
                    AverageCost = r.PriceRange,
                    SumOfRatings = r.Comments.Average(c => (double?)c.EnvironmentStar) ?? 0,
                    CommentCount = r.Comments.Count(),
                    Categories = r.RestaurantCategoryMaps
                        .Select(rc => new CategoriesDto {
                            CategoryId = rc.Category.CategoryId,
                            CategoryName = rc.Category.CategoryName
                        })
                        .ToList(),
                    ServiceMode = r.ServiceMode,
                    PrimaryImageUrl = r.RestaurantPhotos.Where(p => p.IsPrimary == true)
                                                     .Select(p => p.PhotoUrl)
                                                     .FirstOrDefault() ?? "",
                    OtherImageUrl = r.RestaurantPhotos.Where(p => p.IsPrimary != true)
                                                     .Select(p => new OtherImageDto {
                                                         PhotoId = p.PhotoId,
                                                         PhotoUrl = p.PhotoUrl,
                                                     })
                                                     .ToList(),
                    OpenHours = Enumerable.Range(1, 7)
                    .Select(i => new OpenHourDayDto {
                        WeekDay = i,
                        DayName = WeekDayName[i % 7],
                        Slots = r.RestaurantHours
                                    .Where(oh => oh.WeekDay == i && oh.OpenTime != oh.CloseTime)
                                    .OrderBy(oh => oh.OpenTime)
                                    .Select(oh => new HourSlotDto {
                                        OpenTime = oh.OpenTime.ToString("HH:mm"),
                                        CloseTime = oh.CloseTime.ToString("HH:mm")
                                    }).ToList()
                    }).ToList(),
                    Policies = policies,
                    IsActive = r.IsActive,
                    Description = r.RestaurantDescriptions.Select(rd => rd.DescriptionText).FirstOrDefault() ?? "",
                    MenuItems = new List<MenuItemDto>(),
                    Comments = new List<CommentDetailDto>()
                })
                .ToList();

            return Ok(result);
        }

        // 取出所有餐廳用餐規則
        // GET: api/owner/restaurants/policies
        [HttpGet("policies")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<ActionResult<IEnumerable<RestaurantPolicyDto>>> GetAllPolicies() {
            var policies = await _context.Policies
                .Select(p => new RestaurantPolicyDto {
                    PolicyId = p.PolicyId,
                    PolicyName = p.PolicyName,
                    PolicyDescription = p.PolicyDescription,
                    PolicyPhoto = p.PolicyPhoto
                })
                .ToListAsync();

            return Ok(policies);
        }

        // 修改餐廳用餐規則
        // GET: api/owner/restaurants/{restaurantId}/policies
        [HttpPut("{restaurantId}/policies")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> UpdateRestaurantPolicies(int restaurantId, [FromBody] List<int> policyIds) {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            // 確認該餐廳是此使用者管理的
            var isOwner = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);

            if (!isOwner)
                return Forbid("您無權修改此餐廳的規則");

            // 驗證規則是否存在，只會留有存在的
            var validPolicyIds = await _context.Policies
               .Where(c => policyIds.Contains(c.PolicyId))
               .Select(c => c.PolicyId)
               .ToListAsync();

            // 發現傳入的與檢查的數量不同
            if (validPolicyIds.Count != policyIds.Count)
                return BadRequest("Some policyIds are invalid.");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try {
                // 清除原本的規則
                var existingMappings = await _context.RestaurantPolicyMaps
                    .Where(rpm => rpm.RestaurantId == restaurantId)
                    .ToListAsync();

                _context.RestaurantPolicyMaps.RemoveRange(existingMappings);

                // 新增新的規則
                var newMappings = validPolicyIds
                    .Distinct()
                    .Select(pid => new RestaurantPolicyMap {
                        RestaurantId = restaurantId,
                        PolicyId = pid
                    });

                await _context.RestaurantPolicyMaps.AddRangeAsync(newMappings);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { message = "餐廳規則已更新成功" });
            } catch (Exception ex) {
                await transaction.RollbackAsync();
                return StatusCode(500, "更新餐廳規則時發生錯誤");
            }
        }


        // 取出所有類別ID及類別名稱
        // GET: api/owner/restaurants/categories
        [HttpGet("categories")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<ActionResult<IEnumerable<CategoriesDto>>> GetCategories() {
            var categories = await _context.Categories
                .Select(c => new CategoriesDto {
                   CategoryId = c.CategoryId,
                   CategoryName = c.CategoryName 
                })
                .ToListAsync();
            return categories;
        }

        // 餐廳類別修改
        // PUT: api/owner/restaurants/{restaurantId}/categories
        [HttpPut("{restaurantId}/categories")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> UpdateRestaurantCategories(int restaurantId, [FromBody] List<int> categoryIds) {
            // 驗證餐廳是否存在
            var restaurantExists = await _context.Restaurants.AnyAsync(r => r.RestaurantId == restaurantId);
            if (!restaurantExists) {
                return NotFound($"Restaurant with ID {restaurantId} not found.");
            }

            // 驗證類別是否存在，只會留有存在的
            var validCategoryIds = await _context.Categories
                .Where(c => categoryIds.Contains(c.CategoryId))
                .Select(c => c.CategoryId)
                .ToListAsync();

            // 發現傳入的與檢查的數量不同
            if (validCategoryIds.Count != categoryIds.Count)
                return BadRequest("Some CategoryIds are invalid.");

            using var transaction = await _context.Database.BeginTransactionAsync();

            try { 
                // 刪除原有的類別對應
                var existingMappings = _context.RestaurantCategoryMaps
                    .Where(m => m.RestaurantId == restaurantId);
                _context.RestaurantCategoryMaps.RemoveRange(existingMappings);

                // 新增新的類別對應
                var newMappings = validCategoryIds.Select(cid => {
                    var category = new Category { CategoryId = cid };
                    _context.Attach(category); // 告訴 EF Core：這是已存在的 Category，不要新增
                    return new RestaurantCategoryMap {
                        RestaurantId = restaurantId,
                        CategoryId = cid,
                        Category = category
                    };
                });

                await _context.RestaurantCategoryMaps.AddRangeAsync(newMappings);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync(); // 沒有錯誤就正式提交

                return Ok("Restaurant categories updated successfully.");
            } catch (Exception ex) {
                // 發生錯誤，自動回滾
                await transaction.RollbackAsync();
                return StatusCode(500, $"Update failed: {ex.Message}");
            }
        }

        // 修改餐廳敘述
        // PUT: api/owner/restaurants/{restaurantId}/description
        [HttpPut("{restaurantId}/description")]
        public async Task<IActionResult> UpdateDescription(int restaurantId, [FromBody] UpdateDescriptionDto dto) {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            // 確認該餐廳是此使用者管理的
            var isOwner = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);

            if (!isOwner)
                return Forbid("您無權修改此餐廳的敘述");

            var restaurant = await _context.Restaurants.FindAsync(restaurantId);
            if (restaurant == null)
                return NotFound($"找不到 ID 為 {restaurantId} 的餐廳");

            var restaurantDescript = await _context.RestaurantDescriptions
                .FirstOrDefaultAsync(rd => rd.RestaurantId == restaurantId);

            var descriptionText = dto.Description?.Trim();
            if (string.IsNullOrWhiteSpace(descriptionText))
                return BadRequest("敘述不可為空");

            try {
                if (restaurantDescript == null) {
                    restaurantDescript = new RestaurantDescription {
                        RestaurantId = restaurantId,
                        DescriptionText = dto.Description.Trim()
                    };
                    _context.RestaurantDescriptions.Add(restaurantDescript);
                } else {
                    restaurantDescript.DescriptionText = descriptionText;
                    restaurantDescript.UpdatedDate = DateTime.UtcNow;
                }

                await _context.SaveChangesAsync();
                return NoContent(); // 或 return Ok(restaurant);
            } catch (DbUpdateException ex) {
                // 可記錄 log 或回傳錯誤訊息
                return StatusCode(500, "更新失敗，請稍後再試");
            }
        }

        // 圖片寫入
        // PUT: api/owner/restaurants/{restaurantId}/image
        [HttpPut("{restaurantId}/image")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> ReplacePrimaryImage(int restaurantId, IFormFile image, [FromForm] bool isPrimary) {
            var memberId = GetMemberIdFromToken();
            if (memberId == null)
                return Unauthorized("未登入或 Token 錯誤");

            var restaurant = await _context.Restaurants
                .Include(r => r.RestaurantPhotos)
                .Include(r => r.RestaurantStaffs)
                .Where(r =>
                    r.RestaurantId == restaurantId &&
                    r.RestaurantStaffs.Any(rs => rs.MemberId == memberId && rs.StaffRoleId == 1))
                .FirstOrDefaultAsync();

            if (restaurant == null)
                return NotFound("找不到該餐廳或非擁有者");

            if (image == null || image.Length == 0)
                return BadRequest("請選擇要上傳的圖片");

            if (image.Length > 5 * 1024 * 1024) // 5MB
                return BadRequest("圖片大小不可超過 5MB");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(image.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
                return BadRequest("只支援 JPG 或 PNG 格式的圖片");

            var fileName = "";
            if (isPrimary) {
                fileName = $"main_{restaurantId}{extension}";
            } else {
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                fileName = $"{restaurantId}_{timestamp}_{Guid.NewGuid().ToString().Substring(0, 4)}{extension}";
            }

            var folderPath = Path.Combine(_env.WebRootPath, "images", "restaurant", restaurantId.ToString());
            Directory.CreateDirectory(folderPath); // 若不存在就建立

            var savePath = Path.Combine(folderPath, fileName);

            var imageUrl = $"/images/restaurant/{restaurantId}/{fileName}";

            // 覆蓋圖片
            using var stream = new FileStream(savePath, FileMode.Create);
            await image.CopyToAsync(stream);

            var PhotoAdd = () => {
                restaurant.RestaurantPhotos.Add(new RestaurantPhoto {
                    RestaurantId = restaurantId,
                    PhotoUrl = imageUrl,
                    IsPrimary = isPrimary,
                    UploadedDate = DateTime.UtcNow
                });
            };

            if (isPrimary) {
                // 尋找原本主圖記錄
                var primaryPhoto = restaurant.RestaurantPhotos.FirstOrDefault(p => p.IsPrimary);

                if (primaryPhoto != null) {
                    // 更新原主圖資訊，不刪除記錄
                    primaryPhoto.PhotoUrl = imageUrl;
                    primaryPhoto.UploadedDate = DateTime.UtcNow;
                } else {
                    // 建立新主圖記錄
                    PhotoAdd();
                }
            } else {
                PhotoAdd();
            }

            await _context.SaveChangesAsync();

            return Ok(new {
                message = "圖片更新成功",
                photoId = restaurant.RestaurantPhotos
                    .Where(p => p.PhotoUrl == imageUrl)
                    .Select(p => p.PhotoId)
                    .FirstOrDefault(),
                imageUrl,
                isPrimary,
                uploadedDate = DateTime.UtcNow
            });
        }

        // 刪除所選圖片
        // Delete: api/owner/restaurants/{restaurantId}/image/{photoId}
        [HttpDelete("{restaurantId}/image/{photoId}")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> DeleteRestaurantImage(int restaurantId, int photoId) {
            var memberId = GetMemberIdFromToken();
            if (memberId == null)
                return Unauthorized("未登入或 Token 錯誤");

            var restaurant = await _context.Restaurants
                .Include(r => r.RestaurantPhotos)
                .Include(r => r.RestaurantStaffs)
                .Where(r =>
                    r.RestaurantId == restaurantId &&
                    r.RestaurantStaffs.Any(rs => rs.MemberId == memberId && rs.StaffRoleId == 1))
                .FirstOrDefaultAsync();

            if (restaurant == null)
                return NotFound("找不到該餐廳或非擁有者");

            var photo = restaurant.RestaurantPhotos.FirstOrDefault(p => p.PhotoId == photoId);
            if (photo == null)
                return NotFound("找不到該圖片");

            // 刪除實體檔案
            var filePath = Path.Combine(_env.WebRootPath, photo.PhotoUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(filePath)) {
                System.IO.File.Delete(filePath);
            }

            // 移除資料庫記錄
            _context.RestaurantPhotos.Remove(photo);
            await _context.SaveChangesAsync();

            return Ok(new {
                message = "圖片刪除成功",
                photoId
            });
        }

        // 更新餐廳營業時間
        // POST: api/owner/restaurants/{restaurantId}/hours
        [HttpPost("{restaurantId}/hours")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> UpdateRestaurantHours(int restaurantId, List<OpenHourDayDto> hours) {
            var restaurant = await _context.Restaurants
                .Include(r => r.RestaurantHours)
                .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId);

            if (restaurant == null)
                return NotFound();

            // 清除原有時段
            if (restaurant.RestaurantHours.Any()) {
                _context.RestaurantHours.RemoveRange(restaurant.RestaurantHours);
            }

            // 加入新時段
            var newHours = hours
            .SelectMany(h => h.Slots.Select(slot => new RestaurantHour {
                RestaurantId = restaurantId,
                WeekDay = h.WeekDay,
                OpenTime = TimeOnly.Parse(slot.OpenTime),
                CloseTime = TimeOnly.Parse(slot.CloseTime)
            }))
            .ToList();

            await _context.RestaurantHours.AddRangeAsync(newHours);
            await _context.SaveChangesAsync();

            return Ok();
        }

        // 更新餐廳營業模式
        // PATCH: api/owner/restaurants/{restaurantId}/service-mode
        [HttpPatch("{restaurantId}/service-mode")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<IActionResult> PatchServiceMode(int restaurantId, [FromBody] UpdateServiceModeDto dto) {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            var ownedIds = await _context.RestaurantStaff
                .Where(rs => rs.MemberId == memberId && rs.StaffRoleId == 1)
                .Select(rs => rs.RestaurantId)
                .ToListAsync();

            if (!ownedIds.Any())
                return NotFound(new { message = "You do not manage any restaurants." });

            var validModes = new[] { "訂位", "自取", "訂位及自取" };
            if (!validModes.Contains(dto.ServiceMode)) {
                return BadRequest(new { error = "無效的服務模式" });
            }

            var restaurant = await _context.Restaurants.FindAsync(restaurantId);
            if (restaurant == null || !ownedIds.Contains(restaurantId)) {
                return NotFound(new { error = "找不到餐廳或您無權限修改。" });
            }

            restaurant.ServiceMode = dto.ServiceMode;
            await _context.SaveChangesAsync();

            return Ok(new {
                message = "服務模式已更新",
                data = new {
                    restaurant.RestaurantId,
                    restaurant.Name,
                    restaurant.ServiceMode
                }
            });
        }

        // 餐廳上下架
        // PATCH: api/restaurant/{restaurantId}/activation
        [HttpPatch("{restaurantId}/activation")]
        public async Task<IActionResult> UpdateActivation(int restaurantId,[FromBody] bool isActive) {
            // 取得使用者 ID
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            var ownedIds = await _context.RestaurantStaff
                .Where(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1)
                .Select(rs => rs.RestaurantId)
                .ToListAsync();

            if (!ownedIds.Any())
                return NotFound(new { message = "You do not manage any restaurants." });

            var restaurant = await _context.Restaurants
                .FirstOrDefaultAsync(r => r.RestaurantId == restaurantId);

            if (restaurant == null)
                return NotFound(new { success = false, message = "找不到餐廳" });

            // 若要啟用，需檢查資料完整性
            if (isActive) {
                var categories = await _context.RestaurantCategoryMaps
                    .Where(rcm => rcm.RestaurantId == restaurantId)
                    .Select(rcm => rcm.CategoryId)
                    .ToListAsync();

                if (!categories.Any()) {
                    return BadRequest(new {
                        success = false,
                        message = "餐廳未設定類別，無法啟用"
                    });
                }

                var photos = await _context.RestaurantPhotos
                    .Where(rp => rp.RestaurantId == restaurantId && rp.IsPrimary)
                    .ToListAsync();

                if (!photos.Any()) {
                    return BadRequest(new {
                        success = false,
                        message = "餐廳未設定主圖，無法啟用"
                    });
                }

                var descriptions = await _context.RestaurantDescriptions
                    .Where(rd => rd.RestaurantId == restaurantId)
                    .ToListAsync();

                if (!descriptions.Any()) {
                    return BadRequest(new {
                        success = false,
                        message = "餐廳未設定敘述，無法啟用"
                    });
                }

                var hours = await _context.RestaurantHours
                    .Where(rh => rh.RestaurantId == restaurantId)
                    .ToListAsync();

                if (!hours.Any()) {
                    return BadRequest(new {
                        success = false,
                        message = "餐廳未設定營業時間，無法啟用"
                    });
                }
            }

            restaurant.IsActive = isActive ? "啟用" : "未啟用";
            restaurant.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new {
                success = true,
                message = "餐廳狀態已更新",
                data = new {
                    restaurantId = restaurant.RestaurantId,
                    isActive = restaurant.IsActive,
                    updatedAt = restaurant.UpdatedDate
                }
            });
        }
    }
}