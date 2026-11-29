using FreshMartSystem.Enums;
using FreshMartSystem.Models;

namespace FreshMartSystem.Services;

/// <summary>
/// Manages the product inventory.
/// Data structure: Dictionary keyed by Product ID, so a lookup by ID is instant.
/// </summary>
public class KU2703056_ProductService
{
    // Case-insensitive keys, so "f01" and "F01" are the same product.
    private readonly Dictionary<string, KU2703056_Product> products =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds a product. Returns false if the Product ID already exists.</summary>
    public bool AddProduct(KU2703056_Product product)
    {
        if (products.ContainsKey(product.ProductId))
            return false;

        products.Add(product.ProductId, product);
        return true;
    }

    /// <summary>Updates name, category and price of an existing product.</summary>
    public bool UpdateProduct(string productId, string newName,
                              KU2703056_ProductCategory newCategory, decimal newPrice)
    {
        KU2703056_Product? product = FindById(productId);
        if (product == null)
            return false;

        product.Name = newName;
        product.Category = newCategory;
        product.UnitPrice = newPrice;
        return true;
    }

    /// <summary>Removes a product. Old invoices are safe (price snapshot, Assumption 16).</summary>
    public bool RemoveProduct(string productId)
    {
        return products.Remove(productId);
    }

    /// <summary>Sets a new stock quantity. The stock status updates automatically.</summary>
    public bool UpdateStock(string productId, int newQuantity)
    {
        KU2703056_Product? product = FindById(productId);
        if (product == null || newQuantity < 0)
            return false;

        product.SetStockQuantity(newQuantity);
        return true;
    }

    /// <summary>Finds one product by its ID. Returns null if not found.</summary>
    public KU2703056_Product? FindById(string productId)
    {
        products.TryGetValue(productId, out KU2703056_Product? product);
        return product;
    }

    /// <summary>Returns all products of one category (browse and inventory view).</summary>
    public List<KU2703056_Product> GetByCategory(KU2703056_ProductCategory category)
    {
        return products.Values
            .Where(product => product.Category == category)
            .OrderBy(product => product.ProductId)
            .ToList();
    }

    /// <summary>
    /// Search by Product ID or by name.
    /// Step 1: exact ID lookup (fast). Step 2: name contains the text (not case-sensitive).
    /// </summary>
    public List<KU2703056_Product> Search(string searchText)
    {
        var results = new List<KU2703056_Product>();

        if (string.IsNullOrWhiteSpace(searchText))
            return results;

        searchText = searchText.Trim();

        KU2703056_Product? byId = FindById(searchText);
        if (byId != null)
            results.Add(byId);

        foreach (KU2703056_Product product in products.Values)
        {
            bool nameMatches = product.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase);
            if (nameMatches && product != byId)
                results.Add(product);
        }

        return results;
    }

    /// <summary>Returns every product, sorted by ID.</summary>
    public List<KU2703056_Product> GetAllProducts()
    {
        return products.Values.OrderBy(product => product.ProductId).ToList();
    }
}
