using System.Text.Json.Serialization;

namespace PizzaDeliverySystem.Models.Cart;

public class CartItem
{
    public const int MaxQuantity = 20;

    private int _quantity = 1;

    public int PizzaId { get; set; }
    public string PizzaName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }

    // Encapsulation: the quantity can never leave the allowed range.
    public int Quantity
    {
        get { return _quantity; }
        set { _quantity = Math.Clamp(value, 1, MaxQuantity); }
    }

    public List<CartTopping> Toppings { get; set; } = new List<CartTopping>();

    public decimal LineTotal
    {
        get
        {
            var price = UnitPrice;
            foreach (var topping in Toppings)
            {
                price += topping.ExtraPrice;
            }

            return price * Quantity;
        }
    }

    public string ToppingNames
    {
        get
        {
            var names = new List<string>();
            foreach (var topping in Toppings)
            {
                names.Add(topping.Name);
            }

            return string.Join(", ", names);
        }
    }

    // The same pizza with the same toppings has the same key.
    public string Key
    {
        get
        {
            var ids = new List<int>();
            foreach (var topping in Toppings)
            {
                ids.Add(topping.ToppingId);
            }

            ids.Sort();
            return $"{PizzaId}:{string.Join("-", ids)}";
        }
    }
}

public class CartTopping
{
    public int ToppingId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
}

public class ShoppingCart
{
    private List<CartItem> _items = new List<CartItem>();

    // Encapsulation: the list is private, so it only changes through Add, Update and Remove.
    [JsonInclude]
    public IReadOnlyList<CartItem> Items
    {
        get { return _items; }
        private set { _items = new List<CartItem>(value); }
    }

    public decimal SubTotal
    {
        get
        {
            decimal total = 0;
            foreach (var item in _items)
            {
                total += item.LineTotal;
            }

            return total;
        }
    }

    public int ItemCount
    {
        get
        {
            var count = 0;
            foreach (var item in _items)
            {
                count += item.Quantity;
            }

            return count;
        }
    }

    public void Add(CartItem item)
    {
        var existing = Find(item.Key);
        if (existing == null)
        {
            _items.Add(item);
        }
        else
        {
            existing.Quantity += item.Quantity;
        }
    }

    public bool Update(string key, int quantity)
    {
        var item = Find(key);
        if (item == null)
        {
            return false;
        }

        item.Quantity = quantity;
        return true;
    }

    public void Remove(string key)
    {
        var item = Find(key);
        if (item != null)
        {
            _items.Remove(item);
        }
    }

    private CartItem? Find(string key)
    {
        foreach (var item in _items)
        {
            if (item.Key == key)
            {
                return item;
            }
        }

        return null;
    }
}
