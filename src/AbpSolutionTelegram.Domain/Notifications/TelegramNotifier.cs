using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace AbpSolutionTelegram.Notifications
{
    /// <summary>
    /// 發送訊息到 telegram 群組
    /// </summary>
    public class TelegramNotifier : INotifier
    {
        private readonly string botToken;
        private readonly List<ChatGroup> chatGroups;
        private readonly TelegramOptions telegramOptions;
        private readonly ILogger<TelegramNotifier> logger;
        private readonly IHttpClientFactory httpClientFactory;
        private const int MaxMessageLength = 4096;

        /// <summary>
        /// 發送訊息到 telegram 群組
        /// </summary>
        /// <param name="options"></param>
        /// <param name="logger"></param>
        /// <param name="httpClientFactory"></param>
        public TelegramNotifier(
            IOptions<TelegramOptions> options,
            ILogger<TelegramNotifier> logger,
            IHttpClientFactory httpClientFactory)
        {
            this.logger = logger;
            this.httpClientFactory = httpClientFactory;

            // 檢查配置是否正確載入
            if (options?.Value == null)
            {
                this.logger.LogWarning("Telegram 設定未正確載入，將使用預設值。請檢查 appsettings.json 中的 Telegram 配置。");
                this.botToken = string.Empty;
                this.chatGroups = new List<ChatGroup>();
                this.telegramOptions = new TelegramOptions { Enable = false };
                return;
            }

            this.botToken = options.Value.BotToken ?? string.Empty;
            this.chatGroups = options.Value.ChatGroups ?? new List<ChatGroup>();
            this.telegramOptions = options.Value;

            if (string.IsNullOrWhiteSpace(this.botToken))
            {
                this.logger.LogWarning("Telegram Bot Token 未設定。請在 appsettings.secrets.json 中設定 BotToken。");
            }
        }

        /// <summary>
        /// 發送訊息到 telegram 群組
        /// </summary>
        /// <param name="text"></param>
        /// <param name="group"></param>
        /// <returns></returns>
        public async Task SendAsync(string text, ChatGroupId group = ChatGroupId.System)
        {
            try
            {
                // 檢查功能是否啟用
                if (!telegramOptions.Enable)
                {
                    logger.LogDebug("Telegram 通知功能未啟用");
                    return;
                }

                var chatGroup = chatGroups.FirstOrDefault(x => x.Id == group && x.Enable);

                if (chatGroup == null)
                {
                    logger.LogWarning("找不到對應的聊天群組或該群組未啟用。GroupId: {GroupId}", group);
                    return;
                }

                // 先跳脫後再檢查長度
                string escapedMessage = EscapeMarkdownV2(text);
                if (escapedMessage.Length > MaxMessageLength)
                {
                    escapedMessage = escapedMessage.Substring(0, MaxMessageLength - 3) + "...";
                    logger.LogWarning("訊息過長，已截斷至 {MaxLength} 字元", MaxMessageLength);
                }

                var httpClient = httpClientFactory.CreateClient();

                var message = new TelegramMessage
                {
                    ChatId = chatGroup.ChatId,
                    Text = escapedMessage
                };

                string jsonPayload = JsonSerializer.Serialize(message);
                using var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");

                string apiUrl = $"https://api.telegram.org/bot{botToken}/sendMessage";

                using var response = await httpClient.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    logger.LogError("發送 Telegram 訊息失敗。狀態碼: {StatusCode}, 詳細資訊: {Response}",
                        response.StatusCode, responseContent);
                }
                else
                {
                    logger.LogDebug("成功發送 Telegram 訊息至群組 {GroupId}", group);
                }
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "發送 Telegram 訊息時發生網路錯誤");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "發送 Telegram 訊息時發生未預期的錯誤");
            }
        }

        // 處理 MarkdownV2 格式的跳脫，防止特殊字元破壞格式
        private static string EscapeMarkdownV2(string text)
        {
            // 必須跳脫的字元集合
            string[] charsToEscape = { "_", "*", "[", "]", "(", ")", "~", "`", ">", "#", "+", "-", "=", "|", "{", "}", ".", "!" };

            // 簡單的替換（更嚴謹的實作需要考慮上下文，但這個版本對純文字通常足夠）
            foreach (var c in charsToEscape)
            {
                text = text.Replace(c, $"\\{c}");
            }
            return text;
        }
    }
}
