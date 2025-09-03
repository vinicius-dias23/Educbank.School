using Volo.Abp.Modularity;

namespace Educbank.School;

[DependsOn(
    typeof(SchoolDomainModule),
    typeof(SchoolTestBaseModule)
)]
public class SchoolDomainTestModule : AbpModule
{

}
