using FreshMartSystem.Models;
using FreshMartSystem.Services;
using FreshMartSystem.Utilities;
using FreshMartSystem.Validators;

namespace FreshMartSystem.Menus;

/// <summary>
/// Entry menu: choose Administrator, customer login or customer registration.
/// It hands the logged-in customer to the CustomerMenu.
/// </summary>
public class KU2703056_MainMenu : KU2703056_BaseMenu
{
    private readonly KU2703056_ProductService productService;
    private readonly KU2703056_CustomerService customerService;
    private readonly KU2703056_OrderService orderService;

    public KU2703056_MainMenu(KU2703056_ProductService productService,
                              KU2703056_CustomerService customerService,
                              KU2703056_OrderService orderService)
    {
        this.productService = productService;
        this.customerService = customerService;
        this.orderService = orderService;
    }

    protected override string Title => "FRESHMART GROCERY DELIVERY SYSTEM";
    protected override string ExitLabel => "Exit";
    protected override int MaxChoice => 3;

    protected override void ShowOptions()
    {
        Console.WriteLine("  1. Administrator");
        Console.WriteLine("  2. Customer login (enter NIC)");
        Console.WriteLine("  3. Register as a new customer");
    }

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: OpenAdminMenu(); break;
            case 2: CustomerLogin(); break;
            case 3: RegisterCustomer(); break;
        }
    }

    // ---------- Actions ----------

    private void OpenAdminMenu()
    {
        new KU2703056_AdminMenu(productService, orderService).Run();
    }

    private void CustomerLogin()
    {
        KU2703056_ConsoleHelper.PrintHeader("CUSTOMER LOGIN");

        string nic = KU2703056_ConsoleHelper.ReadValidated("Enter your NIC: ",
            KU2703056_InputValidator.IsValidNic,
            "Invalid NIC. Use 9 digits + V/X (old format) or 12 digits (new format).");

        KU2703056_Customer? customer = customerService.FindByNic(nic);

        if (customer == null)
        {
            KU2703056_ConsoleHelper.PrintError("No account found for this NIC. Choose option 3 to register.");
            KU2703056_ConsoleHelper.PauseForKey();
            return;
        }

        KU2703056_ConsoleHelper.PrintSuccess($"Welcome back, {customer.FullName}!");
        OpenCustomerMenu(customer);
    }

    private void RegisterCustomer()
    {
        KU2703056_ConsoleHelper.PrintHeader("REGISTER AS A NEW CUSTOMER");

        string nic = KU2703056_ConsoleHelper.ReadValidated("NIC: ",
            KU2703056_InputValidator.IsValidNic,
            "Invalid NIC. Use 9 digits + V/X (old format) or 12 digits (new format).");

        if (customerService.Exists(nic))
        {
            KU2703056_ConsoleHelper.PrintError("This NIC is already registered. Please use Customer login.");
            KU2703056_ConsoleHelper.PauseForKey();
            return;
        }

        string name = KU2703056_ConsoleHelper.ReadValidated("Full name: ",
            KU2703056_InputValidator.IsValidName, "Name must contain letters and spaces only.");
        string phone = KU2703056_ConsoleHelper.ReadValidated("Contact number: ",
            KU2703056_InputValidator.IsValidPhone, "Contact number must be exactly 10 digits.");
        string address = KU2703056_ConsoleHelper.ReadValidated("Delivery address: ",
            KU2703056_InputValidator.IsNotEmpty, "Address cannot be empty.");
        string email = KU2703056_ConsoleHelper.ReadValidated("Email address: ",
            KU2703056_InputValidator.IsValidEmail, "Please enter a valid email (for example name@mail.com).");

        var customer = new KU2703056_Customer(nic, name, phone, address, email);
        customerService.Register(customer);

        KU2703056_ConsoleHelper.PrintSuccess("Registration successful!");
        OpenCustomerMenu(customer);
    }

    private void OpenCustomerMenu(KU2703056_Customer customer)
    {
        new KU2703056_CustomerMenu(customer, productService, customerService, orderService).Run();
    }
}
