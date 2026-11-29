using FreshMartSystem.Config;
using FreshMartSystem.Enums;
using FreshMartSystem.Models;

namespace FreshMartSystem.Validators;

/// <summary>
/// Checks the business rules of an order.
/// It only validates; it never changes any data.
/// </summary>
public static class KU2703056_OrderValidator
{
    /// <summary>
    /// Checks whether a product can be added to the order:
    /// same category (Assumption 2), In Stock (Assumption 6), enough stock.
    /// </summary>
    public static bool ValidateItem(KU2703056_Order order, KU2703056_Product product,
                                    int quantity, out string errorMessage)
    {
        // Rule: one category per order (Assumption 2)
        if (order.Category != null && order.Category != product.Category)
        {
            errorMessage = $"This order is for {order.Category}. " +
                           "Please place a separate order for other categories.";
            return false;
        }

        // Rule: only In Stock products can be ordered (Assumption 6)
        if (product.StockStatus != KU2703056_StockStatus.InStock)
        {
            errorMessage = $"'{product.Name}' is {product.StockStatus} and cannot be ordered.";
            return false;
        }

        // Rule: quantity must be valid
        if (!KU2703056_InputValidator.IsValidQuantity(quantity))
        {
            errorMessage = "Quantity must be a whole number greater than zero.";
            return false;
        }

        // Rule: cannot order more than the available stock,
        // counting what is already in this order for the same product
        int alreadyInOrder = order.Items
            .Where(item => item.ProductId == product.ProductId)
            .Sum(item => item.Quantity);

        if (alreadyInOrder + quantity > product.StockQuantity)
        {
            errorMessage = $"Only {product.StockQuantity} unit(s) of '{product.Name}' are available.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    /// <summary>The order must contain at least one product.</summary>
    public static bool ValidateHasItems(KU2703056_Order order, out string errorMessage)
    {
        if (order.Items.Count == 0)
        {
            errorMessage = "An order must contain at least one product.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    /// <summary>
    /// The product total (before discount) must reach the category minimum.
    /// Exactly equal is accepted (Assumption 3).
    /// </summary>
    public static bool ValidateMinimumOrder(KU2703056_Order order, out string errorMessage)
    {
        if (order.Category == null)
        {
            errorMessage = "An order must contain at least one product.";
            return false;
        }

        KU2703056_CategoryRule rule = KU2703056_BusinessRules.GetCategoryRule(order.Category.Value);

        if (order.ProductTotal < rule.MinimumOrderValue)
        {
            errorMessage = $"The minimum order value for {order.Category} is " +
                           $"LKR {rule.MinimumOrderValue:N2}. Your total is LKR {order.ProductTotal:N2}.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }

    /// <summary>The delivery date must be after today: no same-day delivery (Assumption 7).</summary>
    public static bool ValidateDeliveryDate(DateTime deliveryDate, out string errorMessage)
    {
        if (deliveryDate.Date <= DateTime.Today)
        {
            errorMessage = "Same-day or past delivery dates are not allowed. Choose a later date.";
            return false;
        }

        errorMessage = string.Empty;
        return true;
    }
}
