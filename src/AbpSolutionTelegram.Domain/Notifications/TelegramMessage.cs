using System.Text.Json.Serialization;

namespace AbpSolutionTelegram.Notifications
{
    public class TelegramMessage
    {
        // 群組/頻道 ID (通常是負數)
        [JsonPropertyName("chat_id")]
        public long ChatId { get; set; }

        // 訊息內容
        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        // 設定格式，這裡使用 MarkdownV2
        [JsonPropertyName("parse_mode")]
        public string ParseMode { get; set; } = "MarkdownV2";
    }
}