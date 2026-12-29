namespace PizzaDeliverySystem.Interfaces;

// Abstraction: check and save a picture without knowing where files go.
public interface IImageService
{
    bool IsValid(IFormFile image);
    string Save(IFormFile image);
}
