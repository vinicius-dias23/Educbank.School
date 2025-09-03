using Volo.Abp.Modularity;

namespace Educbank.School;

[DependsOn(
    typeof(SchoolApplicationModule),
    typeof(SchoolDomainTestModule)
)]
public class SchoolApplicationTestModule : AbpModule
{

}
