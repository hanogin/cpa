using System;
using System.Collections.Generic;

namespace API.Dal.Entities;

public partial class AppClientBank
{
    public int ClientBankId { get; set; }

    public int ClientId { get; set; }

    public string Name { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Link { get; set; }

    public string? UserNameEncrypt { get; set; }

    public string? PasswordSalt { get; set; }

    public virtual AppClient Client { get; set; } = null!;
}
