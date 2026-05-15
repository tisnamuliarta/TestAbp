using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace TestAbp.Pages;

[Collection(TestAbpTestConsts.CollectionDefinitionName)]
public class Index_Tests : TestAbpWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
