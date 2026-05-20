using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Shopping.Data;
using Shopping.Models;
using System;
using System.Security.Claims;


namespace Shopping.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ShoppingDbContext _context;

        public CartController(ShoppingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cart = _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CartItems = new List<CartItem>()
                };
            }

            return View(cart);
        }



        public IActionResult AddToCart(int productId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var cart = _context.Carts
            .FirstOrDefault(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart
            {
                UserId = userId
            };

            _context.Carts.Add(cart);
            _context.SaveChanges();
        }

        var cartItem = _context.CartItems
            .FirstOrDefault(c => c.ProductId == productId && c.CartId == cart.Id);

        if (cartItem != null)
        {
            cartItem.Quantity++;
        }
        else
        {
            cartItem = new CartItem
            {
                ProductId = productId,
                CartId = cart.Id,
                Quantity = 1
            };

            _context.CartItems.Add(cartItem);
        }

        _context.SaveChanges();

        return RedirectToAction("Index", "Cart");
    }



    public IActionResult Increase(int id)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                item.Quantity++;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Decrease(int id)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                item.Quantity--;

                // if Quantity = 0 remove product
                if (item.Quantity <= 0)
                {
                    _context.CartItems.Remove(item);
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }


        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }


        public IActionResult Checkout()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cart = _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
                return RedirectToAction("Index");

            // إنشاء Order
            var order = new Order
            {
                UserId = userId,  
                OrderDate = DateTime.Now,
                TotalPrice = 0
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                };

                order.TotalPrice += item.Product.Price * item.Quantity;

                _context.OrderItems.Add(orderItem);
            }

            _context.SaveChanges();

            _context.CartItems.RemoveRange(cart.CartItems);
            _context.SaveChanges();

            return RedirectToAction("Index", "Order");
        }
    }
}
