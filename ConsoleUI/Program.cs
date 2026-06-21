using Business.Abstract;
using Business.Concrete;
using DataAccess.Concrete.EntityFramework;
using DataAccess.Concrete.InMemory;
using Entities.Concrete;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            ProductTest();
            //CategoryTest();
            //OrderTest();
        }

        private static void OrderTest()
        {
            IOrderService orderService = new OrderManager(new EfOrderDal());
            var orders = orderService.GetAll();

            foreach (var order in orders)
            {
                Console.WriteLine(order.OrderId);
            }
        }

        private static void CategoryTest()
        {
            ICategoryService categoryService = new CategoryManager(new EfCategoryDal());
            var categories = categoryService.GetAll().Data;

            foreach(var category in categories)
            {
                Console.WriteLine(category.CategoryName);
            }
        }

        private static void ProductTest()
        {
            IProductService productService = new ProductManager(new EfProductDal(), new CategoryManager(new EfCategoryDal()));
            //var products = productService.GetByUnitPrice(40, 100);
            var result = productService.GetProductDetails();

            if (result.Success)
            {
                foreach (var product in result.Data)
                {
                    Console.WriteLine(product.ProductName + " | " + product.CategoryName);
                }
            }
            else
            {
                Console.WriteLine(result.Message);
            }
        }
    }
}