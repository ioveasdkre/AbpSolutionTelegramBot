using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace AbpSolutionTelegram.Notifications
{
    /// <summary>
    /// 發送訊息的介面
    /// </summary>
    public interface INotifier : ITransientDependency
    {
        /// <summary>
        /// 發送訊息到群組
        /// </summary>
        /// <param name="message">訊息</param>
        /// <param name="group">群組</param>
        /// <returns></returns>
        Task SendAsync(string message, ChatGroupId group = ChatGroupId.System);
    }
}
