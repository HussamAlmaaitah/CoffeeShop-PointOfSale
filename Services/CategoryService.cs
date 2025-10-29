using System.Collections;
using CoffeShop.PointOfSale.CRUD.Controllers;
using CoffeShop.PointOfSale.CRUD.Models;
using Spectre.Console;

namespace CoffeShop.PointOfSale.CRUD.Services;

internal class CategoryService
{
    internal static void InsertCategory()
    {
        var category = new Category();
        category.Name=AnsiConsole.Ask<string>("Enter category name:");
        CategoryController.AddCategory(category);

    }

    internal static void GetCategories()
    {
        var categories=CategoryController.GetCategories();
        UserInterface.ShowCategoriesTable(categories);

    }

    internal static void DeleteCategories()
    {
        var category = GetCategoryOptionInput();
        CategoryController.DeleteCategory(category);
    }


    static internal Category GetCategoryOptionInput()
    {
        var categories = CategoryController.GetCategories();
        var categorysArray = categories.Select(x => x.Name).ToArray();
        var option = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
            .Title("Choose Category:")
            .AddChoices(categorysArray)
        );
        var category = categories.Single(x => x.Name == option);
        return category;
    }


    internal static void UpdateCategory()
    {
        var category = GetCategoryOptionInput();
        category.Name = AnsiConsole.Ask<string>("Enter new Category name:");

        CategoryController.UpdateCategory(category);
    }
    internal static void GetCategory() 
    {
        var category = GetCategoryOptionInput();
        UserInterface.ShowCategory(category);
    }
}
