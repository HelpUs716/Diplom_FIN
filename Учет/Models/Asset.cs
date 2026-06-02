using System;
using System.Collections.Generic;

namespace Учет.Models;

public partial class Asset
{
    public int Id { get; set; }

    public string ShortName { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string InventoryNumber { get; set; } = null!;

    public DateTime CommissioningDate { get; set; }

    public DateTime PlannedWriteOffDate { get; set; }

    public int Status { get; set; }

    public int RepairCount { get; set; }

    public int DepartmentId { get; set; }

    public string? AssetTypeName { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual ICollection<Repair> Repairs { get; set; } = new List<Repair>();
}
