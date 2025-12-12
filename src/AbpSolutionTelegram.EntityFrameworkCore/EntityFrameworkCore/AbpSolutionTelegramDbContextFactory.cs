using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AbpSolutionTelegram.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class AbpSolutionTelegramDbContextFactory : IDesignTimeDbContextFactory<AbpSolutionTelegramDbContext>
{
    public AbpSolutionTelegramDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();
        
        AbpSolutionTelegramEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<AbpSolutionTelegramDbContext>()
            .UseSqlServer(configuration.GetConnectionString("Default"));
        
        return new AbpSolutionTelegramDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../AbpSolutionTelegram.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
