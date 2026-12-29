# Pizza Delivery System

An online pizza ordering website built with **ASP.NET Core MVC** (.NET 10) and **SQL Server**.
Prices are in PKR and payment is cash on delivery.

## Features

**Visitors**
- See popular pizzas, browse the menu, search and filter by category
- Choose toppings and quantity, then add to the cart
- Register and log in

**Customers**
- Update or clear the cart
- Check out with a saved address or a new one
- See past orders and their status
- Manage delivery addresses (an address used in an order cannot be changed)

**Admins**
- Manage pizzas (with pictures), categories and toppings
- View orders, change their status or delete them
- Marking an order *Delivered* also marks it as paid

**Rules**
- Delivery costs PKR 150 and is free for orders of PKR 3,000 or more
- 5 wrong passwords lock the account for 5 minutes
- Passwords are stored as hashes

## How to run

1. Install the **.NET 10 SDK** and **SQL Server**.
2. Open `appsettings.json` and change the `PizzaProj` connection string to match your SQL Server.
3. In the folder that contains this file, run:

   ```
   dotnet run --project PizzaDeliverySystem
   ```

4. Open <http://localhost:5224>.

The database tables and starting data (roles, admin accounts and menu) are created on the first run.
The admin emails and starting password are in `Data/DbSeeder.cs`.
To make a customer account, use **Sign Up**.

## Folders

Paths below are inside the `PizzaDeliverySystem` folder.

| Folder | What is inside |
|---|---|
| `Controllers` | Handle page requests |
| `Views` | The web pages |
| `ViewModels` | Data used by the forms and pages |
| `Entities` | Classes for the database tables |
| `Interfaces` | What each service and repository can do |
| `Repositories` | All the SQL queries |
| `Services` | Cart, passwords and picture uploads |
| `Models` | Cart and delivery charge |
| `Data` | Database connection, table setup and starting data |
| `Helpers` | Currency format and validation patterns |
| `wwwroot` | CSS, JavaScript and images |

A request goes: **page → controller → repository → database**.

Entity Framework only creates the tables. Reading and writing is done with SQL queries.

## OOP pillars

### Abstraction (hiding how something works)
- `Interfaces/IPizzaRepository.cs`: lists what can be done with pizzas, without any SQL
- `Entities/FoodItem.cs`: an `abstract` class with an `abstract` method, `GetPrice()`

### Encapsulation (keeping data private)
- `Models/Cart/CartItem.cs`: the quantity always stays between 1 and 20, and the cart list only changes through `Add`, `Update` and `Remove`
- `Data/Database.cs`: the connection string is private

### Inheritance (reusing a parent class)
- `BaseEntity` → `FoodItem` → `Pizza` and `Topping`
- `BaseRepository` → all six repositories
- `BaseController` → `AdminController` → the admin controllers

### Polymorphism (same method name, different behaviour)
- **Overriding:** `Entities/Topping.cs` changes `GetPriceLabel()` to add a "+"
- **Interface:** `Models/DeliveryCharge.cs` has two classes whose `GetFee()` returns 150 or 0
- **Overloading:** `Repositories/OrderRepository.cs` has `GetAll()` and `GetAll(userId)`

Search the code for `// Abstraction`, `// Encapsulation`, `// Inheritance` or `// Polymorphism` to find every example.

## Known limitation

*Forgot password* only asks for an email and phone number, then sets a temporary password.
This is fine for a class project. A real website should send a reset link by email instead.
