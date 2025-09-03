using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace Educbank.School.Pages;

[Collection(SchoolTestConsts.CollectionDefinitionName)]
public class Index_Tests : SchoolWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
