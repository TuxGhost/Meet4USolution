
using System;
using System.Collections.Generic;
#if NET10_0_OR_GREATER
using Microsoft.AspNetCore.Identity;
#endif

namespace dit.database.net.Entitities;

#if NET8_0 
public partial class User
#endif
#if NET10_0_OR_GREATER
public partial class User : IdentityUser<uint>
#endif
{
#if NET8_0 
    public uint Id { get; set; }

    public string Email { get; set; } = null!;
#endif

    public string Name { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Language { get; set; } = null!;

    public bool Status { get; set; }

    public string Activate { get; set; } = null!;

    public int Js { get; set; }

    public string UserId { get; set; } = null!;

    public string PreferedWebsite { get; set; } = null!;

    public bool System { get; set; }

    public bool Super { get; set; }

    public string Avatar { get; set; } = null!;

    public string JmlPassword { get; set; } = null!;

    public string PasswordResetKey { get; set; } = null!;
}
