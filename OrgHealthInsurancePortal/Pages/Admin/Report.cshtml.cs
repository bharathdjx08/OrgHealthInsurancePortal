using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Data;

namespace OrgHealthInsurancePortal.Pages.Admin
{
    public class ReportModel : PageModel
    {
        private readonly HealthInsuranceDbContext _context;

        public ReportModel(HealthInsuranceDbContext context)
        {
            _context = context;
        }

        public class EnrollmentReport
        {
            public int EnrollmentId { get; set; }
            public string EmployeeId { get; set; }
            public string EmployeeName { get; set; }
            public string OfficeEmail { get; set; }
            public string PlanName { get; set; }
            public DateTime EnrollmentDate { get; set; }
            public DateTime EffectiveDate { get; set; }
            public decimal Salary { get; set; }
            public int ContributionPercentage { get; set; }
            public decimal MonthlyContribution { get; set; }
            public decimal AnnualContribution { get; set; }
            public int DependentCount { get; set; }
            public string Status { get; set; }
        }

        public List<EnrollmentReport> EnrollmentReports { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (string.IsNullOrEmpty(isAdmin))
            {
                return RedirectToPage("/Account/Login");
            }

            var enrollments = await _context.Enrollments
                .Include(e => e.User)
                .Include(e => e.Plan)
                .Include(e => e.EnrollmentDependents)
                .ToListAsync();

            EnrollmentReports = enrollments.Select(e => new EnrollmentReport
            {
                EnrollmentId = e.EnrollmentId,
                EmployeeId = e.User.EmployeeId,
                EmployeeName = $"{e.User.FirstName} {e.User.LastName}",
                OfficeEmail = e.User.OfficeEmail,
                PlanName = e.Plan.PlanName,
                EnrollmentDate = e.EnrollmentDate,
                EffectiveDate = e.EffectiveDate,
                Salary = e.User.Salary,
                ContributionPercentage = e.User.ContributionPercentage,
                MonthlyContribution = e.EmployeeMonthlyContribution,
                AnnualContribution = e.EmployeeMonthlyContribution * 12,
                DependentCount = e.EnrollmentDependents.Count,
                Status = e.Status
            }).ToList();

            return Page();
        }
    }
}
