using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeShop.PointOfSale.CRUD.Models;

internal class Order
{
    public int Id { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedData { get; set; }
    public ICollection<OrderProduct> OrderProducts { get; set; }
}
