using Microsoft.Extensions.Localization;
using AbpSolutionTelegram.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace AbpSolutionTelegram;

[Dependency(ReplaceServices = true)]
public class AbpSolutionTelegramBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<AbpSolutionTelegramResource> _localizer;

    public AbpSolutionTelegramBrandingProvider(IStringLocalizer<AbpSolutionTelegramResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
