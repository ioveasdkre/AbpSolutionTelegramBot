using Volo.Abp.Modularity;

namespace AbpSolutionTelegram;

/* Inherit from this class for your domain layer tests. */
public abstract class AbpSolutionTelegramDomainTestBase<TStartupModule> : AbpSolutionTelegramTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
