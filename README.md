# FreshMart Grocery Delivery System

A console-based grocery ordering and delivery system built with C# (.NET 8) in Visual Studio.

> **Academic project:** CI6115 Programming III – Patterns and Algorithms, Coursework 2 (Kingston University)
> **Student ID:** KU2703056

---

## Table of contents

1. [Overview](#overview)
2. [Features](#features)
3. [Business rules](#business-rules)
4. [Design assumptions](#design-assumptions)
5. [Technology stack](#technology-stack)
6. [Getting started](#getting-started)
7. [How to use the application](#how-to-use-the-application)
8. [Billing calculation](#billing-calculation)
9. [Project structure](#project-structure)
10. [Design and OOP concepts](#design-and-oop-concepts)
11. [Data structures and algorithms](#data-structures-and-algorithms)

---

## Overview

FreshMart is a medium-sized online grocery delivery company. This application lets administrators manage the product inventory, and lets customers register, browse products, place delivery orders and receive detailed invoices.

The system is a console application. It uses plain C# with no external frameworks or code generators, and all data is held in memory.

## Features

### Administrator
- Add, update and remove products
- Update stock quantity (the stock status updates automatically)
- View inventory by category
- Update order status (Placed → Confirmed → Out for Delivery → Delivered)

### Customer
- Register and log in with an NIC
- Update account details
- Browse products by category
- Search products by name or Product ID
- Place delivery orders with a chosen delivery date and time slot
- View order history and reprint invoices
- Cancel eligible orders

### Invoice
Every order produces a detailed invoice showing:
- Customer details
- Product details (Product ID, name, category, unit price, quantity)
- Product total
- Discount applied
- Delivery fee
- Tax added
- Final payable amount

## Business rules

### Category rates (Table 1)

| Category | Delivery fee (LKR) | Minimum order value (LKR) | Discount rate | Tax rate |
|---|---|---|---|---|
| Vegetables | 300 | 2,000 | 5% | 5% |
| Fruits | 350 | 2,500 | 5% | 5% |
| Dairy | 400 | 3,000 | 8% | 8% |
| Household Essentials | 500 | 4,000 | 10% | 10% |

### Product
- Product ID (unique), name, category, unit price and stock status
- Stock status is **In Stock**, **Low Stock** or **Out of Stock**

### Customer registration
Every customer must provide an NIC, full name, contact number, delivery address and email address.

### Order rules
- An order can be placed only if all selected products are **In Stock**
- An order must contain at least one product
- The customer must select a delivery date and a delivery time slot
- Same-day delivery is not allowed
- A customer can cancel an order only **before** its status changes to **Out for Delivery**

### Discount
A customer whose order value **exceeds LKR 10,000** receives the category-specific discount on the total product value, before tax.

## Design assumptions

The brief allows only necessary assumptions. These were made:

1. **Individual work:** the "group report" wording in the standard submission text is treated as a template artefact.
2. **One category per order:** the brief gives a delivery fee, minimum, discount and tax for each category but no rule for combining them. A customer who wants products from several categories places separate orders, and each order is billed on its own.
3. **Minimum order value:** checked against the product total before discount. A total equal to the minimum is accepted.
4. **Discount:** "exceeds LKR 10,000" means the product total is strictly greater than 10,000. An order of exactly 10,000 gets no discount.
5. **Tax base:** tax is applied to the discounted product total only. The delivery fee is treated as a non-taxable service charge.
6. **Stock eligibility:** only **In Stock** products can be ordered. Low Stock and Out of Stock products stay visible when browsing but cannot be ordered.
7. **Delivery date and time slots:** three fixed slots: Morning (09:00–12:00), Afternoon (12:00–15:00) and Evening (15:00–18:00). The delivery date must be later than today.
8. **Order lifecycle:** Placed → Confirmed → Out for Delivery → Delivered, or Cancelled. Customers can cancel only while an order is Placed or Confirmed. A simple administrator option to update order status is included so the cancellation rule can be demonstrated and tested.
9. **Data storage:** no database is required, so all data is held in memory using collections. Sample data is loaded at startup, and data is not kept after the program closes.
10. **User entry:** no passwords. The user chooses Administrator or Customer, and customers identify themselves with their NIC.
11. **Class naming:** every class, interface and enum is prefixed with the student ID `KU2703056`, in both the UML diagram and the source code.
12. **Stock quantity:** each product holds a stock quantity, and the stock status is derived from it: 0 is Out of Stock, 1–10 is Low Stock, and more than 10 is In Stock. Stock is reduced when an order is placed and restored when it is cancelled.
13. **Screenshots:** the detailed screenshot instructions mentioned in the brief were not included, so the report includes screenshots of the main code and every user interface screen.
14. **Account maintenance:** customers can update their details (the NIC cannot be changed).
15. **Input validation:** NIC (9 digits + V/X, or 12 digits), name (letters and spaces), contact number (10 digits), email (basic format), quantity (whole number above zero) and price (above zero).
16. **Price snapshot:** each order line stores the product name, category and price at the time of ordering, so later price changes or product removal never alter old invoices.

## Technology stack

| Item | Choice |
|---|---|
| Language | C# |
| Framework | .NET 8 |
| IDE | Visual Studio 2022 |
| Interface | Console (CLI) |
| Version control | Git and GitHub |
| External libraries | None |

## Getting started

### Requirements
- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (recommended)

### Run in Visual Studio
1. Clone the repository:
   ```bash
   git clone https://github.com/Kiyas-Mohommed/KU2703056_FreshMartSystem.git
   ```
2. Open `KU2703056_FreshMartSystem.sln`.
3. Press **Ctrl + F5** to run.

### Run from the command line
```bash
dotnet run --project FreshMartSystem
```

### Sample data
The system starts with **16 products** (4 per category, including Low Stock and Out of Stock items) and two customers:

| NIC | Name |
|---|---|
| `200012345678` | Nimal Perera |
| `951234567V` | Kamala Silva |

Administrators need no login.

## How to use the application

### Main menu
```
1. Administrator
2. Customer login (enter NIC)
3. Register as a new customer
0. Exit
```

### As a customer
1. Log in with a sample NIC, or register a new account.
2. Choose **Place a delivery order** and pick a category.
3. Enter a delivery date (`yyyy-MM-dd`, from tomorrow onwards) and choose a time slot.
4. Add products by Product ID and quantity. Type `done` to finish, or `cancel` to abort.
5. Review the order summary, then confirm. The invoice is displayed.
6. Use **View my order history** to see past orders and reprint invoices, and **Cancel an order** to cancel an order that has not gone out for delivery.

### As an administrator
1. Choose **Administrator** from the main menu.
2. Add, update or remove products, update stock quantities, and view inventory by category.
3. Use **Update order status** to move an order to its next status.

### Input handling
Every prompt validates the input and asks again with a clear message, so invalid input never crashes the program.

## Billing calculation

The bill is calculated in five steps, in this order:

1. **Product total** = sum of (unit price × quantity)
2. **Discount** = category discount rate × product total, only if the product total is above LKR 10,000
3. **Delivery fee** is added (by category)
4. **Tax** = category tax rate × (product total − discount)
5. **Final payable** = (product total − discount) + delivery fee + tax

### Worked example

A Fruits order (delivery 350, discount 5%, tax 5%):

| Step | Calculation | Amount (LKR) |
|---|---|---|
| 1. Product total | 4,800 + 1,800 + 4,500 | 11,100.00 |
| 2. Discount | 11,100 is above 10,000, so 5% × 11,100 | −555.00 |
| 3. Delivery fee | Fruits | +350.00 |
| 4. Tax | 5% × (11,100 − 555) = 5% × 10,545 | +527.25 |
| 5. Final payable | 10,545 + 350 + 527.25 | **11,422.25** |

### Sample invoice

```text
========================================================================
                       FRESHMART INVOICE
========================================================================
Invoice No   : INV-ORD-001
Order No     : ORD-001
Order Date   : 2026-12-01 10:30
Status       : Placed

CUSTOMER DETAILS
  NIC        : 200012345678
  Name       : Nimal Perera
  Contact    : 0771234567
  Email      : nimal@mail.com
  Address    : 12 Galle Road, Colombo 03
  Delivery   : 2026-12-03, Morning (09:00 - 12:00)

PRODUCT DETAILS
------------------------------------------------------------------------
ID    Name              Category              Unit Price  Qty      Total
------------------------------------------------------------------------
F01   Apple (1kg)       Fruits                  1,200.00    4   4,800.00
F02   Banana (1kg)      Fruits                    600.00    3   1,800.00
F03   Mango (1kg)       Fruits                  1,500.00    3   4,500.00
------------------------------------------------------------------------
Product Total                                            LKR   11,100.00
Discount                                                 LKR     -555.00
Delivery Fee                                             LKR      350.00
Tax                                                      LKR      527.25
------------------------------------------------------------------------
FINAL PAYABLE AMOUNT                                     LKR   11,422.25
========================================================================
```

## Project structure

```
KU2703056_FreshMartSystem/
├── KU2703056_FreshMartSystem.sln
├── README.md
├── docs/                              Documentation files
└── FreshMartSystem/
    ├── KU2703056_Program.cs           Application entry point
    ├── FreshMart.ico                  Application icon
    ├── Config/
    │   ├── KU2703056_BusinessRules.cs     Discount threshold, low-stock limit, Table 1 lookup
    │   └── KU2703056_CategoryRule.cs      Rates for one category
    ├── Enums/
    │   ├── KU2703056_ProductCategory.cs
    │   ├── KU2703056_StockStatus.cs
    │   ├── KU2703056_OrderStatus.cs
    │   └── KU2703056_TimeSlot.cs
    ├── Models/
    │   ├── KU2703056_Product.cs
    │   ├── KU2703056_Customer.cs
    │   ├── KU2703056_Order.cs
    │   ├── KU2703056_OrderItem.cs
    │   └── KU2703056_Invoice.cs
    ├── Services/
    │   ├── KU2703056_ProductService.cs
    │   ├── KU2703056_CustomerService.cs
    │   ├── KU2703056_OrderService.cs
    │   └── KU2703056_BillingService.cs
    ├── Validators/
    │   ├── KU2703056_InputValidator.cs    Format checks (NIC, phone, email, ...)
    │   └── KU2703056_OrderValidator.cs    Order business rules
    ├── Menus/
    │   ├── KU2703056_BaseMenu.cs          Abstract parent menu
    │   ├── KU2703056_MainMenu.cs
    │   ├── KU2703056_AdminMenu.cs
    │   └── KU2703056_CustomerMenu.cs
    ├── Utilities/
    │   ├── KU2703056_ConsoleHelper.cs     Validated console input and messages
    │   ├── KU2703056_InvoicePrinter.cs
    │   └── KU2703056_ProductConsole.cs    Product table and category selection
    └── Data/
        └── KU2703056_SampleDataLoader.cs
```

## Design and OOP concepts

### Object-oriented programming
- **Encapsulation:** private setters and read-only collections. Stock can change only through `SetStockQuantity`, `ReduceStock` and `RestoreStock`, and an order's items are exposed as a read-only list.
- **Abstraction:** `KU2703056_BaseMenu` is an abstract class that defines what every menu must provide.
- **Inheritance:** `KU2703056_MainMenu`, `KU2703056_AdminMenu` and `KU2703056_CustomerMenu` extend `KU2703056_BaseMenu`.
- **Polymorphism:** each menu overrides `ShowOptions()` and `HandleChoice()`, while the shared `Run()` loop treats all menus the same way.
- **Association and composition:** an `Order` owns its `OrderItem` objects and refers to one `Customer`.

### Design principles and patterns
- **Single Responsibility Principle:** models hold data, services hold logic, validators check rules, menus talk to the user, and the printer displays invoices.
- **Template Method pattern:** `BaseMenu.Run()` fixes the menu loop, and the child menus supply the details.
- **Dependency injection:** services are created once in `Main` and passed through constructors, so no class creates its own dependencies.
- **Centralised business rules:** all rates and thresholds live in the `Config` layer, so a rule change touches one place.

## Data structures and algorithms

### Data structures

| Structure | Used for | Why |
|---|---|---|
| `Dictionary<string, KU2703056_Product>` | Products, keyed by Product ID | Instant lookup, and IDs cannot repeat |
| `Dictionary<string, KU2703056_Customer>` | Customers, keyed by NIC | Instant lookup, and an NIC cannot repeat |
| `Dictionary<category, KU2703056_CategoryRule>` | Table 1 rates | Direct lookup by category |
| `List<KU2703056_Order>` | All orders | Kept in the order they were placed |
| `List<KU2703056_OrderItem>` | Lines of one order | Small, ordered, read in sequence |

### Algorithms

| Algorithm | Where | How it works |
|---|---|---|
| Search | `ProductService.Search` | Direct lookup by Product ID, then a scan for names that contain the text (not case-sensitive) |
| Validation | `InputValidator` | Regular-expression pattern matching for NIC, name, phone and email |
| Order validation | `OrderValidator` | Ordered checks that stop at the first failure and return a clear message |
| Billing | `BillingService` | The fixed five-step calculation described above |
| Safe order placement | `OrderService.PlaceOrder` | All checks and stock checks run first, and stock changes only if everything passes |
| Browse and history | `ProductService`, `OrderService` | Filter by category or customer, then sort (products by ID, orders newest first) |

*Developed by Kiyas Mohommed (KU2703056) for CI6115 Programming III.*
