using TestAbp.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace TestAbp.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(TestAbpEntityFrameworkCoreModule),
    typeof(TestAbpApplicationContractsModule)
)]
public class TestAbpDbMigratorModule : AbpModule
{
}
