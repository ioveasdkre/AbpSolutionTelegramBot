using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace AbpSolutionTelegram.Data;

/* This is used if database provider does't define
 * IAbpSolutionTelegramDbSchemaMigrator implementation.
 */
public class NullAbpSolutionTelegramDbSchemaMigrator : IAbpSolutionTelegramDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
