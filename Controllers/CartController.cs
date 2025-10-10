using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenPreneur.Data;
using WomenPreneur.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WomenPreneur.Controllers
{
    public class CartController : Controller
    {
        private readonly WomenPreneurDbContext _context;

        public CartController(WomenPreneurDbContext context)
        {
            _context = context;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            var cart = GetShoppingCart();
            // Populate product details for display
            foreach (var item in cart)
            {
                item.Product = await _context.Products
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p => p.Id == item.ProductId) ?? new Product();
            }
            return View(cart);
        }

        // POST: Cart/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p => p.Id == productId);

                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found!" });
                }

                var cart = GetShoppingCart();
                var existingItem = cart.FirstOrDefault(item => item.ProductId == productId);

                if (existingItem != null)
                {
                    existingItem.Quantity += quantity;
                }
                else
                {
                    cart.Add(new ShoppingCartItem
                    {
                        ProductId = product.Id,
                        Product = product,
                        Quantity = quantity
                    });
                }

                SaveShoppingCart(cart);
                return Json(new { success = true, message = "Product added to cart!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to add item to cart: " + ex.Message });
            }
        }

        // POST: Cart/Update
        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            var cart = GetShoppingCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
                SaveShoppingCart(cart);
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/Remove
        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetShoppingCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
                SaveShoppingCart(cart);
                TempData["Success"] = "Product removed from cart!";
            }

            return RedirectToAction("Index");
        }

        // POST: Cart/Clear
        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("ShoppingCart");
            TempData["Success"] = "Cart cleared!";
            return RedirectToAction("Index");
        }

        private List<ShoppingCartItem> GetShoppingCart()
        {
            var cartJson = HttpContext.Session.GetString("ShoppingCart");
            if (string.IsNullOrEmpty(cartJson))
                return new List<ShoppingCartItem>();
                
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };
            
            return JsonSerializer.Deserialize<List<ShoppingCartItem>>(cartJson, options) ?? new List<ShoppingCartItem>();
        }

        private void SaveShoppingCart(List<ShoppingCartItem> cart)
        {
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };
            
            var cartJson = JsonSerializer.Serialize(cart, options);
            HttpContext.Session.SetString("ShoppingCart", cartJson);
        }
    }
}
