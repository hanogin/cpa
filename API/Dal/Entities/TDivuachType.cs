using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class TDivuachType
{
    public int DivuachTypeId { get; set; }

    public string DivuachTypeDesc { get; set; } = null!;

    public virtual ICollection<AppClient> AppClientDivuahMaamReportTypes { get; set; } = new List<AppClient>();

    public virtual ICollection<AppClient> AppClientDivuahMikdamotTypes { get; set; } = new List<AppClient>();

    public virtual ICollection<AppClient> AppClientDivuahNikuimBituachLeumiTypes { get; set; } = new List<AppClient>();

    public virtual ICollection<AppClient> AppClientDivuahNikuimMasAchnasaTypes { get; set; } = new List<AppClient>();
}
