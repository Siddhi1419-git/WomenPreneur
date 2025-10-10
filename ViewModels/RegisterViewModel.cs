using System.ComponentModel.DataAnnotations;

namespace WomenPreneur.ViewModels
{
    public class RegisterViewModel
    {
        // Inside the ViewModels folder
    
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please select a role.")]
        public string Role { get; set; } // This will hold either "Entrepreneur" or "Buyer"
    }
}

