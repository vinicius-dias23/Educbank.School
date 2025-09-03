using System;
using Volo.Abp.Data;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;

namespace Educbank.School.MongoDB;

[DependsOn(
    typeof(SchoolApplicationTestModule),
    typeof(SchoolMongoDbModule)
)]
public class SchoolMongoDbTestModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpDbConnectionOptions>(options =>
        {
            options.ConnectionStrings.Default = SchoolMongoDbFixture.GetRandomConnectionString();
        });
    }
}
