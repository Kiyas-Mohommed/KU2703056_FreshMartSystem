using FreshMartSystem.Enums;
using FreshMartSystem.Models;
using FreshMartSystem.Services;

namespace FreshMartSystem.Data;

/// <summary>
/// Loads sample products and customers at startup.
/// The data is kept in memory only and is lost when the program closes.
/// </summary>
public static class KU2703056_SampleDataLoader
{
    public static void LoadProducts(KU2703056_ProductService productService)
    {
        // Vegetables
        productService.AddProduct(new KU2703056_Product("V01", "Carrot (1kg)", KU2703056_ProductCategory.Vegetables, 450m, 60));
        productService.AddProduct(new KU2703056_Product("V02", "Tomato (1kg)", KU2703056_ProductCategory.Vegetables, 500m, 40));
        productService.AddProduct(new KU2703056_Product("V03", "Beans (1kg)", KU2703056_ProductCategory.Vegetables, 650m, 5));   // Low Stock
        productService.AddProduct(new KU2703056_Product("V04", "Leeks (1kg)", KU2703056_ProductCategory.Vegetables, 700m, 0));   // Out of Stock

        // Fruits
        productService.AddProduct(new KU2703056_Product("F01", "Apple (1kg)", KU2703056_ProductCategory.Fruits, 1200m, 50));
        productService.AddProduct(new KU2703056_Product("F02", "Banana (1kg)", KU2703056_ProductCategory.Fruits, 600m, 80));
        productService.AddProduct(new KU2703056_Product("F03", "Mango (1kg)", KU2703056_ProductCategory.Fruits, 1500m, 30));
        productService.AddProduct(new KU2703056_Product("F04", "Papaya (1kg)", KU2703056_ProductCategory.Fruits, 800m, 8));      // Low Stock

        // Dairy
        productService.AddProduct(new KU2703056_Product("D01", "Fresh Milk (1L)", KU2703056_ProductCategory.Dairy, 550m, 70));
        productService.AddProduct(new KU2703056_Product("D02", "Cheese (200g)", KU2703056_ProductCategory.Dairy, 1400m, 25));
        productService.AddProduct(new KU2703056_Product("D03", "Yoghurt (500g)", KU2703056_ProductCategory.Dairy, 650m, 40));
        productService.AddProduct(new KU2703056_Product("D04", "Butter (250g)", KU2703056_ProductCategory.Dairy, 1300m, 0));      // Out of Stock

        // Household Essentials
        productService.AddProduct(new KU2703056_Product("H01", "Detergent (1kg)", KU2703056_ProductCategory.HouseholdEssentials, 1250m, 45));
        productService.AddProduct(new KU2703056_Product("H02", "Dish Soap (500ml)", KU2703056_ProductCategory.HouseholdEssentials, 600m, 60));
        productService.AddProduct(new KU2703056_Product("H03", "Toilet Paper (6 rolls)", KU2703056_ProductCategory.HouseholdEssentials, 1800m, 35));
        productService.AddProduct(new KU2703056_Product("H04", "Floor Cleaner (1L)", KU2703056_ProductCategory.HouseholdEssentials, 950m, 3)); // Low Stock
    }

    public static void LoadCustomers(KU2703056_CustomerService customerService)
    {
        customerService.Register(new KU2703056_Customer(
            "200012345678", "Nimal Perera", "0771234567", "12 Galle Road, Colombo 03", "nimal@mail.com"));

        customerService.Register(new KU2703056_Customer(
            "951234567V", "Kamala Silva", "0712345678", "45 Temple Road, Kandy", "kamala@mail.com"));
    }
}
