using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Data;
using OrgHealthInsurancePortal.Models;
using System.Text.Json;

namespace OrgHealthInsurancePortal.Pages.Enrollment
{
    public class EnrollModel : PageModel
    {
        private readonly HealthInsuranceDbContext _context;

        public EnrollModel(HealthInsuranceDbContext context)
        {
            _context = context;
        }

        public IList<HealthInsurancePlan> Plans { get; set; }

        [BindProperty]
        public Models.Enrollment Enrollment { get; set; }

        [BindProperty]
        public string DependentsJson { get; set; } // JSON string containing dependent data

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            Plans = await _context.HealthInsurancePlans
                .Where(p => p.IsActive)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToPage("/Account/Login");
            }

            if (!ModelState.IsValid)
            {
                Plans = await _context.HealthInsurancePlans
                    .Where(p => p.IsActive)
                    .ToListAsync();
                return Page();
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var plan = await _context.HealthInsurancePlans.FindAsync(Enrollment.PlanId);
            if (plan == null)
            {
                ModelState.AddModelError("Enrollment.PlanId", "Selected plan is not valid.");
                Plans = await _context.HealthInsurancePlans
                    .Where(p => p.IsActive)
                    .ToListAsync();
                return Page();
            }

            try
            {
                Enrollment.UserId = userId.Value;
                Enrollment.EnrollmentDate = DateTime.UtcNow;
                Enrollment.Status = "Active";

                // Calculate employee contribution based on salary and percentage
                decimal annualContribution = (user.Salary * user.ContributionPercentage) / 100;
                Enrollment.EmployeeMonthlyContribution = annualContribution / 12;

                _context.Enrollments.Add(Enrollment);
                await _context.SaveChangesAsync();

                // Add dependents if any are provided
                if (!string.IsNullOrEmpty(DependentsJson) && DependentsJson != "[]")
                {
                    try
                    {
                        var dependents = JsonSerializer.Deserialize<List<DependentFormData>>(DependentsJson, 
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (dependents != null && dependents.Count > 0)
                        {
                            foreach (var depData in dependents)
                            {
                                // Validate dependent data
                                if (string.IsNullOrEmpty(depData.FirstName) || string.IsNullOrEmpty(depData.LastName))
                                {
                                    continue; // Skip invalid dependent
                                }

                                // Create new dependent
                                var dependent = new Dependent
                                {
                                    FirstName = depData.FirstName.Trim(),
                                    LastName = depData.LastName.Trim(),
                                    DateOfBirth = DateTime.Parse(depData.DateOfBirth),
                                    Relationship = depData.Relationship.Trim(),
                                    Gender = depData.Gender.Trim(),
                                    Identification = string.IsNullOrEmpty(depData.IdentificationNumber) 
                                        ? null 
                                        : depData.IdentificationNumber.Trim(),
                                    CreatedDate = DateTime.UtcNow
                                };

                                _context.Dependents.Add(dependent);
                                await _context.SaveChangesAsync(); // Save to get DependentId

                                // Link dependent to enrollment
                                var enrollmentDependent = new EnrollmentDependent
                                {
                                    EnrollmentId = Enrollment.EnrollmentId,
                                    DependentId = dependent.DependentId,
                                    AddedDate = DateTime.UtcNow
                                };
                                _context.EnrollmentDependents.Add(enrollmentDependent);
                                await _context.SaveChangesAsync(); // Save the link
                            }
                        }
                    }
                    catch (JsonException jsonEx)
                    {
                        // JSON deserialization error
                        Console.WriteLine($"Error deserializing dependents JSON: {jsonEx.Message}");
                    }
                    catch (Exception ex)
                    {
                        // Log the error but continue - enrollment is already saved
                        Console.WriteLine($"Error processing dependents: {ex.Message}");
                    }
                }

                return RedirectToPage("/Dashboard/EnrollmentDetails", new { enrollmentId = Enrollment.EnrollmentId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred during enrollment: {ex.Message}");
                Plans = await _context.HealthInsurancePlans
                    .Where(p => p.IsActive)
                    .ToListAsync();
                return Page();
            }
        }

        public class DependentFormData
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string DateOfBirth { get; set; }
            public string Relationship { get; set; }
            public string Gender { get; set; }
            public string IdentificationNumber { get; set; }
        }
    }
}
