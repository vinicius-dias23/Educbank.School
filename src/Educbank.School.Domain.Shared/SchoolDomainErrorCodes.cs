using Educbank.School.Localization;
using Microsoft.Extensions.Localization;

namespace Educbank.School;

public struct SchoolDomainErrorCodes
{
    private readonly IStringLocalizer<SchoolResource> _localizer;
    public const string ClassAlreadyExistsCode = "400";
    public const string ClassAlreadyExists = "Class already exists";
}
