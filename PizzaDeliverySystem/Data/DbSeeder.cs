using PizzaDeliverySystem.Entities;
using PizzaDeliverySystem.Interfaces;

namespace PizzaDeliverySystem.Data;

// Adds the starting data the first time the application runs.
public class DbSeeder
{
    // Abstraction: the seeder only sees interfaces, never SQL.
    private readonly IUserRepository _users;
    private readonly IPasswordService _passwords;
    private readonly ICategoryRepository _categories;
    private readonly IToppingRepository _toppings;
    private readonly IPizzaRepository _pizzas;

    public DbSeeder(IUserRepository users, IPasswordService passwords, ICategoryRepository categories,
        IToppingRepository toppings, IPizzaRepository pizzas)
    {
        _users = users;
        _passwords = passwords;
        _categories = categories;
        _toppings = toppings;
        _pizzas = pizzas;
    }

    public void Seed()
    {
        _users.AddRoleIfMissing(AppRoles.Admin);
        _users.AddRoleIfMissing(AppRoles.Customer);

        AddAdmin("Osama Farooqi", "osamafarooqi195@gmail.com");
        AddAdmin("Hrithick Dumasia", "hdumasia69@gmail.com");

        SeedMenu();
    }

    private void AddAdmin(string fullName, string email)
    {
        // Skip admins that already exist.
        if (_users.Exists(email))
        {
            return;
        }

        var user = new ApplicationUser();
        user.FullName = fullName;
        user.Email = email;
        _passwords.SetPassword(user, "Test@123");
        _users.Add(user, AppRoles.Admin);
    }

    private void SeedMenu()
    {
        if (_categories.GetAll().Count > 0)
        {
            return;
        }

        int classics = AddCategory("Classics", "Timeless favourites");
        int specialty = AddCategory("Specialty", "Chef special pizzas");
        int chicken = AddCategory("Chicken", "Loaded chicken pizzas");
        int veggie = AddCategory("Veggie", "Fresh vegetarian options");

        AddTopping("Extra Cheese", 150);
        AddTopping("Mushrooms", 100);
        AddTopping("Olives", 120);
        AddTopping("Jalapeños", 80);
        AddTopping("Chicken Tikka", 200);
        AddTopping("Pepperoni", 180);
        AddTopping("Onion", 60);
        AddTopping("Capsicum", 70);

        AddPizza("Margherita", "Classic tomato sauce, mozzarella and fresh basil.", 899, classics, "margherita");
        AddPizza("Pepperoni Feast", "Loaded with pepperoni and melted cheese.", 1299, classics, "pepperoni-feast");
        AddPizza("BBQ Chicken", "Smoky BBQ sauce with grilled chicken and onions.", 1499, chicken, "bbq-chicken");
        AddPizza("Chicken Tikka", "Spicy tikka chicken with capsicum and onions.", 1599, chicken, "chicken-tikka");
        AddPizza("Fajita Supreme", "Fajita-style chicken with peppers and cheese.", 1699, specialty, "fajita-supreme");
        AddPizza("Veggie Delight", "Mushrooms, olives, capsicum, onion and tomato.", 1199, veggie, "veggie-delight");
        AddPizza("Cheese Burst", "Extra cheesy crust with mozzarella overload.", 1399, specialty, "cheese-burst");
        AddPizza("Four Seasons", "Four toppings in one pizza — perfect to share.", 1799, specialty, "four-seasons");
    }

    private int AddCategory(string name, string description)
    {
        var category = new Category();
        category.Name = name;
        category.Description = description;
        return _categories.Add(category);
    }

    private void AddTopping(string name, decimal price)
    {
        var topping = new Topping();
        topping.Name = name;
        topping.ExtraPrice = price;
        _toppings.Add(topping);
    }

    private void AddPizza(string name, string description, decimal price, int categoryId, string picture)
    {
        var pizza = new Pizza();
        pizza.Name = name;
        pizza.Description = description;
        pizza.Price = price;
        pizza.CategoryId = categoryId;
        pizza.ImageUrl = "/images/pizzas/" + picture + ".jpg";
        _pizzas.Add(pizza);
    }
}
