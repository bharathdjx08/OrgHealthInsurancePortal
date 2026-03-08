using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Data;
using OrgHealthInsurancePortal.Models;

namespace OrgHealthInsurancePortal.Pages.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly HealthInsuranceDbContext _context;

        public IndexModel(HealthInsuranceDbContext context)
        {
            _context = context;
        }

        public User CurrentUser { get; set; }
        public IList<Models.Enrollment> Enrollments { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            CurrentUser = await _context.Users.FindAsync(userId.Value);
            if (CurrentUser == null)
            {
                return NotFound();
            }

            Enrollments = await _context.Enrollments
                .Where(e => e.UserId == userId.Value)
                .Include(e => e.Plan)
                .Include(e => e.EnrollmentDependents)
                    .ThenInclude(ed => ed.Dependent)
                .ToListAsync();

            return Page();
        }
    }
}
