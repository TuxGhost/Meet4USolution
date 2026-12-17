using DIT.MVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
#if NET11_0_OR_GREATER
using dit.database.net.Entitities;
#endif

namespace DIT.MVC.Areas.Identity.Models
{
    public class IdentityUserModel
    {
#if NET8_0 || NET10_0
        public DITUser User { get; set; } = null!;
#endif
#if NET11_0_OR_GREATER
        public User User { get; set; } = null!;        
#endif
        public List<string> UserRoles { get; set; } = new List<string> { };
        public List<IdentityRole> AvailableRoles { get; set; } = null!;
    }
}
