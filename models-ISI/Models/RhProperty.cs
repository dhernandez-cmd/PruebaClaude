using System;
using System.Collections.Generic;

namespace models_ISI.Models;

public partial class RhProperty
{
    public string ProKey { get; set; } = null!;

    public string ProProperty { get; set; } = null!;

    public string? ProAddress { get; set; }

    public string? ProText1 { get; set; }

    public string? ProText2 { get; set; }

    public decimal? ProNumber1 { get; set; }

    public bool? ProBit1 { get; set; }

    public bool? ProBit2 { get; set; }

    public bool? ProEnable { get; set; }

    public virtual ICollection<RhPersKey> RhPersKeys { get; set; } = new List<RhPersKey>();

    public virtual ICollection<RhPropertyArea> RhPropertyAreas { get; set; } = new List<RhPropertyArea>();
}
