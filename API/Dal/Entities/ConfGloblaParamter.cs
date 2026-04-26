using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class ConfGloblaParamter
{
    public int GlobalParameterId { get; set; }

    public string GlobalParameter { get; set; } = null!;

    public string GlobalParameterValue { get; set; } = null!;

    public string GlobalParameterDescr { get; set; } = null!;

    public DateTime? UpdateDate { get; set; }
}
