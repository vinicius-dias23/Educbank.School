using Microsoft.AspNetCore.Builder;
using Educbank.School;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("Educbank.School.Web.csproj"); 
await builder.RunAbpModuleAsync<SchoolWebTestModule>(applicationName: "Educbank.School.Web");

public partial class Program
{
}
