// See https://aka.ms/new-console-template for more information
using CoffeShop.PointOfSale.CRUD;
using Spectre.Console;

var context = new ProductsContext();
context.Database.EnsureDeleted();
context.Database.EnsureCreated();

UserInterface.MainMenu();





