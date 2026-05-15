using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using TestAbp.Employees.Dtos;
using TestAbp.Permissions;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace TestAbp.Employees;

[Authorize(TestAbpPermissions.PolicyEmployee.Default)]
public class EmployeeAppService : TestAbpAppService, IEmployeeAppService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeAppService(IEmployeeRepository repository)
    {
        _repository = repository;
    }

    [Authorize(TestAbpPermissions.PolicyEmployee.View)]
    public async Task<EmployeeDto> GetAsync(Guid id)
    {
        var entity = await _repository.GetAsync(id);
        return ObjectMapper.Map<Employee, EmployeeDto>(entity);
    }

    [Authorize(TestAbpPermissions.PolicyEmployee.View)]
    public async Task<PagedResultDto<EmployeeDto>> GetListAsync(PagedAndSortedResultRequestDto input)
    {
        var queryable = await _repository.GetQueryableAsync();
        var query = queryable
            .OrderBy(input.Sorting.IsNullOrWhiteSpace() ? "Name" : input.Sorting)
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var data = await AsyncExecuter.ToListAsync(query);
        var totalCount = await AsyncExecuter.CountAsync(queryable);

        return new PagedResultDto<EmployeeDto>(
            totalCount,
            ObjectMapper.Map<List<Employee>, List<EmployeeDto>>(data)
        );
    }


    [Authorize(TestAbpPermissions.PolicyEmployee.Create)]
    public async Task<EmployeeDto> CreateAsync(CreateUpdateEmployeeDto input)
    {
        if (await _repository.FindByNameAsync(input.Name) != null)
            throw new UserFriendlyException(L["Employee:DuplicateName", input.Name]);


        var entity = ObjectMapper.Map<CreateUpdateEmployeeDto, Employee>(input);
        entity = await _repository.InsertAsync(entity);
        return ObjectMapper.Map<Employee, EmployeeDto>(entity);
    }

    [Authorize(TestAbpPermissions.PolicyEmployee.Edit)]
    public async Task<EmployeeDto> UpdateAsync(Guid id, CreateUpdateEmployeeDto input)
    {
        if (await _repository.FindByNameAsync(input.Name, excludeId: id) != null)
            throw new UserFriendlyException(L["Employee:DuplicateName", input.Name]);

        var entity = await _repository.GetAsync(id);
        ObjectMapper.Map(input, entity);
        entity = await _repository.UpdateAsync(entity);
        return ObjectMapper.Map<Employee, EmployeeDto>(entity);
    }

    [Authorize(TestAbpPermissions.PolicyEmployee.Delete)]
    public async Task DeleteAsync(Guid id)
    {
        var entity = await _repository.GetAsync(id);
        await _repository.HardDeleteAsync(entity);
    }
}
