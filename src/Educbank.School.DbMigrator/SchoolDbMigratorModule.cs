using Educbank.School.MongoDB;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Educbank.School.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(SchoolMongoDbModule),
    typeof(SchoolApplicationContractsModule)
)]
public class SchoolDbMigratorModule : AbpModule
{
}
