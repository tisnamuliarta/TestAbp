using Riok.Mapperly.Abstractions;
using TestAbp.Employees.Dtos;
using Volo.Abp.Mapperly;

namespace TestAbp.Employees;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class EmployeeToEmployeeDtoMapper : MapperBase<Employee, EmployeeDto>
{
    public override partial EmployeeDto Map(Employee source);

    public override partial void Map(Employee source, EmployeeDto destination);
}

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class
    CreateUpdateEmployeeDtoToEmployeeMapper : MapperBase<CreateUpdateEmployeeDto, Employee>
{
    [MapperIgnoreTarget(nameof(Employee.Id))]
    [MapperIgnoreTarget(nameof(Employee.IsDeleted))]
    [MapperIgnoreTarget(nameof(Employee.DeleterId))]
    [MapperIgnoreTarget(nameof(Employee.DeletionTime))]
    [MapperIgnoreTarget(nameof(Employee.LastModificationTime))]
    [MapperIgnoreTarget(nameof(Employee.LastModifierId))]
    [MapperIgnoreTarget(nameof(Employee.CreationTime))]
    [MapperIgnoreTarget(nameof(Employee.CreatorId))]
    [MapperIgnoreTarget(nameof(Employee.ConcurrencyStamp))]
    [MapperIgnoreTarget(nameof(Employee.ExtraProperties))]
    public override partial Employee Map(CreateUpdateEmployeeDto source);

    [MapperIgnoreTarget(nameof(Employee.Id))]
    [MapperIgnoreTarget(nameof(Employee.IsDeleted))]
    [MapperIgnoreTarget(nameof(Employee.DeleterId))]
    [MapperIgnoreTarget(nameof(Employee.DeletionTime))]
    [MapperIgnoreTarget(nameof(Employee.LastModificationTime))]
    [MapperIgnoreTarget(nameof(Employee.LastModifierId))]
    [MapperIgnoreTarget(nameof(Employee.CreationTime))]
    [MapperIgnoreTarget(nameof(Employee.CreatorId))]
    [MapperIgnoreTarget(nameof(Employee.ConcurrencyStamp))]
    [MapperIgnoreTarget(nameof(Employee.ExtraProperties))]
    public override partial void Map(CreateUpdateEmployeeDto source, Employee destination);
}