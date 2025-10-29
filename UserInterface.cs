using Spectre.Console;
using CoffeShop.PointOfSale.CRUD.Models;
using static CoffeShop.PointOfSale.CRUD.Enums;
using CoffeShop.PointOfSale.CRUD.Services;
using CoffeShop.PointOfSale.CRUD.Models.Dtos;

namespace CoffeShop.PointOfSale.CRUD;

internal class UserInterface
{
    static internal void MainMenu() 
    {
        var isAppRunning = true;
        while (isAppRunning)
        {
            Console.Clear();
            var option = AnsiConsole.Prompt(
            new SelectionPrompt<MainMenuOptions>()
            .Title("what would you like to do?").
             AddChoices(
                MainMenuOptions.ManageCategories,
                MainMenuOptions.ManageProducts,
                MainMenuOptions.ManageOrders,
                MainMenuOptions.GenerateReport,
                MainMenuOptions.Quit
                ));
            switch (option)
            {
                case MainMenuOptions.ManageCategories:
                    CategoriesMenu();
                    break;
                case MainMenuOptions.ManageProducts:
                    ProductsMenu();
                    break;
                case MainMenuOptions.ManageOrders:
                    OrdersMenu();
                    break;
                case MainMenuOptions.GenerateReport:
                    ReportService.CreateMonthlyReport();
                    break;
                case MainMenuOptions.Quit:
                    Console.WriteLine("Goodbye!");
                    isAppRunning = false;
                    break;

            }

        }
    }

    static internal void CategoriesMenu()
    {
        var isInCategoriesMenu = true;
        while (isInCategoriesMenu)
        {
            Console.Clear();
            var option = AnsiConsole.Prompt(
            new SelectionPrompt<CategoryMenu>()
            .Title("Category Management - choose an option:")
            .AddChoices(
                CategoryMenu.AddCategory,
                CategoryMenu.DeleteCategory,
                CategoryMenu.UpdateCategory,
                CategoryMenu.ViewAllCategories,
                CategoryMenu.ViewCategory,
                CategoryMenu.GoBack
                ));
            switch (option)
            {
                case CategoryMenu.AddCategory:
                    CategoryService.InsertCategory();
                    break;
                case CategoryMenu.DeleteCategory:
                    CategoryService.DeleteCategories();
                    break;
                case CategoryMenu.UpdateCategory:
                    CategoryService.UpdateCategory();
                    break;
                case CategoryMenu.ViewAllCategories:
                    CategoryService.GetCategories();
                    break;
                case CategoryMenu.ViewCategory:
                    CategoryService.GetCategory();
                    break;
                case CategoryMenu.GoBack:
                    isInCategoriesMenu = false;
                    break;

            }

        }
    }

    static internal void ProductsMenu()
    {
        var isInProductsMenu = true;
        while (isInProductsMenu)
        {
            Console.Clear();
            var option = AnsiConsole.Prompt(
            new SelectionPrompt<ProductMenu>()
            .Title("Product Management - choose an option:")
            .AddChoices(
                ProductMenu.AddProduct,
                ProductMenu.DeleteProduct,
                ProductMenu.UpdateProduct,
                ProductMenu.ViewAllProducts,
                ProductMenu.ViewProduct,
                ProductMenu.GoBack
                ));
            switch (option)
            {
                case ProductMenu.AddProduct:
                    ProductService.InsertProduct();
                    break;
                case ProductMenu.DeleteProduct:
                    ProductService.DeleteProduct();
                    break;
                case ProductMenu.UpdateProduct:
                    ProductService.UpdateProduct();
                    break;
                case ProductMenu.ViewAllProducts:
                    ProductService.GetAllProducts();
                    break;
                case ProductMenu.ViewProduct:
                    ProductService.GetProduct();
                    break;
                case ProductMenu.GoBack:
                    isInProductsMenu = false;
                    break;

            }

        }
    }
    static internal void OrdersMenu() 
    {
        var isOrderMenuRunning = true;
        while (isOrderMenuRunning)
        {
            Console.Clear();
            var option = AnsiConsole.Prompt(
            new SelectionPrompt<OrderMenu>()
            .Title("Orders Menu")
            .AddChoices(
                OrderMenu.AddOrder,
                OrderMenu.GetOrders,
                OrderMenu.GetOrder,
                OrderMenu.GoBack
                ));
            switch (option)
            {
                case OrderMenu.AddOrder:
                    OrderService.InsertOrder();
                    break;
                case OrderMenu.GetOrders:
                    OrderService.GetOrders();
                    break;
                case OrderMenu.GetOrder:
                    OrderService.GetOrder();
                    break;
                case OrderMenu.GoBack:
                    isOrderMenuRunning = false;
                    break;

            }
        }
    }
    static internal void ShowProductsTable(List<Product> products)
    {
        var table = new Table();
        table.AddColumn("Id");
        table.AddColumn("Name");
        table.AddColumn("Price");
        table.AddColumn("Category");
        foreach (var product in products)
        {
            table.AddRow(product.ProductId.ToString()
                        ,product.Name
                        ,product.Price.ToString()
                        ,product.Category.Name

                        );
        }
        AnsiConsole.Write(table);
        Console.WriteLine("Enter any key to continue");
        Console.ReadLine();

    }

    internal static void ShowProduct(Product product)
    {
        var panel = new Panel($@"Id: {product.ProductId}
Name: {product.Name}
Category: {product.Category.Name}");
        panel.Header = new PanelHeader("Product info");
        panel.Padding = new Padding(2, 2,2,2);
        AnsiConsole.Write(panel);

        Console.WriteLine("Enter any key to continue");
        Console.ReadLine();

    }

    internal static void ShowCategoriesTable(List<Category> categories)
    {
        var table = new Table();
        table.AddColumn("Id");
        table.AddColumn("Name");
        foreach (var category in categories)
        {
            table.AddRow(category.Id.ToString()
                        , category.Name);
        }
        AnsiConsole.Write(table);
        Console.WriteLine("Enter any key to continue");
        Console.ReadLine();
        Console.Clear();
    }

    internal static void ShowCategory(Category category)
    {
        var panel = new Panel($@"Id: {category. Id}
Name: {category.Name}
Category: {category.Products.Count}");
        panel.Header = new PanelHeader($"{category.Name}");
        panel.Padding = new Padding(2, 2, 2, 2);
        AnsiConsole.Write(panel);

        ShowProductsTable(category.Products);

        Console.WriteLine("Enter any key to continue");
        Console.ReadLine();
    }

    internal static void ShowOrdersTable(List<Order> orders)
    {

        var table = new Table();
        table.AddColumn("Id");
        table.AddColumn("Date");
        table.AddColumn("Count");
        table.AddColumn("Total Price");
        foreach (Order order in orders)
        {
            table.AddRow(order.Id.ToString()
                        , order.CreatedData.ToString()
                        , order.OrderProducts.Sum(x=>x.Quantity).ToString()
                        , order.TotalPrice.ToString()
                        );
        }
        AnsiConsole.Write(table);
        Console.WriteLine("Enter any key to continue");
        Console.ReadLine();
        Console.Clear();

    }

    internal static void ShowOrder(Order order)
    {
        var panel = new Panel($@"Id: {order.Id}
Date: {order.CreatedData}
Product Count: {order.OrderProducts.Sum(x => x.Quantity)}");
        panel.Header = new PanelHeader($"Order #{order.Id}");
        panel.Padding = new Padding(2, 2, 2, 2);

        AnsiConsole.Write(panel);
    }

    internal static void ShowProductsForOrderTable(List<ProductForOrderViewDTO> products)
    {
        var table = new Table();
        table.AddColumn("Id");
        table.AddColumn("Name");
        table.AddColumn("Category");
        table.AddColumn("Price");
        table.AddColumn("Quantity");
        table.AddColumn("Total Price");

        foreach (var product in products)
        {
            table.AddRow(
                product.Id.ToString(),
                product.Name,
                product.CategoryName,
                product.Price.ToString(),
                product.Quantity.ToString(),
                product.TotalPrice.ToString()
                );
        }

        AnsiConsole.Write(table);

        Console.WriteLine("Press Any Key to Return to Menu");
        Console.ReadLine();
        Console.Clear();
    }

    internal static void ShowReportByMonth(List<MontlyReportDTO> report)
    {
        var table = new Table();
        table.AddColumn("Month");
        table.AddColumn("Total Quantity");
        table.AddColumn("Total Sales");

        foreach (var item in report)
        {
            table.AddRow(
                item.Month,
                item.TotalQuantity.ToString(),
                item.TotalPrice.ToString()
                );
        }

        AnsiConsole.Write(table);
        Console.ReadLine();

    }
}
