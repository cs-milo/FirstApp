using Microsoft.AspNetCore.Mvc;
using FirstApp.Models;

namespace FirstApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;

        private static readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Keyboard", Price = 39.99m, Category = "Accessories" },
            new Product { Id = 2, Name = "Mouse", Price = 24.99m, Category = "Accessories" },
            new Product { Id = 3, Name = "Monitor", Price = 149.99m, Category = "Display" }
        };

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            _logger.LogInformation("Index requested. Returning {Count} products.", _products.Count);
            return View(_products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            _logger.LogDebug("Rendering Create form.");
            return View(new Product());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Create attempted with invalid model.");
                return View(product);
            }

            product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
            _products.Add(product);
            _logger.LogInformation("Product added: {@Product}", product);

            TempData["Message"] = $"Added '{product.Name}'!";
            return RedirectToAction(nameof(Index));
        }
    }
}
