using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TestAbp.Employees;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace TestAbp.EntityTypeConfigurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    private readonly string? _prefix;
    private readonly string? _schema;

    public EmployeeConfiguration(string? prefix, string? schema)
    {
        _prefix = prefix;
        _schema = schema;
    }

    public void Configure(EntityTypeBuilder<Employee> b)
    {
        b.ToTable($"{_prefix}Employees", _schema);
        b.ConfigureByConvention();

        b.HasIndex(x => x.CreationTime);
        b.HasIndex(x => x.LastModificationTime);
        b.HasIndex(x => x.IsDeleted);
        b.HasIndex(x => x.CreatorId);
        b.HasIndex(x => x.LastModifierId);
        b.HasIndex(x => x.DeleterId);
        b.HasIndex(x => x.ConcurrencyStamp);
    }
}
