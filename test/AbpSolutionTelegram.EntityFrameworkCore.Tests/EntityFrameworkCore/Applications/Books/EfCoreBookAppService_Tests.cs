using AbpSolutionTelegram.Books;
using Xunit;

namespace AbpSolutionTelegram.EntityFrameworkCore.Applications.Books;

[Collection(AbpSolutionTelegramTestConsts.CollectionDefinitionName)]
public class EfCoreBookAppService_Tests : BookAppService_Tests<AbpSolutionTelegramEntityFrameworkCoreTestModule>
{

}