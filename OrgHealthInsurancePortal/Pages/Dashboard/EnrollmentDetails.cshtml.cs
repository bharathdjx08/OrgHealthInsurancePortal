using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Data;
using OrgHealthInsurancePortal.Models;

namespace OrgHealthInsurancePortal.Pages.Dashboard
{
    public class EnrollmentDetailsModel : PageModel
    {
        private readonly HealthInsuranceDbContext _context;

        public EnrollmentDetailsModel(HealthInsuranceDbContext context)
        {
            _context = context;
        }

        public Models.Enrollment Enrollment { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            Enrollment = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Plan)
                .Include(e => e.EnrollmentDependents)
                    .ThenInclude(ed => ed.Dependent)
                .FirstOrDefaultAsync(e => e.EnrollmentId == id && e.UserId == userId.Value);

            if (Enrollment == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
