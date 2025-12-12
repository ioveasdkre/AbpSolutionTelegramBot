using System.Collections.Generic;
using System.Linq;

namespace AbpSolutionTelegram.Notifications
{
    /// <summary>
    /// Telegram 設定選項
    /// </summary>
    public class TelegramOptions
    {
        /// <summary>
        /// Telegram 機器人 Token
        /// </summary>
        public string BotToken { get; set; } = string.Empty;

        /// <summary>
        /// 是否啟用 Telegram 通知
        /// </summary>
        public bool Enable { get; set; }

        /// <summary>
        /// 聊天群組列表
        /// </summary>
        public List<ChatGroup> ChatGroups { get; set; } = new();

        /// <summary>
        /// 根據群組 ID 取得 ChatId
        /// </summary>
        public long? GetChatId(ChatGroupId groupId)
        {
            return ChatGroups?.FirstOrDefault(x => x.Id == groupId && x.Enable)?.ChatId;
        }
    }

    /// <summary>
    /// 聊天群組
    /// </summary>
    public class ChatGroup
    {
        /// <summary>
        /// 群組識別碼
        /// </summary>
        public ChatGroupId Id { get; set; }

        /// <summary>
        /// 群組名稱
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Telegram 聊天 ID
        /// </summary>
        public long ChatId { get; set; }

        /// <summary>
        /// 是否啟用此群組
        /// </summary>
        public bool Enable { get; set; }
    }

    /// <summary>
    /// Telegram 群組識別碼
    /// </summary>
    public enum ChatGroupId
    {
        /// <summary>
        /// 系統警告訊息群組
        /// </summary>
        System = 0,

        /// <summary>
        /// 一般通知群組
        /// </summary>
        General = 1
    }
}