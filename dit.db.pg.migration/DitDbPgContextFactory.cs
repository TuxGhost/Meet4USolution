using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using dit.database.net;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace dit.db.pg.migration;

public class DitDbPgContextFactory : IDesignTimeDbContextFactory<DitDbContext>
{
    public DitDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DitDbContext>();
        /*optionsBuilder.ConfigureWarnings(warnings =>
        {
            warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
        });*/
        optionsBuilder.UseNpgsql("Host=localhost;Port=5532;Database=ditdb;Username=odoo;Password=odoo", options =>
        {
            options.MigrationsAssembly("dit.db.pg.migration");
        }); 
        return new DitDbContext(optionsBuilder.Options);
    }
}
