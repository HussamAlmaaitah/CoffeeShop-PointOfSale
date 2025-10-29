using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeShop.PointOfSale.CRUD
{
    internal class Enums
    {
        internal enum MainMenuOptions
        {
            ManageCategories,
            ManageProducts,
            ManageOrders,
            GenerateReport,
            Quit
        }
        internal enum CategoryMenu
        {
            AddCategory,
            DeleteCategory,
            UpdateCategory,
            ViewAllCategories,
            ViewCategory,
            GoBack

        }
        internal enum ProductMenu
        {

            AddProduct,
            DeleteProduct,
            UpdateProduct,
            ViewProduct,
            ViewAllProducts,
            GoBack

        }

        internal enum OrderMenu
        {
            AddOrder,
            GetOrders,
            GetOrder,
            GoBack
        }

    }
}
