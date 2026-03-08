using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrgHealthInsurancePortal.Models
{
    public class EnrollmentDependent
    {
        [Key]
        public int EnrollmentDependentId { get; set; }

        [Required]
        [ForeignKey("Enrollment")]
        public int EnrollmentId { get; set; }

        [Required]
        [ForeignKey("Dependent")]
        public int DependentId { get; set; }

        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("EnrollmentId")]
        public Enrollment Enrollment { get; set; }

        [ForeignKey("DependentId")]
        public Dependent Dependent { get; set; }
    }
}
