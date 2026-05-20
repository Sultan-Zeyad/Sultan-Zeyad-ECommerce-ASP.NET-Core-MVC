using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shopping.Data;
using System;
using System.Security.Claims;

namespace Shopping.Controllers
{
    public class OrderController : Controller
    {
        private readonly ShoppingDbContext _context;
        public OrderController(ShoppingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var orders = _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .ToList();

            return View(orders);
        }
    }
}
