using System;
using System.Collections.Generic;

namespace models_ISI.Models;

public partial class RhArea
{
    public string AreKey { get; set; } = null!;

    public string? AreArea { get; set; }

    public string? AreNote { get; set; }

    public string? AreText1 { get; set; }

    public string? AreText2 { get; set; }

    public int? AreNumber1 { get; set; }

    public int? AreNumber2 { get; set; }

    public DateTime? AreDate1 { get; set; }

    public DateTime? AreDate2 { get; set; }

    public bool? AreBit1 { get; set; }

    public bool? AreBit2 { get; set; }

    public bool? AreEnable { get; set; }

    public virtual ICollection<RhPersKey> RhPersKeys { get; set; } = new List<RhPersKey>();
}
