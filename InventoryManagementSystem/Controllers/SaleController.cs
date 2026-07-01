using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Controllers
{
    public class SaleController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SaleController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Sales History
        public IActionResult Index()
        {
            var sales = _context.Sales
                                .Include(s => s.Product)
                                .Include(s => s.Customer)
                                .ToList();

            return View(sales);
        }

        // GET
        public IActionResult Create()
        {
            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "ProductName");

            ViewBag.Customers = new SelectList(
                _context.Customers,
                "CustomerId",
                "CustomerName");

            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Sale sale)
        {
            if (ModelState.IsValid)
            {
                var product = _context.Products
                                      .FirstOrDefault(p => p.ProductId == sale.ProductId);

                if (product == null)
                {
                    ModelState.AddModelError("", "Product not found.");
                }
                else if (product.Stock < sale.Quantity)
                {
                    ModelState.AddModelError("", "Not enough stock available.");
                }
                else
                {
                    product.Stock -= sale.Quantity;

                    _context.Products.Update(product);

                    _context.Sales.Add(sale);

                    _context.SaveChanges();

                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "ProductName",
                sale.ProductId);

            ViewBag.Customers = new SelectList(
                _context.Customers,
                "CustomerId",
                "CustomerName",
                sale.CustomerId);

            return View(sale);
        }
    }
}