using System;
using System.Collections.Generic;

namespace models_ISI.Models;

public partial class RhPosition
{
    public string PosKey { get; set; } = null!;

    public string? PosName { get; set; }

    public string? PosDescription { get; set; }

    public decimal? PosBudget { get; set; }

    public string? PosStatus { get; set; }

    public string? PosJobDesc { get; set; }

    public string? PosText1 { get; set; }

    public string? PosText2 { get; set; }

    public int? PosNumber1 { get; set; }

    public int? PosNumber2 { get; set; }

    public bool? PosBit1 { get; set; }

    public bool? PosBit2 { get; set; }

    public DateTime? PosDate1 { get; set; }

    public DateTime? PosDate2 { get; set; }

    public double? PosDailySalary { get; set; }

    public double? PosDailySalary2 { get; set; }

    public string? PosText3 { get; set; }

    public string? PosText4 { get; set; }

    public string? PosText5 { get; set; }

    public int? PosRisk { get; set; }

    public bool? PosEnable { get; set; }

    public virtual ICollection<RhPersKey> RhPersKeys { get; set; } = new List<RhPersKey>();

    public virtual ICollection<RhDept> DeptKeys { get; set; } = new List<RhDept>();
}
