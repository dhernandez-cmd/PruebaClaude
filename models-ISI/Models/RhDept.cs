using System;
using System.Collections.Generic;

namespace models_ISI.Models;

public partial class RhDept
{
    public string DeptKey { get; set; } = null!;

    public string? DeptName { get; set; }

    public double? DeptSalary { get; set; }

    public double? DeptBgtAmount { get; set; }

    public double? DeptBgtNum { get; set; }

    public string? DeptCostId { get; set; }

    public string? DeptAreaId { get; set; }

    public string? DeptNotes { get; set; }

    public string? DeptText1 { get; set; }

    public string? DeptText2 { get; set; }

    public bool? DeptBit1 { get; set; }

    public bool? DeptBit2 { get; set; }

    public double? DeptNum1 { get; set; }

    public double? DeptNum2 { get; set; }

    public bool? DeptEnable { get; set; }

    public virtual ICollection<RhPersKey> RhPersKeys { get; set; } = new List<RhPersKey>();

    public virtual ICollection<RhPosition> PosKeys { get; set; } = new List<RhPosition>();
}
