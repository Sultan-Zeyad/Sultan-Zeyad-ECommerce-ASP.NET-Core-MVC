using Microsoft.AspNetCore.Mvc;
using Shopping.Data;
using Shopping.Models;
using System;

namespace Shopping.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ShoppingDbContext _context;

        public CategoryController(ShoppingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Categories.ToList());
        }

        // GET
        public IActionResult Create()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(category);

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }
    }
}
