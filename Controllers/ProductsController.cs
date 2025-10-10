using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WomenPreneur.Data;
using WomenPreneur.Models;

namespace WomenPreneur.Controllers
{
    public class ProductsController : Controller
    {
        private readonly WomenPreneurDbContext _context;

        public ProductsController(WomenPreneurDbContext context)
        {
            _context = context;
        }

        // GET: Products
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Index()
        {
            try
            {
                // Get all products with their owners
                var products = await _context.Products
                    .Include(p => p.User)
                    .ToListAsync();
                return View(products);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
                // Return empty list if there's an error
                return View(new List<Product>());
            }
        }

        // GET: Products/Public - Public product listing (requires registration)
        public IActionResult Public()
        {
            if (!User.Identity.IsAuthenticated)
            {
                TempData["Message"] = "Please register or login to browse our amazing products from women entrepreneurs!";
                return RedirectToAction("Register", "Account");
            }
            return RedirectToAction("Index");
        }

        // GET: Products/Dashboard - Dashboard for Entrepreneurs
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Dashboard()
        {
            // Get the current user's ID from claims
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(userIdClaim.Value);
            
            // Get products created by the current user
            var userProducts = await _context.Products
                .Where(p => p.UserId == userId)
                .ToListAsync();

            // Get recent orders for this entrepreneur's products
            var recentOrders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Buyer)
                .Where(o => o.OrderItems.Any(oi => oi.EntrepreneurId == userId))
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            // Get order statistics
            var totalOrders = await _context.Orders
                .Where(o => o.OrderItems.Any(oi => oi.EntrepreneurId == userId))
                .CountAsync();

            var pendingOrders = await _context.Orders
                .Where(o => o.OrderItems.Any(oi => oi.EntrepreneurId == userId) && o.Status == "Pending")
                .CountAsync();

            var totalRevenue = await _context.Orders
                .Where(o => o.OrderItems.Any(oi => oi.EntrepreneurId == userId))
                .SumAsync(o => o.OrderItems.Where(oi => oi.EntrepreneurId == userId).Sum(oi => oi.TotalPrice));

            ViewBag.RecentOrders = recentOrders;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.PendingOrders = pendingOrders;
            ViewBag.TotalRevenue = totalRevenue;

            return View(userProducts);
        }

        // GET: Products/Details/5
        [Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            // Get entrepreneur's success stories
            var entrepreneurStories = await _context.Stories
                .Where(s => s.UserId == product.UserId)
                .OrderByDescending(s => s.PublishedOn)
                .Take(3)
                .ToListAsync();

            ViewBag.EntrepreneurStories = entrepreneurStories;
            ViewBag.Entrepreneur = product.User;

            return View(product);
        }

        // GET: Products/Create
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Entrepreneur")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,ContactInfo,PhotoPath")] Product product, IFormFile imageFile, string photoPath)
        {
            // Debug logging
            Console.WriteLine($"Product Name: {product?.Name}");
            Console.WriteLine($"ImageFile: {imageFile?.FileName}");
            Console.WriteLine($"PhotoPath: {photoPath}");
            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
            
            // Custom validation: require either imageFile or photoPath
            if (imageFile == null && string.IsNullOrEmpty(photoPath))
            {
                ModelState.AddModelError("PhotoPath", "Please either upload an image file or enter an image URL.");
            }
            else
            {
                // Clear PhotoPath validation error if we have either file or URL
                ModelState.Remove("PhotoPath");
            }
            
            // Remove User field from validation since it's not bound from form
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Create uploads directory if it doesn't exist
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generate unique filename
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    
                    // Save the file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    // Update product with image information
                    product.PhotoPath = $"/images/products/{fileName}";
                }
                else if (!string.IsNullOrEmpty(photoPath))
                {
                    // Use the provided URL
                    product.PhotoPath = photoPath;
                }

                // Get the current user's ID from claims
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null)
                {
                    product.UserId = int.Parse(userIdClaim.Value);
                }
                else
                {
                    // If no user is logged in, set to null (this shouldn't happen with [Authorize])
                    product.UserId = null;
                }
                
                try
                {
                    _context.Add(product);
                    await _context.SaveChangesAsync();
                    Console.WriteLine("Product saved successfully!");
                    return RedirectToAction(nameof(Dashboard));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving product: {ex.Message}");
                    ModelState.AddModelError("", "An error occurred while saving the product. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("ModelState is invalid:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Error: {error.ErrorMessage}");
                }
            }
            return View(product);
        }

        // GET: Products/Edit/5
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Check if current user owns this product
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != product.UserId?.ToString())
            {
                return Forbid(); // User doesn't own this product
            }

            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,PhotoPath,ContactInfo")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            // Check if current user owns this product
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null || currentUserId != existingProduct.UserId?.ToString())
            {
                return Forbid(); // User doesn't own this product
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Update the existing tracked entity instead of using _context.Update()
                    existingProduct.Name = product.Name;
                    existingProduct.Description = product.Description;
                    existingProduct.Price = product.Price;
                    existingProduct.PhotoPath = product.PhotoPath;
                    existingProduct.ContactInfo = product.ContactInfo;
                    
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Product updated successfully!";
                    return RedirectToAction(nameof(Dashboard));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(product);
        }

        // GET: Products/Delete/5
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            // Check if current user owns this product
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != product.UserId?.ToString())
            {
                return Forbid(); // User doesn't own this product
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // Check if current user owns this product
                var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (currentUserId != product.UserId?.ToString())
                {
                    return Forbid(); // User doesn't own this product
                }

                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
