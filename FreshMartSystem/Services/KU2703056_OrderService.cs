using FreshMartSystem.Enums;
using FreshMartSystem.Models;
using FreshMartSystem.Validators;

namespace FreshMartSystem.Services;

/// <summary>
/// Manages orders: create, place, cancel, history and status changes.
/// Data structure: List, because orders are added in time order and
/// history is shown in that order.
/// </summary>
public class KU2703056_OrderService
{
    private readonly List<KU2703056_Order> orders = new();
    private readonly KU2703056_ProductService productService;
    private readonly KU2703056_BillingService billingService;
    private int nextOrderNumber = 1;

    // The services this class depends on are passed in (dependency injection).
    public KU2703056_OrderService(KU2703056_ProductService productService,
                                  KU2703056_BillingService billingService)
    {
        this.productService = productService;
        this.billingService = billingService;
    }

    /// <summary>
    /// Creates an empty order (not saved yet). The menu adds items to it,
    /// then calls PlaceOrder.
    /// </summary>
    public KU2703056_Order CreateOrder(KU2703056_Customer customer,
                                       DateTime deliveryDate,
                                       KU2703056_TimeSlot timeSlot)
    {
        string orderId = "ORD-" + nextOrderNumber.ToString("D3");
        return new KU2703056_Order(orderId, customer, deliveryDate, timeSlot);
    }

    /// <summary>
    /// Validates the order, reduces stock, saves it and creates the invoice.
    /// Nothing is changed unless every check passes.
    /// </summary>
    public bool PlaceOrder(KU2703056_Order order,
                           out KU2703056_Invoice? invoice,
                           out string errorMessage)
    {
        invoice = null;

        // Business rule checks
        if (!KU2703056_OrderValidator.ValidateHasItems(order, out errorMessage))
            return false;
        if (!KU2703056_OrderValidator.ValidateMinimumOrder(order, out errorMessage))
            return false;
        if (!KU2703056_OrderValidator.ValidateDeliveryDate(order.DeliveryDate, out errorMessage))
            return false;

        // Check stock for ALL items first, so we never reduce stock halfway
        foreach (KU2703056_OrderItem item in order.Items)
        {
            KU2703056_Product? product = productService.FindById(item.ProductId);
            if (product == null || product.StockQuantity < item.Quantity)
            {
                errorMessage = $"'{item.ProductName}' is no longer available in the requested quantity.";
                return false;
            }
        }

        // All good: reduce stock, save the order, create the invoice
        foreach (KU2703056_OrderItem item in order.Items)
        {
            productService.FindById(item.ProductId)!.ReduceStock(item.Quantity);
        }

        orders.Add(order);
        nextOrderNumber++;
        invoice = billingService.GenerateInvoice(order);
        errorMessage = string.Empty;
        return true;
    }

    /// <summary>
    /// Cancels a customer's own order (only before Out for Delivery)
    /// and restores the stock.
    /// </summary>
    public bool CancelOrder(string orderId, string customerNic, out string errorMessage)
    {
        KU2703056_Order? order = FindById(orderId);

        // A customer can only cancel their own orders
        if (order == null ||
            !order.Customer.Nic.Equals(customerNic, StringComparison.OrdinalIgnoreCase))
        {
            errorMessage = "Order not found.";
            return false;
        }

        if (!order.CanBeCancelled())
        {
            errorMessage = $"Order {order.OrderId} is '{order.Status}' and can no longer be cancelled.";
            return false;
        }

        order.Cancel();

        // Put the stock back (skip products an admin has since removed)
        foreach (KU2703056_OrderItem item in order.Items)
        {
            productService.FindById(item.ProductId)?.RestoreStock(item.Quantity);
        }

        errorMessage = string.Empty;
        return true;
    }

    /// <summary>Admin: moves an order to its next status.</summary>
    public bool AdvanceOrderStatus(string orderId, out string errorMessage)
    {
        KU2703056_Order? order = FindById(orderId);
        if (order == null)
        {
            errorMessage = "Order not found.";
            return false;
        }

        if (!order.AdvanceStatus())
        {
            errorMessage = $"Order {order.OrderId} is '{order.Status}' and cannot move forward.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    /// <summary>Finds an order by its ID. Returns null if not found.</summary>
    public KU2703056_Order? FindById(string orderId)
    {
        return orders.FirstOrDefault(order =>
            order.OrderId.Equals(orderId.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>A customer's order history, newest first.</summary>
    public List<KU2703056_Order> GetOrdersByCustomer(string customerNic)
    {
        return orders
            .Where(order => order.Customer.Nic.Equals(customerNic, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(order => order.OrderDate)
            .ToList();
    }

    /// <summary>All orders (used by the admin to update status).</summary>
    public List<KU2703056_Order> GetAllOrders()
    {
        return orders.ToList();
    }

    /// <summary>Re-creates the invoice of a saved order (for order history).</summary>
    public KU2703056_Invoice GetInvoice(KU2703056_Order order)
    {
        return billingService.GenerateInvoice(order);
    }
}
