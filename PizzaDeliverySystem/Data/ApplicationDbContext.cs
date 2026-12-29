using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PizzaDeliverySystem.Entities;

namespace PizzaDeliverySystem.Data;

// Entity Framework is only used to create the tables (see the Migrations folder).
// All reading and writing is done with SQL queries in the Repositories folder.
// Inheritance: the user and role tables come from IdentityDbContext.
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Pizza> Pizzas { get; set; }
    public DbSet<Topping> Toppings { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<OrderItemTopping> OrderItemToppings { get; set; }
    public DbSet<Payment> Payments { get; set; }

    // Polymorphism: this replaces the parent's version of OnModelCreating.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // External logins, tokens and claims are not used, so they get no tables.
        builder.Ignore<IdentityUserLogin<string>>();
        builder.Ignore<IdentityUserToken<string>>();
        builder.Ignore<IdentityUserClaim<string>>();
        builder.Ignore<IdentityRoleClaim<string>>();

        // How the tables are linked to each other.
        builder.Entity<OrderItemTopping>()
            .HasKey("OrderItemId", "ToppingId");

        builder.Entity<OrderItemTopping>()
            .HasOne<OrderItem>("OrderItem")
            .WithMany("OrderItemToppings")
            .HasForeignKey("OrderItemId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItemTopping>()
            .HasOne<Topping>("Topping")
            .WithMany("OrderItemToppings")
            .HasForeignKey("ToppingId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Address>()
            .HasOne<ApplicationUser>("User")
            .WithMany("Addresses")
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Order>()
            .HasOne<ApplicationUser>("User")
            .WithMany("Orders")
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne<Address>("Address")
            .WithMany("Orders")
            .HasForeignKey("AddressId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Order>()
            .HasOne<Payment>("Payment")
            .WithOne("Order")
            .HasForeignKey<Payment>("OrderId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItem>()
            .HasOne<Order>("Order")
            .WithMany("OrderItems")
            .HasForeignKey("OrderId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<OrderItem>()
            .HasOne<Pizza>("Pizza")
            .WithMany("OrderItems")
            .HasForeignKey("PizzaId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Pizza>()
            .HasOne<Category>("Category")
            .WithMany("Pizzas")
            .HasForeignKey("CategoryId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
