using AbpSolutionTelegram.Localization;
using Volo.Abp.Application.Services;

namespace AbpSolutionTelegram;

/* Inherit your application services from this class.
 */
public abstract class AbpSolutionTelegramAppService : ApplicationService
{
    protected AbpSolutionTelegramAppService()
    {
        LocalizationResource = typeof(AbpSolutionTelegramResource);
    }
}
