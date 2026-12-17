using Microsoft.EntityFrameworkCore;
using dit.database.net.Entitities;
using dit.database.net.Configurations;


#if NET10_0_OR_GREATER
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
#endif

namespace dit.database.net;
#if NET10_0_OR_GREATER

public class AppDbContext<User> : IdentityDbContext<User,IdentityRole<uint>,uint> where User : IdentityUser<uint>
{ 
    public AppDbContext(DbContextOptions<AppDbContext<User>> options)
        : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
        IEntityTypeConfiguration<User>? cfUser;
        //cfUser = new UserSqConfiguration();
        //builder.ApplyConfiguration(cfUser);
    }
}

#endif
