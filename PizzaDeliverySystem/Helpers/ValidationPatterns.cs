namespace PizzaDeliverySystem.Helpers;

public static class ValidationPatterns
{
    public const string Email = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";
    public const string EmailError = "Enter a valid email address (example: name@domain.com).";

    public const string Password = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,100}$";
    public const string PasswordError = "Password must be at least 6 characters and include upper, lower, and a digit.";

    public const string FullName = @"^[A-Za-z][A-Za-z .'-]{1,99}$";
    public const string FullNameError = "Full name can only contain letters, spaces, apostrophes, and hyphens.";
}
