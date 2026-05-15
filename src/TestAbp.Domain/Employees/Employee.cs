using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;

namespace TestAbp.Employees;

public class Employee : FullAuditedAggregateRoot<Guid>
{
    [StringLength(200)] public required string Name { get; set; }
    [StringLength(200)] public string? Address { get; set; }
}
