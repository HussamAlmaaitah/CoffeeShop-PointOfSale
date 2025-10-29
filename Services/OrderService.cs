using CoffeShop.PointOfSale.CRUD.Controllers;
using CoffeShop.PointOfSale.CRUD.Models;
using CoffeShop.PointOfSale.CRUD.Models.Dtos;
using Spectre.Console;

namespace CoffeShop.PointOfSale.CRUD.Services;

internal class OrderService
{
    internal static void InsertOrder()
    {
        var orderProducts= GetProductsForOrder();
        OrderController.AddOrder(orderProducts);
    }

    private static List<OrderProduct> GetProductsForOrder()
    {
        var products= new List<OrderProduct>();
        var order = new Order
        {
            CreatedData = DateTime.Now
        };
        bool isOrderFinished = false;
        while (!isOrderFinished) 
        {
            var product = ProductService.GetProductOptionInput();
            var quantity = AnsiConsole.Ask<int>($"How many?");
            order.TotalPrice=order.TotalPrice + (product.Price * quantity);

            products.Add(new OrderProduct
            {
                Order = order,
                ProductId = product.ProductId,
                Quantity = quantity
            });
            isOrderFinished = !AnsiConsole.Confirm("Add more products to the order?");

        }
        return products;
    }

    internal static void GetOrders()
    {
        var orders = OrderController.GetOrders();
        UserInterface.ShowOrdersTable(orders);
    }

    internal static void GetOrder() 
    {
        var order = GetOrderOptionInput();
        var products = order.OrderProducts.Select(x =>new ProductForOrderViewDTO 
        {
            Id=x.ProductId,
            Name = x.Product.Name,
            CategoryName = x.Product.Category.Name,
            Quantity = x.Quantity,
            Price = x.Product.Price,
            TotalPrice = x.Product.Price * x.Quantity
        }).
        ToList();
        UserInterface.ShowOrder(order);
        UserInterface.ShowProductsForOrderTable(products);

    }

    private static Order GetOrderOptionInput()
    {
        var orders = OrderController.GetOrders();
        var orderArray = orders.Select(x => $"{x.Id}.{x.CreatedData} - {x.TotalPrice}").ToArray();
        var option = AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title("Choose Order")
            .AddChoices(orderArray));
        var idArray = option.Split('.');
        var order = orders.Single(x => x.Id == Int32.Parse(idArray[0]));

        return order;

    }
}
