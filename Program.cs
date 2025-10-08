using Havayar.Data.Identity;
using Havayar.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
ConfigurationManager configuration = builder.Configuration;
var DefaultConnection = configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDBContext>(options => options.UseSqlServer(DefaultConnection));

//Add IOptions
//builder.Services.AddOptions().Configure<AppSetting>(builder.Configuration.GetSection("ConnectionStrings"));

//AspnetUser Modify
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.User.RequireUniqueEmail = false;
    options.SignIn.RequireConfirmedAccount = true;
    options.SignIn.RequireConfirmedPhoneNumber = false;
    options.SignIn.RequireConfirmedEmail = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 0;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;
}).AddEntityFrameworkStores<ApplicationDBContext>()
    .AddDefaultTokenProviders();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events = new CookieAuthenticationEvents
    {
        OnRedirectToLogin = x =>
        {
            x.Response.Redirect("/Account/Login?returnUrl=" + x.Request.Path + "");
            return Task.CompletedTask;
        },
        OnRedirectToLogout = x =>
        {
            x.Response.Redirect("/Account/Logout");
            return Task.CompletedTask;
        },
        OnRedirectToAccessDenied = x =>
        {
            x.Response.Redirect("/Account/AccessDenied");
            return Task.CompletedTask;
        },
    };
    options.ExpireTimeSpan = TimeSpan.FromHours(5);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
});


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();


//Add AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// AddAddTransient
#region 
//builder.Services.AddTransient<IStoreProcedureRepository, StoreProcedureRepository>();
#endregion

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=login}/{id?}");
app.MapRazorPages();
app.Run();

