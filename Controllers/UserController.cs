using Microsoft.AspNetCore.Mvc;
using Shopping.Data;
using Shopping.Models;
using System;

namespace Shopping.Controllers
{
    public class UserController : Controller
    {
        private readonly ShoppingDbContext _context;

        public UserController(ShoppingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Users.ToList());
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(user);
        }
    }
}
