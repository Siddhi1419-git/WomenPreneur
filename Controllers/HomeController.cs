using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenPreneur.Data;
using WomenPreneur.Models;

namespace WomenPreneur.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly WomenPreneurDbContext _context;

        public HomeController(ILogger<HomeController> logger, WomenPreneurDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Get featured success stories for the homepage
                var successStories = await _context.Stories
                    .Include(s => s.User)
                    .OrderByDescending(s => s.PublishedOn)
                    .Take(6)
                    .ToListAsync();

                // Get featured products
                var featuredProducts = await _context.Products
                    .Include(p => p.User)
                    .OrderByDescending(p => p.Id)
                    .Take(8)
                    .ToListAsync();

                ViewBag.SuccessStories = successStories;
                ViewBag.FeaturedProducts = featuredProducts;
            }
            catch (Exception ex)
            {
                // Log the exception (in a real app, use proper logging)
                Console.WriteLine($"Error loading homepage data: {ex.Message}");
                
                // Set empty collections to prevent null reference exceptions
                ViewBag.SuccessStories = new List<Story>();
                ViewBag.FeaturedProducts = new List<Product>();
            }
            
            return View();
        }

        // GET: Success Stories
        public async Task<IActionResult> SuccessStories()
        {
            var stories = await _context.Stories
                .Include(s => s.User)
                .OrderByDescending(s => s.PublishedOn)
                .ToListAsync();
            
            return View(stories);
        }

        // GET: Success Story Details
        public async Task<IActionResult> StoryDetails(int? id)
        {
            if (id == null) return NotFound();

            var story = await _context.Stories
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (story == null) return NotFound();

            return View(story);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
