using OrgHealthInsurancePortal.Data;
using OrgHealthInsurancePortal.Models;

namespace OrgHealthInsurancePortal.Services
{
    public class DbInitializerService
    {
        public static void Initialize(HealthInsuranceDbContext context)
        {
            // Create database if it doesn't exist
            context.Database.EnsureCreated();

            // Check if health insurance plans already exist
            if (context.HealthInsurancePlans.Any())
            {
                return; // Database has been seeded
            }

            // Add default health insurance plans
            var plans = new HealthInsurancePlan[]
            {
                new HealthInsurancePlan
                {
                    PlanName = "Basic Health Plan",
                    Description = "Basic health insurance coverage for employee and spouse",
                    AnnualPremium = 24000,
                    MonthlyPremium = 2000,
                    CoverageAmount = 500000,
                    CopayPercentage = 20,
                    IsActive = true
                },
                new HealthInsurancePlan
                {
                    PlanName = "Premium Health Plan",
                    Description = "Premium health insurance coverage with higher benefits",
                    AnnualPremium = 48000,
                    MonthlyPremium = 4000,
                    CoverageAmount = 1000000,
                    CopayPercentage = 15,
                    IsActive = true
                },
                new HealthInsurancePlan
                {
                    PlanName = "Elite Health Plan",
                    Description = "Elite health insurance coverage with maximum benefits and low copay",
                    AnnualPremium = 72000,
                    MonthlyPremium = 6000,
                    CoverageAmount = 2000000,
                    CopayPercentage = 10,
                    IsActive = true
                },
                new HealthInsurancePlan
                {
                    PlanName = "Family Health Plan",
                    Description = "Comprehensive family health insurance coverage for employee and dependents",
                    AnnualPremium = 96000,
                    MonthlyPremium = 8000,
                    CoverageAmount = 3000000,
                    CopayPercentage = 10,
                    IsActive = true
                }
            };

            foreach (var plan in plans)
            {
                context.HealthInsurancePlans.Add(plan);
            }

            context.SaveChanges();
        }
    }
}
