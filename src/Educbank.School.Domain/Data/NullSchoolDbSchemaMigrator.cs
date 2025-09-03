using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Educbank.School.Data;

/* This is used if database provider does't define
 * ISchoolDbSchemaMigrator implementation.
 */
public class NullSchoolDbSchemaMigrator : ISchoolDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
