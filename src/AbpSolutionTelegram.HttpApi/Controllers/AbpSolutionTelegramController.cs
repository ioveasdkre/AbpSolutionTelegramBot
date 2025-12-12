using AbpSolutionTelegram.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace AbpSolutionTelegram.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class AbpSolutionTelegramController : AbpControllerBase
{
    protected AbpSolutionTelegramController()
    {
        LocalizationResource = typeof(AbpSolutionTelegramResource);
    }
}
