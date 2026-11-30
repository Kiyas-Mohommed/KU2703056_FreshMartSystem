using FreshMartSystem.Enums;
using FreshMartSystem.Models;
using FreshMartSystem.Services;
using FreshMartSystem.Utilities;
using FreshMartSystem.Validators;

namespace FreshMartSystem.Menus;

/// <summary>
/// Administrator menu: product management, stock, inventory and order status.
/// It only talks to the user and calls the services; it holds no business logic.
/// </summary>
public class KU2703056_AdminMenu : KU2703056_BaseMenu
{
    private readonly KU2703056_ProductService productService;
    private readonly KU2703056_OrderService orderService;

    public KU2703056_AdminMenu(KU2703056_ProductService productService,
                               KU2703056_OrderService orderService)
    {
        this.productService = productService;
        this.orderService = orderService;
    }

    protected override string Title => "ADMINISTRATOR MENU";
    protected override string ExitLabel => "Back to main menu";
    protected override int MaxChoice => 6;

    protected override void ShowOptions()
    {
        Console.WriteLine("  1. Add a product");
        Console.WriteLine("  2. Update a product");
        Console.WriteLine("  3. Remove a product");
        Console.WriteLine("  4. Update stock quantity and status");
        Console.WriteLine("  5. View inventory by category");
        Console.WriteLine("  6. Update order status");
    }

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: AddProduct(); break;
            case 2: UpdateProduct(); break;
            case 3: RemoveProduct(); break;
            case 4: UpdateStock(); break;
            case 5: ViewInventory(); break;
            case 6: UpdateOrderStatus(); break;
        }

        KU2703056_ConsoleHelper.PauseForKey();
    }

    // ---------- Actions ----------

    private void AddProduct()
    {
        KU2703056_ConsoleHelper.PrintHeader("ADD A PRODUCT");

        string id = KU2703056_ConsoleHelper.ReadValidated("Product ID: ",
            text => KU2703056_InputValidator.IsNotEmpty(text) && !text.Contains(' '),
            "Product ID cannot be empty or contain spaces.");

        if (productService.FindById(id) != null)
        {
            KU2703056_ConsoleHelper.PrintError("A product with this ID already exists.");
            return;
        }

        string name = KU2703056_ConsoleHelper.ReadValidated("Product name: ",
            KU2703056_InputValidator.IsNotEmpty, "Product name cannot be empty.");
        KU2703056_ProductCategory category = KU2703056_ProductConsole.ReadCategory();
        decimal price = KU2703056_ConsoleHelper.ReadPositiveDecimal("Unit price (LKR): ");
        int quantity = KU2703056_ConsoleHelper.ReadInt("Stock quantity: ", 0, 100000);

        var product = new KU2703056_Product(id, name, category, price, quantity);
        productService.AddProduct(product);

        KU2703056_ConsoleHelper.PrintSuccess(
            $"Product added. Stock status: {KU2703056_ProductConsole.StatusLabel(product.StockStatus)}.");
    }

    private void UpdateProduct()
    {
        KU2703056_ConsoleHelper.PrintHeader("UPDATE A PRODUCT");

        KU2703056_Product? product = AskForExistingProduct();
        if (product == null)
            return;

        KU2703056_ConsoleHelper.PrintInfo(
            $"Current: {product.Name} | {KU2703056_ProductConsole.CategoryLabel(product.Category)} " +
            $"| LKR {product.UnitPrice:N2}");

        string name = KU2703056_ConsoleHelper.ReadValidated("New name: ",
            KU2703056_InputValidator.IsNotEmpty, "Product name cannot be empty.");
        KU2703056_ProductCategory category = KU2703056_ProductConsole.ReadCategory();
        decimal price = KU2703056_ConsoleHelper.ReadPositiveDecimal("New unit price (LKR): ");

        productService.UpdateProduct(product.ProductId, name, category, price);
        KU2703056_ConsoleHelper.PrintSuccess("Product updated.");
    }

    private void RemoveProduct()
    {
        KU2703056_ConsoleHelper.PrintHeader("REMOVE A PRODUCT");

        KU2703056_Product? product = AskForExistingProduct();
        if (product == null)
            return;

        if (!KU2703056_ConsoleHelper.ReadYesNo($"Remove '{product.Name}'?"))
        {
            KU2703056_ConsoleHelper.PrintInfo("Nothing was removed.");
            return;
        }

        productService.RemoveProduct(product.ProductId);
        KU2703056_ConsoleHelper.PrintSuccess("Product removed.");
    }

    private void UpdateStock()
    {
        KU2703056_ConsoleHelper.PrintHeader("UPDATE STOCK QUANTITY AND STATUS");

        KU2703056_Product? product = AskForExistingProduct();
        if (product == null)
            return;

        KU2703056_ConsoleHelper.PrintInfo(
            $"Current stock: {product.StockQuantity} " +
            $"({KU2703056_ProductConsole.StatusLabel(product.StockStatus)})");

        int newQuantity = KU2703056_ConsoleHelper.ReadInt(
            "New stock quantity (0 = Out of Stock): ", 0, 100000);

        productService.UpdateStock(product.ProductId, newQuantity);
        KU2703056_ConsoleHelper.PrintSuccess(
            $"Stock updated to {product.StockQuantity}. " +
            $"Status: {KU2703056_ProductConsole.StatusLabel(product.StockStatus)}.");
    }

    private void ViewInventory()
    {
        KU2703056_ConsoleHelper.PrintHeader("VIEW INVENTORY BY CATEGORY");

        KU2703056_ProductCategory category = KU2703056_ProductConsole.ReadCategory();
        List<KU2703056_Product> products = productService.GetByCategory(category);

        if (products.Count == 0)
        {
            KU2703056_ConsoleHelper.PrintInfo("No products in this category.");
            return;
        }

        KU2703056_ProductConsole.PrintTable(products);
    }

    private void UpdateOrderStatus()
    {
        KU2703056_ConsoleHelper.PrintHeader("UPDATE ORDER STATUS");

        List<KU2703056_Order> orders = orderService.GetAllOrders();
        if (orders.Count == 0)
        {
            KU2703056_ConsoleHelper.PrintInfo("There are no orders yet.");
            return;
        }

        foreach (KU2703056_Order order in orders)
        {
            Console.WriteLine($"  {order.OrderId}  {order.Customer.FullName,-20}  " +
                              $"{order.Category,-20}  {order.Status}");
        }
        Console.WriteLine();

        string orderId = KU2703056_ConsoleHelper.ReadValidated("Order ID: ",
            KU2703056_InputValidator.IsNotEmpty, "Order ID cannot be empty.");

        if (orderService.AdvanceOrderStatus(orderId, out string errorMessage))
        {
            KU2703056_ConsoleHelper.PrintSuccess(
                $"Order {orderId.ToUpper()} is now '{orderService.FindById(orderId)!.Status}'.");
        }
        else
        {
            KU2703056_ConsoleHelper.PrintError(errorMessage);
        }
    }

    // ---------- Helper ----------

    /// <summary>Asks for a Product ID. Prints an error and returns null if not found.</summary>
    private KU2703056_Product? AskForExistingProduct()
    {
        string id = KU2703056_ConsoleHelper.ReadValidated("Product ID: ",
            KU2703056_InputValidator.IsNotEmpty, "Product ID cannot be empty.");

        KU2703056_Product? product = productService.FindById(id);
        if (product == null)
            KU2703056_ConsoleHelper.PrintError($"No product found with ID '{id}'.");

        return product;
    }
}
