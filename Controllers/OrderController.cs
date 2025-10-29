using CoffeShop.PointOfSale.CRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeShop.PointOfSale.CRUD.Controllers;

internal class OrderController
{
    internal static void AddOrder(List<OrderProduct> orders)
    {
        using var db = new ProductsContext();
        db.OrderProducts.AddRange(orders);
        db.SaveChanges();
    }

    internal static List<Order> GetOrders()
    {
        using var db = new ProductsContext();
        var ordersList = db.Orders
            .Include(o=>o.OrderProducts)
            .ThenInclude(op => op.Product)
            .ThenInclude(p => p.Category)
            .ToList();
        return ordersList;
    }
}
