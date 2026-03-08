using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Data;
using System.Security.Cryptography;
using System.Text;

namespace OrgHealthInsurancePortal.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly HealthInsuranceDbContext _context;

        public LoginModel(HealthInsuranceDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string EmployeeId { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string Message { get; set; }

        public void OnGet(string message)
        {
            Message = message;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.EmployeeId == EmployeeId && u.IsActive);

            if (user == null || !VerifyPassword(Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid Employee ID or Password.");
                return Page();
            }

            // Store user info in session
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("EmployeeId", user.EmployeeId);
            HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");

            // Check if user is admin (you can modify this logic based on your requirements)
            if (user.EmployeeId.StartsWith("ADMIN"))
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToPage("/Admin/Report");
            }

            return RedirectToPage("/Dashboard/Index");
        }

        private bool VerifyPassword(string password, string hash)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hash;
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
