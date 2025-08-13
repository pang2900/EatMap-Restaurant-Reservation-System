using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Controllers.Base;
using EatMapBackend.Models;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/[controller]")]
    public class ErrorTestController : BaseApiController
    {
        public ErrorTestController(EatMapV2Context context, ILogger<ErrorTestController> logger) 
            : base(context, logger)
        {
        }

        /// <summary>
        /// 測試 ArgumentException 錯誤處理
        /// </summary>
        [HttpGet("argument-error")]
        public IActionResult TestArgumentError()
        {
            throw new ArgumentException("測試參數錯誤");
        }

        /// <summary>
        /// 測試 UnauthorizedAccessException 錯誤處理
        /// </summary>
        [HttpGet("unauthorized-error")]
        public IActionResult TestUnauthorizedError()
        {
            throw new UnauthorizedAccessException("測試未授權存取");
        }

        /// <summary>
        /// 測試 KeyNotFoundException 錯誤處理
        /// </summary>
        [HttpGet("notfound-error")]
        public IActionResult TestNotFoundError()
        {
            throw new KeyNotFoundException("測試找不到資源");
        }

        /// <summary>
        /// 測試一般 Exception 錯誤處理
        /// </summary>
        [HttpGet("general-error")]
        public IActionResult TestGeneralError()
        {
            throw new Exception("測試一般異常");
        }

        /// <summary>
        /// 測試資料庫相關錯誤處理
        /// </summary>
        [HttpGet("database-error")]
        public IActionResult TestDatabaseError()
        {
            throw new InvalidOperationException("測試資料庫操作錯誤");
        }

        /// <summary>
        /// 測試正常回應格式
        /// </summary>
        [HttpGet("success")]
        public IActionResult TestSuccess()
        {
            return SuccessResponse("測試成功回應", new { testData = "這是測試資料" });
        }
    }
}