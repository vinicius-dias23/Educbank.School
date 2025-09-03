using Volo.Abp.Modularity;

namespace Educbank.School;

/* Inherit from this class for your domain layer tests. */
public abstract class SchoolDomainTestBase<TStartupModule> : SchoolTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
