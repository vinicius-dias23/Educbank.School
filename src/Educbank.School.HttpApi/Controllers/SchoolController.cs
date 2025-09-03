using Educbank.School.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Educbank.School.Controllers;

public abstract class SchoolController : AbpControllerBase
{
    protected SchoolController()
    {
        LocalizationResource = typeof(SchoolResource);
    }
}
