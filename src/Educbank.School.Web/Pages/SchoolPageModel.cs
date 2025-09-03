using Educbank.School.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace Educbank.School.Web.Pages;

public abstract class SchoolPageModel : AbpPageModel
{
    protected SchoolPageModel()
    {
        LocalizationResourceType = typeof(SchoolResource);
    }
}
