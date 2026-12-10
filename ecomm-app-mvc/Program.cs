using ecomm_app.dal_layer.interfaces;
using ecomm_app.dal_layer.repository;
using ecomm_app.dal_layer;
using Microsoft.EntityFrameworkCore;
using ecomm_app.dal_layer.UnitOfWork;
using ecomm_app_mvc.Services.Interfaces;
using ecomm_app_mvc.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

//Authentication using cookies configuration
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

//Register the DBContext with the connection string from appsettings.json
builder.Services.AddDbContext<DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Register repositories.
builder.Services.AddScoped<IUserRepository, UserRepository>();

//Register UnitOfWork.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//Register services.
builder.Services.AddScoped<IAuthService, AuthService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
