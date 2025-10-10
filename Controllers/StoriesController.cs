using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WomenPreneur.Data;
using WomenPreneur.Models;
using System.Security.Claims;

namespace WomenPreneur.Controllers
{
    public class StoriesController : Controller
    {
        private readonly WomenPreneurDbContext _context;

        public StoriesController(WomenPreneurDbContext context)
        {
            _context = context;
        }

        // GET: Stories
        public async Task<IActionResult> Index()
        {
            var stories = await _context.Stories
                .Include(s => s.User)
                .OrderByDescending(s => s.PublishedOn)
                .ToListAsync();
            
            return View(stories);
        }

        // GET: Stories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var story = await _context.Stories
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (story == null) return NotFound();

            return View(story);
        }

        // GET: Stories/Create
        [Authorize(Roles = "Entrepreneur")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Create([Bind("Title,Content")] Story story, IFormFile profilePicture, string professionalTitle)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null) 
                {
                    TempData["Error"] = "You must be logged in to publish a story.";
                    return RedirectToAction("Login", "Account");
                }

                // Update user's profile picture and professional title if provided
                var user = await _context.Users.FindAsync(userId.Value);
                if (user != null)
                {
                    // Handle profile picture upload
                    if (profilePicture != null && profilePicture.Length > 0)
                    {
                        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                        if (!Directory.Exists(uploadsPath))
                        {
                            Directory.CreateDirectory(uploadsPath);
                        }

                        var fileName = $"profile_{userId}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(profilePicture.FileName)}";
                        var filePath = Path.Combine(uploadsPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await profilePicture.CopyToAsync(stream);
                        }

                        user.ProfilePicturePath = $"/uploads/profiles/{fileName}";
                    }

                    // Update professional title if provided
                    if (!string.IsNullOrEmpty(professionalTitle))
                    {
                        user.ProfessionalTitle = professionalTitle.Trim();
                    }

                    _context.Update(user);
                }

                // Clear any validation errors for User property and optional fields since we handle them manually
                ModelState.Remove("User");
                ModelState.Remove("UserId");
                ModelState.Remove("profilePicture");
                ModelState.Remove("professionalTitle");
                
                if (ModelState.IsValid)
                {
                    story.UserId = userId.Value;
                    story.PublishedOn = DateTime.Now;

                    _context.Add(story);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Your success story has been published!";
                    return RedirectToAction("Index");
                }
                else
                {
                    // Log validation errors for debugging
                    foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                    {
                        Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                    }
                    TempData["Error"] = "Please fix the validation errors and try again.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating story: {ex.Message}");
                TempData["Error"] = "An error occurred while publishing your story. Please try again.";
            }
            
            return View(story);
        }

        // GET: Stories/Edit/5
        [Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var story = await _context.Stories.FindAsync(id);
            if (story == null) return NotFound();

            // Check if current user owns this story
            var currentUserId = GetCurrentUserId();
            if (currentUserId != story.UserId) return Forbid();

            return View(story);
        }

        // POST: Stories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,PublishedOn")] Story story)
        {
            if (id != story.Id) return NotFound();

            // Check if current user owns this story
            var currentUserId = GetCurrentUserId();
            var existingStory = await _context.Stories.FindAsync(id);
            if (existingStory == null || currentUserId != existingStory.UserId) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    story.UserId = existingStory.UserId;
                    _context.Update(story);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Story updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StoryExists(story.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction("Index");
            }
            return View(story);
        }

        // GET: Stories/Delete/5
        [Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var story = await _context.Stories
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (story == null) return NotFound();

            // Check if current user owns this story
            var currentUserId = GetCurrentUserId();
            if (currentUserId != story.UserId) return Forbid();

            return View(story);
        }

        // POST: Stories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Entrepreneur")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var story = await _context.Stories.FindAsync(id);
            if (story != null)
            {
                // Check if current user owns this story
                var currentUserId = GetCurrentUserId();
                if (currentUserId != story.UserId) return Forbid();

                _context.Stories.Remove(story);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Story deleted successfully!";
            }
            return RedirectToAction("Index");
        }

        private bool StoryExists(int id)
        {
            return _context.Stories.Any(e => e.Id == id);
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            return userIdClaim != null ? int.Parse(userIdClaim.Value) : null;
        }
    }
}


