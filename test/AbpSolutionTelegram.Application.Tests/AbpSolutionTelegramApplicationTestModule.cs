using Volo.Abp.Modularity;

namespace AbpSolutionTelegram;

[DependsOn(
    typeof(AbpSolutionTelegramApplicationModule),
    typeof(AbpSolutionTelegramDomainTestModule)
)]
public class AbpSolutionTelegramApplicationTestModule : AbpModule
{

}
