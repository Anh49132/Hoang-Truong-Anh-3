using Hoàng_Trường_Anh_3.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hoàng_Trường_Anh_3.Controllers
{
    public class ProductController : Controller
    {

        private static List<Product> _products = new List<Product>
{
            new Product { Id = 1, Name = "Laptop", Price = 1500, Description =" laptop" },
            new Product { Id = 2, Name = "Mouse", Price = 25, Description ="Chuột" },
            new Product { Id = 3, Name = "Keyboard", Price = 50, Description ="Bàn Phím" }
        };

        public IActionResult Index()
        {
            return View(_products);
        }
        public IActionResult Details(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return View(product);

        }
        public IActionResult Edit(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return View(product);

        }
        [HttpPost]

        public IActionResult Edit(Product updatedProduct)
        {
            var product = _products.FirstOrDefault(p => p.Id ==
           updatedProduct.Id);
            if (product == null)
                return NotFound();
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product newproduct)
        {
            _products.Add(newproduct);
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();
            return View();
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
