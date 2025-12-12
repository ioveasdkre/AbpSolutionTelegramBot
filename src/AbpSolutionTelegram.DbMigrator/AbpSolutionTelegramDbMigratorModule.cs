using AbpSolutionTelegram.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace AbpSolutionTelegram.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(AbpSolutionTelegramEntityFrameworkCoreModule),
    typeof(AbpSolutionTelegramApplicationContractsModule)
)]
public class AbpSolutionTelegramDbMigratorModule : AbpModule
{
}
