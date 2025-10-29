using System.ComponentModel.DataAnnotations;

namespace CoffeShop.PointOfSale.CRUD.Models;

internal class Category
{
    public int Id { get; set; }
    public string Name { get; set; }

    public List<Product> Products { get; set; }
}
