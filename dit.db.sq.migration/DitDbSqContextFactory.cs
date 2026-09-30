using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

using dit.database.net;

namespace dit.db.sq.migration;


public class DitDbSqContextFactory : IDesignTimeDbContextFactory<DitDbContext>
{
    public DitDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DitDbContext>();
        /*optionsBuilder.ConfigureWarnings(warnings =>
        {
            warnings.Ignore(RelationalEventId.PendingModelChangesWarning);
        });*/
        optionsBuilder.UseSqlite("Data Source= ./dit.db;", options =>
        {
            options.MigrationsAssembly("dit.db.sq.migration");
        });
        return new DitDbContext(optionsBuilder.Options);
    }
}
