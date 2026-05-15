using TestAbp.Localization;
using Volo.Abp.AspNetCore.Mvc.UI.RazorPages;

namespace TestAbp.Web.Pages;

public abstract class TestAbpPageModel : AbpPageModel
{
    protected TestAbpPageModel()
    {
        LocalizationResourceType = typeof(TestAbpResource);
    }
}
