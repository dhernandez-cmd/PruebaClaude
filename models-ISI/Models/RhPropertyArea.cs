using System;
using System.Collections.Generic;

namespace models_ISI.Models;

public partial class RhPropertyArea
{
    public string PaProId { get; set; } = null!;

    public string PaAreId { get; set; } = null!;

    public virtual RhProperty PaPro { get; set; } = null!;
}
