using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.ExceptionHandling;

namespace AbpSolutionTelegram.Notifications
{
    /// <summary>
    /// 訂閱全域例外並發送 Telegram 通知
    /// </summary>
    public class TelegramExceptionSubscriber : IExceptionSubscriber, ITransientDependency
    {
        private readonly INotifier notifier;
        private readonly ILogger<TelegramExceptionSubscriber> logger;
        private readonly IHostEnvironment env;

        public TelegramExceptionSubscriber(
            INotifier notifier,
            ILogger<TelegramExceptionSubscriber> logger,
            IHostEnvironment env)
        {
            this.notifier = notifier;
            this.logger = logger;
            this.env = env;
        }

        public async Task HandleAsync(ExceptionNotificationContext context)
        {
            var message = BuildExceptionMessage(context.Exception);

            try
            {
                await notifier.SendAsync(message, ChatGroupId.System);
            }
            catch (Exception ex)
            {
                // 避免發送通知失敗影響主要例外處理流程
                logger.LogError(ex, "發送例外通知到 Telegram 時發生錯誤");
            }

            // 只處理未被處理的嚴重錯誤
            // 避免對已知的業務例外（如 UserFriendlyException）發送通知
            //if (ShouldNotify(context.Exception))
            //{
            //}
        }

        /// <summary>
        /// 判斷是否需要發送通知
        /// </summary>
        private bool ShouldNotify(Exception exception)
        {
            // 不通知開發環境的錯誤（可根據需求調整）
            if (env.IsDevelopment())
            {
                return false;
            }

            // 不通知業務例外（這些通常是預期的錯誤）
            if (exception is Volo.Abp.UserFriendlyException ||
                exception is Volo.Abp.Authorization.AbpAuthorizationException ||
                exception is Volo.Abp.Validation.AbpValidationException)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 建立例外訊息
        /// </summary>
        private string BuildExceptionMessage(Exception exception)
        {
            var assembly = Assembly.GetEntryAssembly();
            var version = assembly?
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
                .InformationalVersion ?? "Unknown";

            var sb = new StringBuilder();

            // 訊息標頭
            sb.AppendLine("🚨 服務例外通知 🚨");
            sb.AppendLine("══════════════════════════════");
            sb.AppendLine();

            // 專案及環境資訊
            sb.AppendLine($"**服務名稱**: {assembly?.GetName().Name ?? "Unknown"}");
            sb.AppendLine($"**環境**: {env.EnvironmentName}");
            sb.AppendLine($"**版本**: {version}");
            sb.AppendLine($"**時間**: {DateTime.Now:yyyy/MM/dd HH:mm:ss}");
            sb.AppendLine();

            // 例外資訊
            sb.AppendLine($"**例外類型**: {exception.GetType().Name}");
            sb.AppendLine($"**例外訊息**: {exception.Message}");

            // 堆疊追蹤（限制長度避免訊息過長）
            if (!string.IsNullOrEmpty(exception.StackTrace))
            {
                var stackTrace = exception.StackTrace;
                if (stackTrace.Length > 1000)
                {
                    stackTrace = stackTrace.Substring(0, 1000) + "...";
                }
                sb.AppendLine();
                sb.AppendLine("**堆疊追蹤**:");
                sb.AppendLine($"```\n{stackTrace}\n```");
            }

            // 內部例外
            if (exception.InnerException != null)
            {
                sb.AppendLine();
                sb.AppendLine($"**內部例外**: {exception.InnerException.Message}");
            }

            return sb.ToString();
        }
    }
}
