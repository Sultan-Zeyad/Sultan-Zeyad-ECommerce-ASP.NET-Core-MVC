using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using Shopping.Models;
using System;

namespace Shopping.Controllers
{
    public class ProductController : Controller
    {

        private readonly ShoppingDbContext _context;

        public ProductController(ShoppingDbContext context)
        {
            _context = context;
        }


        // Display All Products
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // Display Single Product
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // Create Page for Product
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        // Save New Product
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Add(product);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.ToList();

            return View(product);
        }

        // Edit Product Page
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        // Save Edit Product
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
            ViewBag.Categories = _context.Categories.ToList();
            return RedirectToAction("Index");
        }

        // Delete Product
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Search for Product
        public IActionResult Search(string searchTerm)
        {
            var products = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products
                    .Where(p => p.Name.Contains(searchTerm));
            }

            return View("Index", products.ToList());
        }


        // Filter By Category
        public IActionResult ByCategory(int id)
        {
            var products = _context.Products
                .Where(p => p.CategoryId == id)
                .ToList();

            return View("Index", products);
        }
    }
}
