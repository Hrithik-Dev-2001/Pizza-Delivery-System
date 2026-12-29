using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Services;

public class ImageService : IImageService
{
    // Encapsulation: the upload rules are private to this class.
    private static readonly string[] ImageTypes =
    {
        ".jpg", ".jpeg", ".jfif", ".png", ".apng", ".gif", ".bmp", ".webp",
        ".svg", ".tif", ".tiff", ".ico", ".avif", ".heic", ".heif"
    };
    private const long MaxImageBytes = 5 * 1024 * 1024;

    private readonly IWebHostEnvironment _environment;

    public ImageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public bool IsValid(IFormFile image)
    {
        var type = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (Array.IndexOf(ImageTypes, type) < 0)
        {
            return false;
        }

        if (image.Length > MaxImageBytes)
        {
            return false;
        }

        return !IsPdf(image);
    }

    // Saves the file under wwwroot and returns the address stored in the database.
    public string Save(IFormFile image)
    {
        var folder = Path.Combine(_environment.WebRootPath, "images", "pizzas");
        Directory.CreateDirectory(folder);

        var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(image.FileName).ToLowerInvariant();
        using var stream = File.Create(Path.Combine(folder, fileName));
        image.CopyTo(stream);

        return "/images/pizzas/" + fileName;
    }

    // A PDF renamed to .jpg still starts with "%PDF".
    private static bool IsPdf(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        var start = new byte[4];
        var read = stream.Read(start, 0, start.Length);
        return read == 4 && start[0] == '%' && start[1] == 'P' && start[2] == 'D' && start[3] == 'F';
    }
}
