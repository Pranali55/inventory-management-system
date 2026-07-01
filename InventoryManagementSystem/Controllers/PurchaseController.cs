using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Controllers
{
    public class PurchaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Purchase History
        public IActionResult Index()
        {
            var purchases = _context.Purchases
                                    .Include(p => p.Product)
                                    .Include(p => p.Supplier)
                                    .ToList();

            return View(purchases);
        }

        // GET: Purchase/Create
        public IActionResult Create()
        {
            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "ProductName");

            ViewBag.Suppliers = new SelectList(
                _context.Suppliers,
                "SupplierId",
                "SupplierName");

            return View();
        }

        // POST: Purchase/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Purchase purchase)
        {
            if (ModelState.IsValid)
            {
                // Save Purchase
                _context.Purchases.Add(purchase);

                // Update Product Stock
                var product = _context.Products
                                      .FirstOrDefault(p => p.ProductId == purchase.ProductId);

                if (product != null)
                {
                    product.Stock += purchase.Quantity;

                    _context.Products.Update(product);
                }

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Products = new SelectList(
                _context.Products,
                "ProductId",
                "ProductName",
                purchase.ProductId);

            ViewBag.Suppliers = new SelectList(
                _context.Suppliers,
                "SupplierId",
                "SupplierName",
                purchase.SupplierId);

            return View(purchase);
        }
    }
}