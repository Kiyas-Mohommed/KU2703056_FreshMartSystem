using FreshMartSystem.Enums;

namespace FreshMartSystem.Models;

/// <summary>
/// Represents one delivery order placed by a customer.
/// Encapsulation: items and status can only change through the methods below.
/// </summary>
public class KU2703056_Order
{
    private readonly List<KU2703056_OrderItem> items = new();

    public string OrderId { get; }
    public KU2703056_Customer Customer { get; }             // association: one order belongs to one customer
    public DateTime OrderDate { get; }
    public DateTime DeliveryDate { get; }
    public KU2703056_TimeSlot DeliveryTimeSlot { get; }
    public KU2703056_OrderStatus Status { get; private set; }

    /// <summary>Read-only view, so other classes cannot edit the list directly.</summary>
    public IReadOnlyList<KU2703056_OrderItem> Items => items;

    /// <summary>Bill step 1: sum of (Unit Price x Quantity).</summary>
    public decimal ProductTotal => items.Sum(item => item.LineTotal);

    /// <summary>
    /// The order's category (Assumption 2: one category per order).
    /// Null until the first item is added.
    /// </summary>
    public KU2703056_ProductCategory? Category =>
        items.Count > 0 ? items[0].Category : null;

    public KU2703056_Order(string orderId, KU2703056_Customer customer,
                           DateTime deliveryDate, KU2703056_TimeSlot deliveryTimeSlot)
    {
        OrderId = orderId;
        Customer = customer;
        OrderDate = DateTime.Now;
        DeliveryDate = deliveryDate;
        DeliveryTimeSlot = deliveryTimeSlot;
        Status = KU2703056_OrderStatus.Placed;
    }

    public void AddItem(KU2703056_OrderItem item)
    {
        items.Add(item);
    }

    /// <summary>
    /// Cancel rule: allowed only before the order is Out for Delivery.
    /// </summary>
    public bool CanBeCancelled()
    {
        return Status == KU2703056_OrderStatus.Placed
            || Status == KU2703056_OrderStatus.Confirmed;
    }

    public void Cancel()
    {
        if (!CanBeCancelled())
            throw new InvalidOperationException("This order can no longer be cancelled.");
        Status = KU2703056_OrderStatus.Cancelled;
    }

    /// <summary>
    /// Moves the order forward: Placed, Confirmed, Out for Delivery, Delivered.
    /// Returns false if the order cannot move forward (Delivered or Cancelled).
    /// </summary>
    public bool AdvanceStatus()
    {
        switch (Status)
        {
            case KU2703056_OrderStatus.Placed:
                Status = KU2703056_OrderStatus.Confirmed;
                return true;
            case KU2703056_OrderStatus.Confirmed:
                Status = KU2703056_OrderStatus.OutForDelivery;
                return true;
            case KU2703056_OrderStatus.OutForDelivery:
                Status = KU2703056_OrderStatus.Delivered;
                return true;
            default:
                return false;
        }
    }
}
