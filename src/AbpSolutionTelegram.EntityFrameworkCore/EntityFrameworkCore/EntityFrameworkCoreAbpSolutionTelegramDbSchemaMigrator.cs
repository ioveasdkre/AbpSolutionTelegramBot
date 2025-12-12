using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AbpSolutionTelegram.Data;
using Volo.Abp.DependencyInjection;

namespace AbpSolutionTelegram.EntityFrameworkCore;

public class EntityFrameworkCoreAbpSolutionTelegramDbSchemaMigrator
    : IAbpSolutionTelegramDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreAbpSolutionTelegramDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the AbpSolutionTelegramDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<AbpSolutionTelegramDbContext>()
            .Database
            .MigrateAsync();
    }
}
