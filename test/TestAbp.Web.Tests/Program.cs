using Microsoft.AspNetCore.Builder;
using TestAbp;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("TestAbp.Web.csproj"); 
await builder.RunAbpModuleAsync<TestAbpWebTestModule>(applicationName: "TestAbp.Web");

public partial class Program
{
}
