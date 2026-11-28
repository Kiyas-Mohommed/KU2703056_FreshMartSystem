namespace FreshMartSystem.Models;

/// <summary>
/// The final bill for one order. All figures are calculated by BillingService
/// and cannot be changed afterwards (read-only).
/// </summary>
public class KU2703056_Invoice
{
    public string InvoiceNumber { get; }
    public KU2703056_Order Order { get; }       // gives customer details and product lines
    public decimal ProductTotal { get; }        // step 1
    public decimal DiscountAmount { get; }      // step 2
    public decimal DeliveryFee { get; }         // step 3
    public decimal TaxAmount { get; }           // step 4
    public decimal FinalPayable { get; }        // step 5

    public KU2703056_Invoice(KU2703056_Order order, decimal productTotal,
                             decimal discountAmount, decimal deliveryFee,
                             decimal taxAmount, decimal finalPayable)
    {
        InvoiceNumber = "INV-" + order.OrderId;
        Order = order;
        ProductTotal = productTotal;
        DiscountAmount = discountAmount;
        DeliveryFee = deliveryFee;
        TaxAmount = taxAmount;
        FinalPayable = finalPayable;
    }
}
