using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using PizzaDeliverySystem.Data;
using PizzaDeliverySystem.Interfaces;
using PizzaDeliverySystem.Repositories;
using PizzaDeliverySystem.Services;

namespace PizzaDeliverySystem;

// The setup steps used by Program.cs, one small method each.
public static class AppSetup
{
    // Abstraction: ask for the interface, and the app hands over the matching class.
    public static void AddOurClasses(IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IToppingRepository, ToppingRepository>();
        services.AddScoped<IPizzaRepository, PizzaRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<DbSeeder>();
    }

    public static void SetUpSession(SessionOptions options)
    {
        options.IdleTimeout = TimeSpan.FromHours(2);
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    }

    public static void SetUpLoginCookie(CookieAuthenticationOptions options)
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
    }

    // Create or update the tables, then add the starting data.
    public static void PrepareDatabase(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
        scope.ServiceProvider.GetRequiredService<DbSeeder>().Seed();
    }

    // Serves pictures uploaded by the admin, including the less common image types.
    public static StaticFileOptions PictureOptions()
    {
        var contentTypes = new FileExtensionContentTypeProvider();
        contentTypes.Mappings[".jfif"] = "image/jpeg";
        contentTypes.Mappings[".apng"] = "image/apng";
        contentTypes.Mappings[".avif"] = "image/avif";
        contentTypes.Mappings[".heic"] = "image/heic";
        contentTypes.Mappings[".heif"] = "image/heif";

        var options = new StaticFileOptions();
        options.ContentTypeProvider = contentTypes;
        options.OnPrepareResponse = BlockScripts;
        return options;
    }

    // An SVG file can contain script, so scripts are switched off for these files.
    private static void BlockScripts(StaticFileResponseContext file)
    {
        file.Context.Response.Headers["Content-Security-Policy"] = "script-src 'none'";
    }
}
