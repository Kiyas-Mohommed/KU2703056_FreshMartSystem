using FreshMartSystem.Data;
using FreshMartSystem.Menus;
using FreshMartSystem.Services;
using FreshMartSystem.Utilities;

namespace FreshMartSystem;

/// <summary>
/// Application entry point. It only creates the objects, loads the sample
/// data and starts the main menu.
/// </summary>
public class KU2703056_Program
{
    public static void Main(string[] args)
    {
        Console.Title = "FreshMart Grocery Delivery System";

        // Create each service once and share it (dependency injection)
        var productService = new KU2703056_ProductService();
        var customerService = new KU2703056_CustomerService();
        var billingService = new KU2703056_BillingService();
        var orderService = new KU2703056_OrderService(productService, billingService);

        // Starter data (kept in memory only)
        KU2703056_SampleDataLoader.LoadProducts(productService);
        KU2703056_SampleDataLoader.LoadCustomers(customerService);

        // Run until the user chooses Exit
        new KU2703056_MainMenu(productService, customerService, orderService).Run();

        KU2703056_ConsoleHelper.PrintInfo("Thank you for using FreshMart. Goodbye!");
        KU2703056_ConsoleHelper.PauseForKey();
    }
}
