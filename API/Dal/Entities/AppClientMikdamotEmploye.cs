using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientMikdamotEmploye
{
    public int ClientMikdamotEmployeId { get; set; }

    public int ClientId { get; set; }

    public string EmployeName { get; set; } = null!;

    public int Amount { get; set; }

    public int PayDateDay { get; set; }

    public virtual AppClient Client { get; set; } = null!;
}
