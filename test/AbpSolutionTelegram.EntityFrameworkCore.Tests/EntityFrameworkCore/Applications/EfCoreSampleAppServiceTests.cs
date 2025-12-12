using AbpSolutionTelegram.Samples;
using Xunit;

namespace AbpSolutionTelegram.EntityFrameworkCore.Applications;

[Collection(AbpSolutionTelegramTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<AbpSolutionTelegramEntityFrameworkCoreTestModule>
{

}
