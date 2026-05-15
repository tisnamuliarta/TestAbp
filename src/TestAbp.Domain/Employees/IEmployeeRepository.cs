using System;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace TestAbp.Employees;

public interface IEmployeeRepository : IRepository<Employee, Guid>
{
    Task<Employee?> FindByNameAsync(string accessLevelName, string accessLevelCode, Guid masterAreaId,
        Guid? excludeId = null, CancellationToken cancellationToken = default);
}
