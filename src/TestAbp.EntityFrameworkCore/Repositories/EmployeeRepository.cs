using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TestAbp.Employees;
using TestAbp.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace TestAbp.Repositories;

public class EmployeeRepository : EfCoreRepository<TestAbpDbContext, Employee, Guid>, IEmployeeRepository
{
    public EmployeeRepository(IDbContextProvider<TestAbpDbContext> dbContextProvider) : base(dbContextProvider)
    {
    }

    public async Task<Employee?> FindByNameAsync(string name, Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var baseQuery = await GetQueryableAsync();
        return await baseQuery
            .Where(x => x.Name == name && (excludeId == null || x.Id != excludeId))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
