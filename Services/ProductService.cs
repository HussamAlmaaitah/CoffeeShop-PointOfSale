using CoffeShop.PointOfSale.CRUD.Controllers;
using CoffeShop.PointOfSale.CRUD.Models;
using Spectre.Console;

namespace CoffeShop.PointOfSale.CRUD.Services;

internal class ProductService
{
    internal static void InsertProduct()
    {
        var product = new Product();
        product.Name = AnsiConsole.Ask<string>("Enter product name:");
        product.Price = AnsiConsole.Ask<decimal>("product's price:");
        product.CategoryId = CategoryService.GetCategoryOptionInput().Id;
        ProductController.AddProduct(product);
    }
    internal static void DeleteProduct()
    {
        var product = GetProductOptionInput();
        ProductController.DeleteProduct(product);
    }

    internal static void GetAllProducts()
    {
        var products = ProductController.GetProducts();
        UserInterface.ShowProductsTable(products);
    }

    internal static void GetProduct()
    {
        var product = GetProductOptionInput();
        UserInterface.ShowProduct(product);

    }


     internal static  Product GetProductOptionInput()
    {
        var products = ProductController.GetProducts();
        var productsArray = products.Select(x => x.Name).ToArray();
        var option = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Choose product:")
            .AddChoices(productsArray)
        );
        var id = products.Single(x => x.Name == option).ProductId;
        var product = ProductController.GetProductById(id);
        return product;
    }
    internal static void UpdateProduct()
    {
        var product = GetProductOptionInput();
        product.Name = AnsiConsole.Confirm("Update name?")
            ? AnsiConsole.Ask<string>("Enter new product name:")
            : product.Name;
        product.Price = AnsiConsole.Confirm("Update Price?")
            ? AnsiConsole.Ask<decimal>("Enter new product Price:")
            : product.Price;
        if (AnsiConsole.Confirm("Update Category?"))
        {
            var category = CategoryService.GetCategoryOptionInput();
            product.Category = category;
               product.CategoryId = category.Id;
        }
        ProductController.UpdateProduct(product);
    }

}
