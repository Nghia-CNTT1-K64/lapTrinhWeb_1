using Microsoft.AspNetCore.Mvc;

namespace MvcDemoApp.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult List()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Cơ Bida", Price = 150000 },
                new { Id = 2, Name = "Phấn cơ", Price = 20000 },
                new { Id = 3, Name = "Găng tay", Price = 50000 }
            };
            return View(products);
        }

        public IActionResult Detail(int id = 1)
        {
            var product = new { Id = id, Name = $"Sản phẩm #{id}", Price = 123456 };
            return View(product);
        }
    }
}