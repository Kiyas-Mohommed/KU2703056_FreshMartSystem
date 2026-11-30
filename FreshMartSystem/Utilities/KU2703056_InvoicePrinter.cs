using FreshMartSystem.Config;
using FreshMartSystem.Models;

namespace FreshMartSystem.Utilities;

/// <summary>
/// Displays an invoice on the console. It only prints; it never calculates.
/// </summary>
public static class KU2703056_InvoicePrinter
{
    // Border lines are as wide as the product table (72 characters).
    private const int LineWidth = 72;
    private static readonly string DoubleLine = new string('=', LineWidth);
    private static readonly string SingleLine = new string('-', LineWidth);

    public static void Print(KU2703056_Invoice invoice)
    {
        KU2703056_Order order = invoice.Order;
        KU2703056_Customer customer = order.Customer;

        Console.WriteLine();
        Console.WriteLine(DoubleLine);
        Console.WriteLine("                       FRESHMART INVOICE");
        Console.WriteLine(DoubleLine);
        Console.WriteLine($"Invoice No   : {invoice.InvoiceNumber}");
        Console.WriteLine($"Order No     : {order.OrderId}");
        Console.WriteLine($"Order Date   : {order.OrderDate:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"Status       : {order.Status}");
        Console.WriteLine();

        Console.WriteLine("CUSTOMER DETAILS");
        Console.WriteLine($"  NIC        : {customer.Nic}");
        Console.WriteLine($"  Name       : {customer.FullName}");
        Console.WriteLine($"  Contact    : {customer.ContactNumber}");
        Console.WriteLine($"  Email      : {customer.Email}");
        Console.WriteLine($"  Address    : {customer.DeliveryAddress}");
        Console.WriteLine($"  Delivery   : {order.DeliveryDate:yyyy-MM-dd}, " +
                          KU2703056_BusinessRules.GetTimeSlotLabel(order.DeliveryTimeSlot));
        Console.WriteLine();

        Console.WriteLine("PRODUCT DETAILS");
        Console.WriteLine(SingleLine);
        Console.WriteLine($"{"ID",-6}{"Name",-18}{"Category",-21}{"Unit Price",11}{"Qty",5}{"Total",11}");
        Console.WriteLine(SingleLine);

        foreach (KU2703056_OrderItem item in order.Items)
        {
            Console.WriteLine($"{item.ProductId,-6}{item.ProductName,-18}{item.Category,-21}" +
                              $"{item.UnitPrice,11:N2}{item.Quantity,5}{item.LineTotal,11:N2}");
        }

        Console.WriteLine(SingleLine);
        Console.WriteLine($"{"Product Total",-57}LKR {invoice.ProductTotal,11:N2}");
        Console.WriteLine($"{"Discount",-57}LKR {-invoice.DiscountAmount,11:N2}");
        Console.WriteLine($"{"Delivery Fee",-57}LKR {invoice.DeliveryFee,11:N2}");
        Console.WriteLine($"{"Tax",-57}LKR {invoice.TaxAmount,11:N2}");
        Console.WriteLine(SingleLine);
        Console.WriteLine($"{"FINAL PAYABLE AMOUNT",-57}LKR {invoice.FinalPayable,11:N2}");
        Console.WriteLine(DoubleLine);
    }
}
