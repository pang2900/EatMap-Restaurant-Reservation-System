using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos.Notification;
using System.Text.Json;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/notification-templates")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminNotificationTemplateController : ControllerBase
    {
        private readonly ILogger<AdminNotificationTemplateController> _logger;
        private static readonly Dictionary<int, NotificationTemplateDto> _templates = new();
        private static int _nextId = 1;

        public AdminNotificationTemplateController(ILogger<AdminNotificationTemplateController> logger)
        {
            _logger = logger;
            InitializeDefaultTemplates();
        }

        /// <summary>
        /// 獲取所有通知模板
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllTemplates([FromQuery] string? type = null, [FromQuery] bool? isActive = null)
        {
            try
            {
                await Task.CompletedTask; // 模擬異步操作

                var templates = _templates.Values.AsEnumerable();

                // 過濾掉可能有問題的模板
                templates = templates.Where(t => t != null && !string.IsNullOrEmpty(t.NotificationType));

                if (!string.IsNullOrEmpty(type))
                {
                    templates = templates.Where(t => t.NotificationType.Equals(type, StringComparison.OrdinalIgnoreCase));
                }

                if (isActive.HasValue)
                {
                    templates = templates.Where(t => t.IsActive == isActive.Value);
                }

                var result = templates
                    .OrderBy(t => t.NotificationType ?? string.Empty)
                    .ThenBy(t => t.TemplateName ?? string.Empty)
                    .ToList();

                _logger.LogInformation("Retrieved {Count} notification templates", result.Count);

                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving notification templates");
                return StatusCode(500, new { success = false, message = "獲取通知模板時發生錯誤" });
            }
        }

        /// <summary>
        /// 獲取特定通知模板
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTemplate(int id)
        {
            await Task.CompletedTask;

            if (!_templates.TryGetValue(id, out var template))
            {
                return NotFound(new { success = false, message = "通知模板不存在" });
            }

            return Ok(new { success = true, data = template });
        }

        /// <summary>
        /// 創建通知模板
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateTemplate([FromBody] NotificationTemplateDto dto)
        {
            await Task.CompletedTask;

            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "輸入資料驗證失敗", errors = ModelState });
            }

            // 檢查模板名稱是否重複
            if (_templates.Values.Any(t => t.TemplateName == dto.TemplateName && t.NotificationType == dto.NotificationType))
            {
                return Conflict(new { success = false, message = "相同類型下已存在同名模板" });
            }

            var template = new NotificationTemplateDto
            {
                TemplateId = _nextId++,
                TemplateName = dto.TemplateName,
                NotificationType = dto.NotificationType,
                Title = dto.Title,
                Content = dto.Content,
                IsPush = dto.IsPush,
                IsEmail = dto.IsEmail,
                IsSms = dto.IsSms,
                Priority = dto.Priority,
                IsActive = dto.IsActive,
                Description = dto.Description,
                Variables = dto.Variables ?? new List<string>()
            };

            _templates[template.TemplateId.Value] = template;

            _logger.LogInformation("Created notification template: {TemplateName} for type: {NotificationType}", 
                template.TemplateName, template.NotificationType);

            return CreatedAtAction(nameof(GetTemplate), new { id = template.TemplateId }, 
                new { success = true, message = "通知模板創建成功", data = template });
        }

        /// <summary>
        /// 更新通知模板
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTemplate(int id, [FromBody] NotificationTemplateDto dto)
        {
            await Task.CompletedTask;

            if (!_templates.TryGetValue(id, out var existingTemplate))
            {
                return NotFound(new { success = false, message = "通知模板不存在" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new { success = false, message = "輸入資料驗證失敗", errors = ModelState });
            }

            // 檢查模板名稱是否與其他模板重複
            if (_templates.Values.Any(t => t.TemplateId != id && t.TemplateName == dto.TemplateName && t.NotificationType == dto.NotificationType))
            {
                return Conflict(new { success = false, message = "相同類型下已存在同名模板" });
            }

            existingTemplate.TemplateName = dto.TemplateName;
            existingTemplate.NotificationType = dto.NotificationType;
            existingTemplate.Title = dto.Title;
            existingTemplate.Content = dto.Content;
            existingTemplate.IsPush = dto.IsPush;
            existingTemplate.IsEmail = dto.IsEmail;
            existingTemplate.IsSms = dto.IsSms;
            existingTemplate.Priority = dto.Priority;
            existingTemplate.IsActive = dto.IsActive;
            existingTemplate.Description = dto.Description;
            existingTemplate.Variables = dto.Variables ?? new List<string>();

            _logger.LogInformation("Updated notification template: {TemplateName} (ID: {TemplateId})", 
                existingTemplate.TemplateName, id);

            return Ok(new { success = true, message = "通知模板更新成功", data = existingTemplate });
        }

        /// <summary>
        /// 刪除通知模板
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            await Task.CompletedTask;

            if (!_templates.TryGetValue(id, out var template))
            {
                return NotFound(new { success = false, message = "通知模板不存在" });
            }

            _templates.Remove(id);

            _logger.LogInformation("Deleted notification template: {TemplateName} (ID: {TemplateId})", 
                template.TemplateName, id);

            return Ok(new { success = true, message = "通知模板刪除成功" });
        }

        /// <summary>
        /// 切換模板狀態
        /// </summary>
        [HttpPut("{id}/toggle-status")]
        public async Task<IActionResult> ToggleTemplateStatus(int id)
        {
            await Task.CompletedTask;

            if (!_templates.TryGetValue(id, out var template))
            {
                return NotFound(new { success = false, message = "通知模板不存在" });
            }

            template.IsActive = !template.IsActive;

            _logger.LogInformation("Toggled notification template status: {TemplateName} (ID: {TemplateId}) to {Status}", 
                template.TemplateName, id, template.IsActive ? "Active" : "Inactive");

            return Ok(new { 
                success = true, 
                message = $"通知模板已{(template.IsActive ? "啟用" : "停用")}", 
                data = new { template.TemplateId, template.IsActive } 
            });
        }

        /// <summary>
        /// 獲取通知類型列表
        /// </summary>
        [HttpGet("notification-types")]
        public async Task<IActionResult> GetNotificationTypes()
        {
            await Task.CompletedTask;

            var types = new[]
            {
                new { value = "System", label = "系統通知" },
                new { value = "Reservation", label = "預約通知" },
                new { value = "Order", label = "訂單通知" },
                new { value = "Comment", label = "評論通知" },
                new { value = "Member", label = "會員通知" },
                new { value = "Restaurant", label = "餐廳通知" },
                new { value = "Payment", label = "付款通知" },
                new { value = "Promotion", label = "促銷通知" }
            };

            return Ok(new { success = true, data = types });
        }

        /// <summary>
        /// 預覽通知模板
        /// </summary>
        [HttpPost("{id}/preview")]
        public async Task<IActionResult> PreviewTemplate(int id, [FromBody] Dictionary<string, string> variables)
        {
            await Task.CompletedTask;

            if (!_templates.TryGetValue(id, out var template))
            {
                return NotFound(new { success = false, message = "通知模板不存在" });
            }

            var previewTitle = ReplaceVariables(template.Title, variables);
            var previewContent = ReplaceVariables(template.Content, variables);

            return Ok(new { 
                success = true, 
                data = new { 
                    title = previewTitle,
                    content = previewContent,
                    originalTitle = template.Title,
                    originalContent = template.Content,
                    variables = template.Variables
                } 
            });
        }

        private void InitializeDefaultTemplates()
        {
            if (_templates.Any()) return;

            try
            {
                var defaultTemplates = new[]
                {
                    new NotificationTemplateDto
                    {
                        TemplateId = _nextId++,
                        TemplateName = "預約確認通知",
                        NotificationType = "Reservation",
                        Title = "預約確認 - {restaurantName}",
                        Content = "親愛的 {memberName}，您在 {restaurantName} 的預約已確認。預約時間：{reservationTime}，人數：{partySize}。",
                        IsPush = true,
                        IsEmail = false,
                        IsSms = false,
                        Priority = 2,
                        IsActive = true,
                        Description = "預約確認時發送給會員的通知",
                        Variables = new List<string> { "memberName", "restaurantName", "reservationTime", "partySize" },
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new NotificationTemplateDto
                    {
                        TemplateId = _nextId++,
                        TemplateName = "預約取消通知",
                        NotificationType = "Reservation",
                        Title = "預約取消 - {restaurantName}",
                        Content = "親愛的 {memberName}，您在 {restaurantName} 的預約已取消。如有疑問請聯繫客服。",
                        IsPush = true,
                        IsEmail = true,
                        IsSms = false,
                        Priority = 3,
                        IsActive = true,
                        Description = "預約取消時發送給會員的通知",
                        Variables = new List<string> { "memberName", "restaurantName" },
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new NotificationTemplateDto
                    {
                        TemplateId = _nextId++,
                        TemplateName = "系統維護通知",
                        NotificationType = "System",
                        Title = "系統維護通知",
                        Content = "系統將於 {maintenanceTime} 進行維護，預計維護時間 {duration}。維護期間服務可能暫時中斷，敬請見諒。",
                        IsPush = true,
                        IsEmail = true,
                        IsSms = false,
                        Priority = 1,
                        IsActive = true,
                        Description = "系統維護時發送的通知",
                        Variables = new List<string> { "maintenanceTime", "duration" },
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                foreach (var template in defaultTemplates)
                {
                    if (template.TemplateId.HasValue)
                    {
                        _templates[template.TemplateId.Value] = template;
                    }
                }

                _logger.LogInformation("Initialized {Count} default notification templates", defaultTemplates.Length);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize default notification templates");
            }
        }

        private string ReplaceVariables(string content, Dictionary<string, string> variables)
        {
            if (variables == null) return content;

            foreach (var variable in variables)
            {
                content = content.Replace($"{{{variable.Key}}}", variable.Value);
            }

            return content;
        }
    }
}