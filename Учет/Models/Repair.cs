using System;
using System.Collections.Generic;

namespace Учет.Models;

public partial class Repair
{
    public int Id { get; set; }

    public int AssetId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string Description { get; set; } = null!;

    public virtual Asset Asset { get; set; } = null!;
}
