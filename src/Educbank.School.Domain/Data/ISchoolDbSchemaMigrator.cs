using System.Threading.Tasks;

namespace Educbank.School.Data;

public interface ISchoolDbSchemaMigrator
{
    Task MigrateAsync();
}
