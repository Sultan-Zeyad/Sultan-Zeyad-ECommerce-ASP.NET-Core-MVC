using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shopping.Areas.Admin.Models;
using Shopping.Data;
using System;

namespace Shopping.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ShoppingDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashboardController(ShoppingDbContext context,
                                   UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var vm = new DashboardViewModel
            {
                TotalProducts = _context.Products.Count(),
                TotalOrders = _context.Orders.Count(),
                TotalUsers = _userManager.Users.Count(),
                TotalRevenue = _context.Orders.Sum(o => (decimal?)o.TotalPrice) ?? 0
            };

            return View(vm);
        }
    }
}