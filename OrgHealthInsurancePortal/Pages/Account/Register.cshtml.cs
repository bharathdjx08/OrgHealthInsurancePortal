using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Data;
using OrgHealthInsurancePortal.Models;
using System.Security.Cryptography;
using System.Text;

namespace OrgHealthInsurancePortal.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly HealthInsuranceDbContext _context;

        public RegisterModel(HealthInsuranceDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public User User { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string ConfirmPassword { get; set; }

        public void OnGet()
        {
            // Initialize an empty User object for the form
            User = new User();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Remove backend-only fields from model state to prevent validation errors
            ModelState.Remove("User.PasswordHash");
            ModelState.Remove("User.ContributionPercentage");

            // First, validate that all required fields are present
            if (User == null)
            {
                ModelState.AddModelError("", "User information is required.");
                return Page();
            }

            // Check password fields
            if (string.IsNullOrEmpty(Password))
            {
                ModelState.AddModelError("Password", "Password is required.");
                return Page();
            }

            if (string.IsNullOrEmpty(ConfirmPassword))
            {
                ModelState.AddModelError("ConfirmPassword", "Please confirm your password.");
                return Page();
            }

            // Check password match
            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                return Page();
            }

            // Check password length
            if (Password.Length < 6)
            {
                ModelState.AddModelError("Password", "Password must be at least 6 characters long.");
                return Page();
            }

            // Validate all model properties manually
            if (string.IsNullOrWhiteSpace(User.FirstName))
            {
                ModelState.AddModelError("User.FirstName", "First Name is required.");
            }

            if (string.IsNullOrWhiteSpace(User.LastName))
            {
                ModelState.AddModelError("User.LastName", "Last Name is required.");
            }

            if (string.IsNullOrWhiteSpace(User.EmployeeId))
            {
                ModelState.AddModelError("User.EmployeeId", "Employee ID is required.");
            }

            if (string.IsNullOrWhiteSpace(User.Mobile))
            {
                ModelState.AddModelError("User.Mobile", "Mobile number is required.");
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(User.Mobile, @"^\d{10}$"))
            {
                ModelState.AddModelError("User.Mobile", "Mobile number must be exactly 10 digits.");
            }

            if (string.IsNullOrWhiteSpace(User.Address))
            {
                ModelState.AddModelError("User.Address", "Address is required.");
            }

            if (string.IsNullOrWhiteSpace(User.OfficeEmail))
            {
                ModelState.AddModelError("User.OfficeEmail", "Office Email is required.");
            }
            else if (!User.OfficeEmail.Contains("@"))
            {
                ModelState.AddModelError("User.OfficeEmail", "Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(User.PersonalEmail))
            {
                ModelState.AddModelError("User.PersonalEmail", "Personal Email is required.");
            }
            else if (!User.PersonalEmail.Contains("@"))
            {
                ModelState.AddModelError("User.PersonalEmail", "Please enter a valid email address.");
            }

            if (User.Salary <= 0)
            {
                ModelState.AddModelError("User.Salary", "Salary must be greater than zero.");
            }

            // If there are validation errors, return the page
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Check if employee already exists
            if (await _context.Users.AnyAsync(u => u.EmployeeId == User.EmployeeId))
            {
                ModelState.AddModelError("User.EmployeeId", "Employee ID already exists.");
                return Page();
            }

            if (await _context.Users.AnyAsync(u => u.OfficeEmail == User.OfficeEmail))
            {
                ModelState.AddModelError("User.OfficeEmail", "Office email already registered.");
                return Page();
            }

            try
            {
                // Hash password
                User.PasswordHash = HashPassword(Password);
                User.ContributionPercentage = 10; // Default contribution percentage

                _context.Users.Add(User);
                await _context.SaveChangesAsync();

                return RedirectToPage("/Account/Login", new { message = "Registration successful. Please log in." });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred during registration: {ex.Message}");
                return Page();
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
