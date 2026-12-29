using System.Globalization;

namespace PizzaDeliverySystem.Helpers;

public static class CurrencyHelper
{
    private static readonly CultureInfo PakCulture = CultureInfo.GetCultureInfo("en-PK");

    public static string ToPkr(decimal amount)
    {
        return "PKR " + amount.ToString("N0", PakCulture);
    }
}
