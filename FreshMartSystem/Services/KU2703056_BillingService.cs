using FreshMartSystem.Config;
using FreshMartSystem.Models;

namespace FreshMartSystem.Services;

/// <summary>
/// Calculates the bill for an order using the 5 steps from the brief.
/// It only calculates; it does not validate or print.
/// </summary>
public class KU2703056_BillingService
{
    public KU2703056_Invoice GenerateInvoice(KU2703056_Order order)
    {
        if (order.Category == null)
            throw new InvalidOperationException("Cannot bill an order with no items.");

        KU2703056_CategoryRule rule = KU2703056_BusinessRules.GetCategoryRule(order.Category.Value);

        // Step 1: product total
        decimal productTotal = order.ProductTotal;

        // Step 2: discount (only if eligible)
        decimal discount = CalculateDiscount(productTotal, rule);
        decimal netAmount = productTotal - discount;

        // Step 3: delivery fee
        decimal deliveryFee = rule.DeliveryFee;

        // Step 4: tax (on the discounted product total only, Assumption 5)
        decimal tax = CalculateTax(netAmount, rule);

        // Step 5: final payable amount
        decimal finalPayable = netAmount + deliveryFee + tax;

        return new KU2703056_Invoice(order, productTotal, discount, deliveryFee, tax, finalPayable);
    }

    /// <summary>Discount applies only if the total is ABOVE 10,000 (Assumption 4).</summary>
    public decimal CalculateDiscount(decimal productTotal, KU2703056_CategoryRule rule)
    {
        if (productTotal > KU2703056_BusinessRules.DiscountThreshold)
            return Math.Round(productTotal * rule.DiscountRate, 2);

        return 0m;
    }

    public decimal CalculateTax(decimal netAmount, KU2703056_CategoryRule rule)
    {
        return Math.Round(netAmount * rule.TaxRate, 2);
    }
}
