using System.Threading.Tasks;

namespace AbpSolutionTelegram.Data;

public interface IAbpSolutionTelegramDbSchemaMigrator
{
    Task MigrateAsync();
}
