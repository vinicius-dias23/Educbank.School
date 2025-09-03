using Volo.Abp.Modularity;

namespace Educbank.School;

public abstract class SchoolApplicationTestBase<TStartupModule> : SchoolTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
