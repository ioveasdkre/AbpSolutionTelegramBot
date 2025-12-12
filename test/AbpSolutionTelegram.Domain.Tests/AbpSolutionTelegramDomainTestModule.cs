using Volo.Abp.Modularity;

namespace AbpSolutionTelegram;

[DependsOn(
    typeof(AbpSolutionTelegramDomainModule),
    typeof(AbpSolutionTelegramTestBaseModule)
)]
public class AbpSolutionTelegramDomainTestModule : AbpModule
{

}
