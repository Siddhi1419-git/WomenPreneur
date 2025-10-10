using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using BCrypt.Net;
using Microsoft.AspNetCore.Authentication.Cookies; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WomenPreneur.Data;
using WomenPreneur.Models;
using WomenPreneur.ViewModels; 

public class AccountController : Controller
{
    private readonly WomenPreneurDbContext _context;

    public AccountController(WomenPreneurDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            // Check if email already exists
            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already exists.");
                return View(model);
            }

            // Create a new user and hash the password
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                Role = model.Role,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password) // Use BCrypt for secure hashing
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Redirect to login page after successful registration
            return RedirectToAction("Login");
        }
        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (ModelState.IsValid)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                // Create user claims based on the user's data
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Name),
                    new Claim(ClaimTypes.Role, user.Role),
                    new Claim("UserRole", user.Role) // Custom claim for easier access
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // Sign in the user
                await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(claimsIdentity));

                // Redirect to the appropriate dashboard based on role
                if (Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                if (user.Role == "Entrepreneur")
                {
                    return RedirectToAction("Dashboard", "Products"); // An action you will create later
                }

                return RedirectToAction("Index", "Home"); // The main shop page for buyers
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("MyCookieAuth"); // Use "MyCookieAuth" here as well
        return RedirectToAction("Index", "Home");
    }

    // GET: Account/Profile
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null) return RedirectToAction("Login");

        int userId = int.Parse(userIdClaim.Value);
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null) return NotFound();
        
        return View(user);
    }

    // POST: Account/UploadProfilePicture
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> UploadProfilePicture(IFormFile profilePicture)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return RedirectToAction("Login");

            int userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null) return NotFound();

            if (profilePicture != null && profilePicture.Length > 0)
            {
                // Create uploads directory if it doesn't exist
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Generate unique filename
                var fileName = $"profile_{userId}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(profilePicture.FileName)}";
                var filePath = Path.Combine(uploadsPath, fileName);

                // Save the file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePicture.CopyToAsync(stream);
                }

                // Update user's profile picture path
                user.ProfilePicturePath = $"/uploads/profiles/{fileName}";
                _context.Update(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Profile picture updated successfully!";
            }
            else
            {
                TempData["Error"] = "Please select a valid image file.";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error uploading profile picture: {ex.Message}");
            TempData["Error"] = "An error occurred while uploading your profile picture.";
        }

        return RedirectToAction("Profile");
    }

    // POST: Account/UpdateProfessionalTitle
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> UpdateProfessionalTitle(string professionalTitle)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return RedirectToAction("Login");

            int userId = int.Parse(userIdClaim.Value);
            var user = await _context.Users.FindAsync(userId);
            
            if (user == null) return NotFound();

            // Only entrepreneurs can set professional titles
            if (user.Role != "Entrepreneur")
            {
                TempData["Error"] = "Only entrepreneurs can set professional titles.";
                return RedirectToAction("Profile");
            }

            user.ProfessionalTitle = professionalTitle?.Trim();
            _context.Update(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Professional title updated successfully!";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating professional title: {ex.Message}");
            TempData["Error"] = "An error occurred while updating your professional title.";
        }

        return RedirectToAction("Profile");
    }
}