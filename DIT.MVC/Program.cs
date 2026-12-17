using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DIT.MVC.Data;
using DIT.MVC.Areas.Identity.Data;
using dit.database.net;
using dit.services;
using Microsoft.AspNetCore.Identity.UI.Services;
using DIT.MVC.Services;
using dit.database.net.Entitities;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", false, true)
    .AddJsonFile("appsettings.Development.json", true, true)
#if NET8_0
    .AddJsonFile($"appsettings.Development.net8.json",true,true);
#endif
#if NET10_0
    .AddJsonFile($"appsettings.Development.net10.json",true,true);
#endif
#if NET11_0
    .AddJsonFile($"appsettings.Development.net11.json", true, true);
#endif



var connectionString = builder.Configuration.GetConnectionString("ApplicationDbContextConnection") ?? null; // throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");
var emailEnabledString = builder.Configuration.GetValue<string>("emailenabled") ?? null; // throw new InvalidOperationException("EmailEnabled setting not found.");
var connectionStringDIT = builder.Configuration.GetConnectionString("DITConnection") ?? null; // throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");
builder.Services.AddLogging(logger => {
    logger.AddConsole();
});
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
if(emailEnabledString != null && emailEnabledString == "true")
    builder.Services.AddTransient<IEmailSender, EmailSenderService>();
if (connectionString != null)
{
#if NET8_0 || NET10_0
    if (!connectionString.Contains("Source")) { 
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySQL(connectionString));
    }
    else
    {
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString, o=>
            {
                o.MigrationsAssembly("dit.db.sq.migration");
            }));
#if NET10_0_OR_GREATER
        builder.Services.AddDbContext<AppDbContext<User>>(o =>
        {
            o.UseSqlite(connectionString, o =>
            {
                o.MigrationsAssembly("dit.db.sq.migration");
            });
        });
#endif
    }
#else
    //Console.WriteLine("Current migration not supported");
    builder.Services.AddDbContext<AppDbContext<User>>(options =>
    {
        options.UseSqlite(connectionString, o =>
        {
            o.MigrationsAssembly("dit.db.sq.migration");
        });
    });
#endif
}
if(connectionStringDIT != null)
{
#if NET8_0 || NET10_0
    if (!connectionStringDIT.Contains("Source"))
    {
        builder.Services.AddDbContext<dit.database.net.DitDbContext>(options =>
            options.UseMySQL(connectionStringDIT));
    }
    else
    {
        builder.Services.AddDbContext<DitDbContext>(options =>
            options.UseSqlite(connectionStringDIT, o =>
            {
                o.MigrationsAssembly("dit.db.sq.migration");
            }));
    }
#endif
#if NET11_0_OR_GREATER
        builder.Services.AddDbContext<DitDbContext>(options =>
            options.UseSqlite(connectionStringDIT, o =>
            {
                o.MigrationsAssembly("dit.db.sq.migration");
            }));
#endif
}
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
#if NET8_0 || NET10_0
builder.Services.AddTransient<IClubService, Club>();
#endif
#if NET11_0_OR_GREATER
builder.Services.AddTransient<IClubService, Club>();
#endif
builder.Services.AddRazorComponents();

#if NET8_0 || NET10_0
builder.Services.AddDefaultIdentity<DITUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
#endif
#if NET11_0_OR_GREATER
builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole<uint>>()        
    .AddEntityFrameworkStores<AppDbContext<User>>();
    //.AddDefaultTokenProviders();
#endif

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{    
    app.UseExceptionHandler(new ExceptionHandlerOptions
    {
        ExceptionHandlingPath = "/Error/Index",         
    });
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseMigrationsEndPoint();
//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();;

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

#if NET8_0 || NET10_0
app.MapRazorPages();
#endif
#if NET11_0_OR_GREATER
app.MapRazorPages();
#endif
//app.MapRazorComponents().AddInteractiveServerRenderMode();

using (var scope = app.Services.CreateScope())
{
#if NET8_0 || NET10_0
        if (connectionString!= null && connectionString.Contains("Source"))
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            //db.Database.Migrate();
#if NET10_0_OR_GREATER
            var appDb = scope.ServiceProvider.GetRequiredService<AppDbContext<User>>();
            foreach (var m in appDb.Database.GetPendingMigrations())
                Console.WriteLine(m);
            appDb.Database.Migrate();
#endif
        }        
        if (connectionStringDIT != null && connectionStringDIT.Contains("Source"))
        {
            var ditDb = scope.ServiceProvider.GetRequiredService<DitDbContext>();
            foreach (var m in ditDb.Database.GetPendingMigrations())
                Console.WriteLine(m);
            ditDb.Database.Migrate();
        }
#endif
}
app.Run();
