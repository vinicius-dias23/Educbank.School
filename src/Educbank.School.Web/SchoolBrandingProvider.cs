using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using Educbank.School.Localization;

namespace Educbank.School.Web;

[Dependency(ReplaceServices = true)]
public class SchoolBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<SchoolResource> _localizer;

    public SchoolBrandingProvider(IStringLocalizer<SchoolResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
