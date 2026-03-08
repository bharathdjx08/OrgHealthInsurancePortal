using System.ComponentModel.DataAnnotations;

namespace OrgHealthInsurancePortal.Models
{
    public class HealthInsurancePlan
    {
        [Key]
        public int PlanId { get; set; }

        [Required]
        [StringLength(100)]
        public string PlanName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public decimal AnnualPremium { get; set; }

        [Required]
        public decimal MonthlyPremium { get; set; }

        [Required]
        public int CoverageAmount { get; set; }

        [Required]
        [Range(0, 100)]
        public int CopayPercentage { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
