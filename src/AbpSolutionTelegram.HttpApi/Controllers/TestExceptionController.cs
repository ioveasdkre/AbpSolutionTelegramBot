using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AbpSolutionTelegram.Controllers
{
    /// <summary>
    /// 測試 Telegram 例外攔截器
    /// </summary>
    [Route("api/test")]
    [ApiController]
    public class TestExceptionController : AbpSolutionTelegramController
    {
        /// <summary>
        /// 測試 1：拋出一般例外（應該發送 Telegram 通知）
        /// </summary>
        [HttpGet("throw-exception")]
        public IActionResult ThrowException()
        {
            throw new InvalidOperationException("🚨 測試例外：這是一個測試用的 InvalidOperationException，應該會發送到 Telegram！");
        }

        /// <summary>
        /// 測試 2：拋出 NullReferenceException（應該發送 Telegram 通知）
        /// </summary>
        [HttpGet("throw-null-exception")]
        public IActionResult ThrowNullException()
        {
            string? nullString = null;
            return Ok(nullString!.Length); // 故意觸發 NullReferenceException
        }

        /// <summary>
        /// 測試 3：拋出除以零的例外（應該發送 Telegram 通知）
        /// </summary>
        [HttpGet("throw-divide-zero")]
        public IActionResult ThrowDivideByZero()
        {
            int a = 10;
            int b = 0;
            return Ok(a / b); // 故意觸發 DivideByZeroException
        }

        /// <summary>
        /// 測試 4：拋出 ArgumentException（應該發送 Telegram 通知）
        /// </summary>
        [HttpGet("throw-argument-exception")]
        public IActionResult ThrowArgumentException()
        {
            throw new ArgumentException("參數錯誤：這是測試用的 ArgumentException", "testParam");
        }

        /// <summary>
        /// 測試 5：正常 API（不應該發送通知）
        /// </summary>
        [HttpGet("normal")]
        public IActionResult Normal()
        {
            return Ok(new
            {
                success = true,
                message = "這是正常的 API 回應，不會觸發例外",
                timestamp = DateTime.Now
            });
        }

        /// <summary>
        /// 測試說明
        /// </summary>
        [HttpGet("help")]
        public IActionResult Help()
        {
            return Ok(new
            {
                title = "Telegram 例外攔截器測試 API",
                description = "使用以下端點測試 TelegramExceptionSubscriber 是否正常運作",
                testEndpoints = new[]
                {
                    new
                    {
                        url = "/api/test/throw-exception",
                        description = "拋出 InvalidOperationException",
                        expectedResult = "✅ 應該在 Telegram 收到例外通知"
                    },
                    new
                    {
                        url = "/api/test/throw-null-exception",
                        description = "拋出 NullReferenceException",
                        expectedResult = "✅ 應該在 Telegram 收到例外通知"
                    },
                    new
                    {
                        url = "/api/test/throw-divide-zero",
                        description = "拋出 DivideByZeroException",
                        expectedResult = "✅ 應該在 Telegram 收到例外通知"
                    },
                    new
                    {
                        url = "/api/test/throw-argument-exception",
                        description = "拋出 ArgumentException",
                        expectedResult = "✅ 應該在 Telegram 收到例外通知"
                    },
                    new
                    {
                        url = "/api/test/normal",
                        description = "正常的 API 回應",
                        expectedResult = "❌ 不會發送 Telegram 通知"
                    }
                },
                instructions = new[]
                {
                    "1. 確保已設定正確的 Bot Token 在 appsettings.secrets.json",
                    "2. 確保 Bot 已加入目標 Telegram 群組",
                    "3. 如果是開發環境，請暫時註解 TelegramExceptionSubscriber.cs 中的開發環境過濾",
                    "4. 訪問上述測試端點，檢查 Telegram 是否收到通知"
                },
                note = "⚠️ 注意：在開發環境下，例外通知預設是停用的。請在 TelegramExceptionSubscriber.cs 的 ShouldNotify 方法中暫時註解掉開發環境的判斷。"
            });
        }
    }
}
