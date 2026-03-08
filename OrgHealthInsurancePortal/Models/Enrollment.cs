using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrgHealthInsurancePortal.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("HealthInsurancePlan")]
        public int PlanId { get; set; }

        [Required]
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime EffectiveDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Active"; // Active, Suspended, Terminated

        [Required]
        public decimal EmployeeMonthlyContribution { get; set; }

        public string Notes { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("PlanId")]
        public HealthInsurancePlan Plan { get; set; }

        public ICollection<EnrollmentDependent> EnrollmentDependents { get; set; } = new List<EnrollmentDependent>();
    }
}
