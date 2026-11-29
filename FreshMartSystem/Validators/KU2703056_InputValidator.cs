using System.Text.RegularExpressions;

namespace FreshMartSystem.Validators;

/// <summary>
/// Checks the FORMAT of user input (Assumption 15).
/// Static: it holds no data, so no object is needed.
/// </summary>
public static class KU2703056_InputValidator
{
    /// <summary>Text must not be empty or only spaces.</summary>
    public static bool IsNotEmpty(string? text)
    {
        return !string.IsNullOrWhiteSpace(text);
    }

    /// <summary>NIC: old format (9 digits + V or X) or new format (12 digits).</summary>
    public static bool IsValidNic(string? nic)
    {
        if (string.IsNullOrWhiteSpace(nic))
            return false;
        return Regex.IsMatch(nic, @"^(\d{9}[VvXx]|\d{12})$");
    }

    /// <summary>Full name: letters and spaces only, at least 2 characters.</summary>
    public static bool IsValidName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;
        return Regex.IsMatch(name.Trim(), @"^[A-Za-z ]{2,}$");
    }

    /// <summary>Contact number: exactly 10 digits.</summary>
    public static bool IsValidPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return false;
        return Regex.IsMatch(phone, @"^\d{10}$");
    }

    /// <summary>Email: something@something.something (simple check).</summary>
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    /// <summary>Quantity: a whole number greater than zero.</summary>
    public static bool IsValidQuantity(int quantity)
    {
        return quantity > 0;
    }

    /// <summary>Price: must be greater than zero.</summary>
    public static bool IsValidPrice(decimal price)
    {
        return price > 0;
    }
}
