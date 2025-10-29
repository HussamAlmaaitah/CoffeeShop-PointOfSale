using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoffeShop.PointOfSale.CRUD.Controllers;
using CoffeShop.PointOfSale.CRUD.Models.Dtos;

namespace CoffeShop.PointOfSale.CRUD.Services;

internal class ReportService
{
    internal static void CreateMonthlyReport()
    {
        var orders = OrderController.GetOrders();

        var report = orders.GroupBy(x => new
        {
            x.CreatedData.Month,
            x.CreatedData.Year,
        })
           .Select(grp => new MontlyReportDTO 
           {
               Month = $"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(grp.Key.Month)}/{grp.Key.Year}",
               TotalPrice = grp.Sum(x => x.TotalPrice),
               TotalQuantity = grp.Sum(x => x.OrderProducts.Sum(x => x.Quantity))
           })
           .ToList();
        UserInterface.ShowReportByMonth(report);
    }
}
