# Shangri-La Store (MAUI Offline Shopping App)

An offline shopping app built with .NET MAUI, **MVVM** and local **SQLite** storage (Assignment 11).

Flow: **Select Customer -> Product Catalogue -> Product Details (add to cart) -> Cart (remove / checkout)**

## ERD

![ERD](docs/ERD.png)

- A Customer has many CartItems and many Orders.
- A Category has many Products.
- A Product can be in many CartItems and many OrderItems.
- An Order has one or more OrderItems.

The classes in `Models/` match this ERD (same tables, columns, keys and types).
`StoreOrder` is the class for the `Order` table (renamed in code because `Order` is an SQL keyword).
`CartLine` is only a display row for the cart screen; it is not a table.

## Why does OrderItem store its own price?

A product's price can change after a customer buys it. If an OrderItem read the product's *current*
price, old orders would change retroactively and no longer match what the customer really paid.
`PriceAtPurchase` freezes the price at checkout, so order history stays correct.

## How the code is organised (MVVM)

| Folder | What it does |
|---|---|
| `Models/` | One class per table |
| `Services/` | `StoreDatabase` (all SQLite code), `AppSession` (selected customer/product) |
| `ViewModels/` | One view model per screen: logic, validation and commands. No UI code |
| `Views/` | XAML pages. They only bind to their view model |

- One shared `StoreDatabase` is created in `MauiProgram.cs` and injected into the view models.
- The database file and sample data (5 customers, 4 categories, 6 products) are created automatically on first launch.
- Checkout runs in one database transaction: either everything is saved or nothing is.
- The catalogue reloads every time it appears, so stock and cart count are refreshed after adding to the cart or checking out.

## Quick test checklist

1. Pick a customer -> catalogue shows their name and cart count.
2. Open a product, enter `0`, `abc`, `-1`, `2.5` -> each is rejected with a message.
3. Enter more than the stock -> rejected. Add 2, then try to add more than the remaining stock -> rejected.
4. Add the same product twice -> the cart shows one line with the combined quantity.
5. Remove a line -> the total updates.
6. Checkout with an empty cart -> not possible.
7. Checkout with items -> confirmation, cart cleared, catalogue stock reduced and cart count back to 0.

## Run

Open `BankingApp.csproj` in Visual Studio (.NET MAUI workload, .NET 10) and run the Android or Windows target.
If you change the database design during development, uninstall the app (or clear its data) so the database is recreated.
