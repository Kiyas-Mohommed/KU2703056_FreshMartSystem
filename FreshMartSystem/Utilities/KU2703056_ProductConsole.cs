using FreshMartSystem.Enums;
using FreshMartSystem.Models;

namespace FreshMartSystem.Utilities;

/// <summary>
/// Console display and selection helpers for products.
/// Shared by the admin menu and the customer menu.
/// </summary>
public static class KU2703056_ProductConsole
{
    /// <summary>Shows the 4 categories and asks the user to pick one.</summary>
    public static KU2703056_ProductCategory ReadCategory()
    {
        Console.WriteLine("Categories:");
        Console.WriteLine("  1. Vegetables");
        Console.WriteLine("  2. Fruits");
        Console.WriteLine("  3. Dairy");
        Console.WriteLine("  4. Household Essentials");

        int choice = KU2703056_ConsoleHelper.ReadInt("Select a category (1-4): ", 1, 4);

        return choice switch
        {
            1 => KU2703056_ProductCategory.Vegetables,
            2 => KU2703056_ProductCategory.Fruits,
            3 => KU2703056_ProductCategory.Dairy,
            _ => KU2703056_ProductCategory.HouseholdEssentials
        };
    }

    public static string CategoryLabel(KU2703056_ProductCategory category)
    {
        return category == KU2703056_ProductCategory.HouseholdEssentials
            ? "Household Essentials"
            : category.ToString();
    }

    public static string StatusLabel(KU2703056_StockStatus status)
    {
        return status switch
        {
            KU2703056_StockStatus.InStock => "In Stock",
            KU2703056_StockStatus.LowStock => "Low Stock",
            KU2703056_StockStatus.OutOfStock => "Out of Stock",
            _ => "Unknown"
        };
    }

    /// <summary>Prints a list of products as a table.</summary>
    public static void PrintTable(IEnumerable<KU2703056_Product> products)
    {
        Console.WriteLine(new string('-', 86));
        Console.WriteLine($"{"ID",-6}{"Name",-26}{"Category",-22}{"Unit Price",12}{"Qty",6}  {"Status",-12}");
        Console.WriteLine(new string('-', 86));

        foreach (KU2703056_Product product in products)
        {
            Console.WriteLine($"{product.ProductId,-6}{product.Name,-26}" +
                              $"{CategoryLabel(product.Category),-22}" +
                              $"{product.UnitPrice,12:N2}{product.StockQuantity,6}  " +
                              $"{StatusLabel(product.StockStatus),-12}");
        }

        Console.WriteLine(new string('-', 86));
    }
}
