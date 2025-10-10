using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WomenPreneur.Data;
using WomenPreneur.Models;
using WomenPreneur.Services;
using System.Security.Claims;

namespace WomenPreneur.Controllers
{
    public class OrdersController : Controller
    {
        private readonly WomenPreneurDbContext _context;
        private readonly IEmailNotificationService _emailService;

        public OrdersController(WomenPreneurDbContext context, IEmailNotificationService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: Orders - For buyers to view their orders
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.BuyerId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // GET: Orders/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.User)
                .FirstOrDefaultAsync(o => o.Id == id && o.BuyerId == userId);

            if (order == null) return NotFound();

            return View(order);
        }

        // GET: Orders/Checkout
        [Authorize]
        public IActionResult Checkout()
        {
            var cart = GetShoppingCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index", "Products");
            }

            ViewBag.Cart = cart;
            return View(new Order());
        }

        // POST: Orders/Checkout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = GetShoppingCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index", "Products");
            }

            // Remove OrderNumber from validation since it's generated automatically
            ModelState.Remove("OrderNumber");
            ModelState.Remove("OrderDate");
            ModelState.Remove("BuyerId");
            ModelState.Remove("Status");
            ModelState.Remove("PaymentStatus");
            ModelState.Remove("TotalAmount");

            if (ModelState.IsValid)
            {
                // Generate order number
                order.OrderNumber = GenerateOrderNumber();
                order.OrderDate = DateTime.Now;
                order.BuyerId = GetCurrentUserId();
                order.Status = "Pending";
                order.PaymentStatus = "Pending";
                order.TotalAmount = cart.Sum(item => item.TotalPrice);

                // Create order items
                var orderItems = cart.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price,
                    TotalPrice = item.TotalPrice,
                    EntrepreneurId = _context.Products
                        .Where(p => p.Id == item.ProductId)
                        .Select(p => p.UserId)
                        .FirstOrDefault()
                }).ToList();

                order.OrderItems = orderItems;

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Notify entrepreneurs about the new order
                await NotifyEntrepreneurs(order);

                // Clear shopping cart
                ClearShoppingCart();

                TempData["Success"] = "Order placed successfully! Order Number: " + order.OrderNumber;
                return RedirectToAction("Details", new { id = order.Id });
            }

            return View(order);
        }

        // GET: Orders/MyOrders - For entrepreneurs to view orders of their products
        [Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> MyOrders()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Buyer)
                .Where(o => o.OrderItems.Any(oi => oi.EntrepreneurId == userId))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.CurrentUserId = userId;
            return View(orders);
        }

        // POST: Orders/UpdateStatus
        [HttpPost]
        [Authorize(Roles = "Entrepreneur")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Account");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && 
                    o.OrderItems.Any(oi => oi.EntrepreneurId == userId));

            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Order status updated successfully!";
            return RedirectToAction("MyOrders");
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : null;
        }

        private List<ShoppingCartItem> GetShoppingCart()
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            if (string.IsNullOrEmpty(cartJson))
                return new List<ShoppingCartItem>();
                
            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true
            };
            
            return System.Text.Json.JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson, options) ?? new List<ShoppingCartItem>();
        }

        private void SaveShoppingCart(List<ShoppingCartItem> cart)
        {
            var options = new System.Text.Json.JsonSerializerOptions
            {
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
                WriteIndented = true
            };
            
            var cartJson = System.Text.Json.JsonSerializer.Serialize(cart, options);
            HttpContext.Session.SetString("ShoppingCart", cartJson);
        }

        private void ClearShoppingCart()
        {
            HttpContext.Session.Remove("ShoppingCart");
        }

        private string GenerateOrderNumber()
        {
            return "WP" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private async Task NotifyEntrepreneurs(Order order)
        {
            try
            {
                // Get unique entrepreneurs from order items with their details
                var entrepreneurs = await _context.Users
                    .Where(u => order.OrderItems.Any(oi => oi.EntrepreneurId == u.Id))
                    .ToListAsync();

                foreach (var entrepreneur in entrepreneurs)
                {
                    // Send email notification
                    await _emailService.SendOrderNotificationAsync(
                        entrepreneur.Email,
                        order.OrderNumber,
                        order.CustomerName,
                        order.TotalAmount
                    );

                    // Store notification in session for UI
                    var notificationKey = $"NewOrder_{entrepreneur.Id}_{order.Id}";
                    HttpContext.Session.SetString(notificationKey, $"New order #{order.OrderNumber} received!");
                }

                Console.WriteLine($"Order #{order.OrderNumber} placed - Notified {entrepreneurs.Count} entrepreneurs via email");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error notifying entrepreneurs: {ex.Message}");
            }
        }

        // GET: Orders/GetPendingCount - Get count of pending orders for current entrepreneur
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPendingCount()
        {
            if (!User.IsInRole("Entrepreneur"))
            {
                return Json(0);
            }

            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Json(0);
            }

            int userId = int.Parse(userIdClaim.Value);
            
            var pendingCount = await _context.Orders
                .Where(o => o.OrderItems.Any(oi => oi.EntrepreneurId == userId) && o.Status == "Pending")
                .CountAsync();

            return Json(pendingCount);
        }
    }
}
