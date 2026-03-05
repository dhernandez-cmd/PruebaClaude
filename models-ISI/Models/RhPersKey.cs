using System;
using System.Collections.Generic;

namespace models_ISI.Models;

public partial class RhPersKey
{
    public int PersonId { get; set; }

    public string? PkeyPayNo { get; set; }

    public string? PkeyPayDb { get; set; }

    public string? PkeyTaNo { get; set; }

    public string? PkeyTaDb { get; set; }

    public string? PkeySecurityNo { get; set; }

    public string? PkeyKey1 { get; set; }

    public string? PkeyKey2 { get; set; }

    public string? PkeyKey3 { get; set; }

    public int? PkeyA1Id { get; set; }

    public int? PkeyB1Id { get; set; }

    public int? PkeyC1Id { get; set; }

    public int? PkeyD1Id { get; set; }

    public int? PkeyE1Id { get; set; }

    public string? PkeyStatus1 { get; set; }

    public string? PkeyStatus2 { get; set; }

    public int? PkeyLocId { get; set; }

    public int? PkeyNatId { get; set; }

    public string? PkeyPosKey { get; set; }

    public string? PkeyDeptKey { get; set; }

    public string? PkeyCocKey { get; set; }

    public string? PkeyProKey { get; set; }

    public string? PkeyAreaKey { get; set; }

    public virtual RhArea? PkeyAreaKeyNavigation { get; set; }

    public virtual RhDept? PkeyDeptKeyNavigation { get; set; }

    public virtual RhPosition? PkeyPosKeyNavigation { get; set; }

    public virtual RhProperty? PkeyProKeyNavigation { get; set; }
}
