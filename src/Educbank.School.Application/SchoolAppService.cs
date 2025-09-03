using Educbank.School.Localization;
using Volo.Abp.Application.Services;

namespace Educbank.School;

/* Inherit your application services from this class.
 */
public abstract class SchoolAppService : ApplicationService
{
    protected SchoolAppService()
    {
        LocalizationResource = typeof(SchoolResource);
    }
}
