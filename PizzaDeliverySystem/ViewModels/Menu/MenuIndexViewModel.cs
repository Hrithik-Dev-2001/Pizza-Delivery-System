using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.ViewModels.Menu;

public class MenuIndexViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Pizza> Pizzas { get; set; } = new();
    public int? SelectedCategoryId { get; set; }
    public string? Search { get; set; }
}

public class PizzaDetailsViewModel
{
    public Pizza Pizza { get; set; } = null!;
    public List<Topping> AvailableToppings { get; set; } = new();
}
