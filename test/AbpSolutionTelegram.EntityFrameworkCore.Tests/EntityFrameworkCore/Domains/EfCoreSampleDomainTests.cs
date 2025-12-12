using AbpSolutionTelegram.Samples;
using Xunit;

namespace AbpSolutionTelegram.EntityFrameworkCore.Domains;

[Collection(AbpSolutionTelegramTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<AbpSolutionTelegramEntityFrameworkCoreTestModule>
{

}
