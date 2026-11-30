using FreshMartSystem.Config;
using FreshMartSystem.Enums;
using FreshMartSystem.Models;
using FreshMartSystem.Services;
using FreshMartSystem.Utilities;
using FreshMartSystem.Validators;

namespace FreshMartSystem.Menus;

/// <summary>
/// Customer menu: account, browsing, searching, ordering, history and cancellation.
/// It only talks to the user and calls the services; it holds no business logic.
/// </summary>
public class KU2703056_CustomerMenu : KU2703056_BaseMenu
{
    private readonly KU2703056_Customer customer;          // the logged-in customer
    private readonly KU2703056_ProductService productService;
    private readonly KU2703056_CustomerService customerService;
    private readonly KU2703056_OrderService orderService;

    public KU2703056_CustomerMenu(KU2703056_Customer customer,
                                  KU2703056_ProductService productService,
                                  KU2703056_CustomerService customerService,
                                  KU2703056_OrderService orderService)
    {
        this.customer = customer;
        this.productService = productService;
        this.customerService = customerService;
        this.orderService = orderService;
    }

    protected override string Title => $"CUSTOMER MENU - {customer.FullName}";
    protected override string ExitLabel => "Logout";
    protected override int MaxChoice => 6;

    protected override void ShowOptions()
    {
        Console.WriteLine("  1. Update my details");
        Console.WriteLine("  2. Browse products by category");
        Console.WriteLine("  3. Search products (name or ID)");
        Console.WriteLine("  4. Place a delivery order");
        Console.WriteLine("  5. View my order history");
        Console.WriteLine("  6. Cancel an order");
    }

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: UpdateMyDetails(); break;
            case 2: BrowseProducts(); break;
            case 3: SearchProducts(); break;
            case 4: PlaceOrder(); break;
            case 5: ViewOrderHistory(); break;
            case 6: CancelOrder(); break;
        }

        KU2703056_ConsoleHelper.PauseForKey();
    }

    // ---------- Account ----------

    private void UpdateMyDetails()
    {
        KU2703056_ConsoleHelper.PrintHeader("UPDATE MY DETAILS");
        KU2703056_ConsoleHelper.PrintInfo($"NIC: {customer.Nic} (cannot be changed)");

        string name = KU2703056_ConsoleHelper.ReadValidated("Full name: ",
            KU2703056_InputValidator.IsValidName, "Name must contain letters and spaces only.");
        string phone = KU2703056_ConsoleHelper.ReadValidated("Contact number: ",
            KU2703056_InputValidator.IsValidPhone, "Contact number must be exactly 10 digits.");
        string address = KU2703056_ConsoleHelper.ReadValidated("Delivery address: ",
            KU2703056_InputValidator.IsNotEmpty, "Address cannot be empty.");
        string email = KU2703056_ConsoleHelper.ReadValidated("Email address: ",
            KU2703056_InputValidator.IsValidEmail, "Please enter a valid email (for example name@mail.com).");

        customerService.UpdateDetails(customer.Nic, name, phone, address, email);
        KU2703056_ConsoleHelper.PrintSuccess("Your details were updated.");
    }

    // ---------- Browse and search ----------

    private void BrowseProducts()
    {
        KU2703056_ConsoleHelper.PrintHeader("BROWSE PRODUCTS");

        KU2703056_ProductCategory category = KU2703056_ProductConsole.ReadCategory();
        List<KU2703056_Product> products = productService.GetByCategory(category);

        if (products.Count == 0)
        {
            KU2703056_ConsoleHelper.PrintInfo("No products in this category.");
            return;
        }

        KU2703056_ProductConsole.PrintTable(products);
    }

    private void SearchProducts()
    {
        KU2703056_ConsoleHelper.PrintHeader("SEARCH PRODUCTS");

        string text = KU2703056_ConsoleHelper.ReadValidated("Enter product name or ID: ",
            KU2703056_InputValidator.IsNotEmpty, "Please enter something to search for.");

        List<KU2703056_Product> results = productService.Search(text);

        if (results.Count == 0)
        {
            KU2703056_ConsoleHelper.PrintInfo($"No products found for '{text}'.");
            return;
        }

        KU2703056_ProductConsole.PrintTable(results);
    }

    // ---------- Place an order ----------

    private void PlaceOrder()
    {
        KU2703056_ConsoleHelper.PrintHeader("PLACE A DELIVERY ORDER");
        KU2703056_ConsoleHelper.PrintInfo("Each order can contain products from ONE category only.");

        // 1. Category and product list
        KU2703056_ProductCategory category = KU2703056_ProductConsole.ReadCategory();
        KU2703056_ProductConsole.PrintTable(productService.GetByCategory(category));

        // 2. Delivery date and time slot
        DateTime deliveryDate = ReadDeliveryDate();
        KU2703056_TimeSlot timeSlot = ReadTimeSlot();

        KU2703056_Order order = orderService.CreateOrder(customer, deliveryDate, timeSlot);

        // 3. Add products
        while (true)
        {
            Console.Write("Product ID (or type 'done' to finish, 'cancel' to abort): ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
            {
                KU2703056_ConsoleHelper.PrintInfo("Order cancelled. Nothing was saved.");
                return;
            }

            if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
            {
                if (!KU2703056_OrderValidator.ValidateHasItems(order, out string finishError) ||
                    !KU2703056_OrderValidator.ValidateMinimumOrder(order, out finishError))
                {
                    KU2703056_ConsoleHelper.PrintError(finishError);
                    continue;   // let the customer add more products
                }
                break;
            }

            KU2703056_Product? product = productService.FindById(input);
            if (product == null)
            {
                KU2703056_ConsoleHelper.PrintError($"No product found with ID '{input}'.");
                continue;
            }

            if (product.Category != category)
            {
                KU2703056_ConsoleHelper.PrintError("Please choose a product from the category you selected.");
                continue;
            }

            int quantity = KU2703056_ConsoleHelper.ReadInt("Quantity: ", 1, 1000);

            if (!KU2703056_OrderValidator.ValidateItem(order, product, quantity, out string itemError))
            {
                KU2703056_ConsoleHelper.PrintError(itemError);
                continue;
            }

            order.AddItem(new KU2703056_OrderItem(product, quantity));
            KU2703056_ConsoleHelper.PrintSuccess(
                $"Added {quantity} x {product.Name}. Running total: LKR {order.ProductTotal:N2}");
        }

        // 4. Show the summary and confirm
        KU2703056_ConsoleHelper.PrintInfo("ORDER SUMMARY (not placed yet):");
        KU2703056_InvoicePrinter.Print(orderService.GetInvoice(order));

        if (!KU2703056_ConsoleHelper.ReadYesNo("Confirm and place this order?"))
        {
            KU2703056_ConsoleHelper.PrintInfo("Order not placed.");
            return;
        }

        // 5. Place it
        if (orderService.PlaceOrder(order, out KU2703056_Invoice? invoice, out string placeError))
        {
            KU2703056_ConsoleHelper.PrintSuccess($"Order {order.OrderId} placed successfully!");
            KU2703056_InvoicePrinter.Print(invoice!);
        }
        else
        {
            KU2703056_ConsoleHelper.PrintError(placeError);
        }
    }

    // ---------- History and cancellation ----------

    private void ViewOrderHistory()
    {
        KU2703056_ConsoleHelper.PrintHeader("MY ORDER HISTORY");

        List<KU2703056_Order> orders = orderService.GetOrdersByCustomer(customer.Nic);
        if (orders.Count == 0)
        {
            KU2703056_ConsoleHelper.PrintInfo("You have not placed any orders yet.");
            return;
        }

        PrintOrderList(orders);

        Console.Write("Enter an order ID to view its invoice, or press Enter to go back: ");
        string id = (Console.ReadLine() ?? string.Empty).Trim();
        if (id.Length == 0)
            return;

        KU2703056_Order? selected = orders.FirstOrDefault(order =>
            order.OrderId.Equals(id, StringComparison.OrdinalIgnoreCase));

        if (selected == null)
            KU2703056_ConsoleHelper.PrintError($"No order '{id}' found in your history.");
        else
            KU2703056_InvoicePrinter.Print(orderService.GetInvoice(selected));
    }

    private void CancelOrder()
    {
        KU2703056_ConsoleHelper.PrintHeader("CANCEL AN ORDER");

        List<KU2703056_Order> cancellable = orderService.GetOrdersByCustomer(customer.Nic)
            .Where(order => order.CanBeCancelled())
            .ToList();

        if (cancellable.Count == 0)
        {
            KU2703056_ConsoleHelper.PrintInfo("You have no orders that can be cancelled.");
            return;
        }

        KU2703056_ConsoleHelper.PrintInfo("Orders you can still cancel:");
        PrintOrderList(cancellable);

        string id = KU2703056_ConsoleHelper.ReadValidated("Order ID to cancel: ",
            KU2703056_InputValidator.IsNotEmpty, "Order ID cannot be empty.");

        if (!KU2703056_ConsoleHelper.ReadYesNo($"Cancel order {id.ToUpper()}?"))
        {
            KU2703056_ConsoleHelper.PrintInfo("Nothing was cancelled.");
            return;
        }

        if (orderService.CancelOrder(id, customer.Nic, out string errorMessage))
            KU2703056_ConsoleHelper.PrintSuccess($"Order {id.ToUpper()} was cancelled.");
        else
            KU2703056_ConsoleHelper.PrintError(errorMessage);
    }

    // ---------- Helpers ----------

    private void PrintOrderList(List<KU2703056_Order> orders)
    {
        Console.WriteLine(new string('-', 76));
        Console.WriteLine($"{"Order",-10}{"Date",-13}{"Category",-22}{"Status",-16}{"Final Payable",15}");
        Console.WriteLine(new string('-', 76));

        foreach (KU2703056_Order order in orders)
        {
            decimal finalPayable = orderService.GetInvoice(order).FinalPayable;
            Console.WriteLine($"{order.OrderId,-10}{order.OrderDate,-13:yyyy-MM-dd}" +
                              $"{KU2703056_ProductConsole.CategoryLabel(order.Category!.Value),-22}" +
                              $"{order.Status,-16}{finalPayable,15:N2}");
        }

        Console.WriteLine(new string('-', 76));
    }

    /// <summary>Keeps asking until the date is allowed (no same-day delivery).</summary>
    private DateTime ReadDeliveryDate()
    {
        while (true)
        {
            DateTime date = KU2703056_ConsoleHelper.ReadDate("Delivery date (yyyy-MM-dd): ");

            if (KU2703056_OrderValidator.ValidateDeliveryDate(date, out string errorMessage))
                return date;

            KU2703056_ConsoleHelper.PrintError(errorMessage);
        }
    }

    private KU2703056_TimeSlot ReadTimeSlot()
    {
        Console.WriteLine("Delivery time slots:");
        Console.WriteLine($"  1. {KU2703056_BusinessRules.GetTimeSlotLabel(KU2703056_TimeSlot.Morning)}");
        Console.WriteLine($"  2. {KU2703056_BusinessRules.GetTimeSlotLabel(KU2703056_TimeSlot.Afternoon)}");
        Console.WriteLine($"  3. {KU2703056_BusinessRules.GetTimeSlotLabel(KU2703056_TimeSlot.Evening)}");

        int choice = KU2703056_ConsoleHelper.ReadInt("Select a time slot (1-3): ", 1, 3);

        return choice switch
        {
            1 => KU2703056_TimeSlot.Morning,
            2 => KU2703056_TimeSlot.Afternoon,
            _ => KU2703056_TimeSlot.Evening
        };
    }
}
