using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;
using Microsoft.Extensions.Localization;
using TestAbp.Localization;

namespace TestAbp.Web;

[Dependency(ReplaceServices = true)]
public class TestAbpBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<TestAbpResource> _localizer;

    public TestAbpBrandingProvider(IStringLocalizer<TestAbpResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
