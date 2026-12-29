using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using PizzaDeliverySystem;
using PizzaDeliverySystem.Data;
using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(AppSetup.SetUpSession);

var connectionString = builder.Configuration.GetConnectionString("PizzaProj")!;
builder.Services.AddSingleton<IDatabase>(new Database(connectionString));
builder.Services.AddSqlServer<ApplicationDbContext>(connectionString);

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(AppSetup.SetUpLoginCookie);

builder.Services.AddSingleton<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();
AppSetup.AddOurClasses(builder.Services);

var app = builder.Build();

try
{
    AppSetup.PrepareDatabase(app);
}
catch (Exception error)
{
    app.Logger.LogError(error, "Database setup failed.");
    app.Run(new StartupError(error).Show);
    app.Run();
    return;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(AppSetup.PictureOptions());
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
