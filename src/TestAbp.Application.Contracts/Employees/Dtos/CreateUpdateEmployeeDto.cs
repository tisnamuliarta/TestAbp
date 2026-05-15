using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace TestAbp.Employees.Dtos;

public class CreateUpdateEmployeeDto : EntityDto<Guid>, IHasConcurrencyStamp
{
    public string ConcurrencyStamp { get; set; } = string.Empty;
    [Required] [StringLength(200)] public required string Name { get; set; }
    [StringLength(200)] public string? Address { get; set; }
}
