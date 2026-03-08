using System.ComponentModel.DataAnnotations;

namespace OrgHealthInsurancePortal.Models
{
    public class Dependent
    {
        [Key]
        public int DependentId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [StringLength(50)]
        public string Relationship { get; set; } // Spouse, Child, Parent, etc.

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [StringLength(20)]
        public string Gender { get; set; } // Male, Female, Other

        [StringLength(100)]
        public string Identification { get; set; } // Aadhar, PAN, etc.

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<EnrollmentDependent> EnrollmentDependents { get; set; } = new List<EnrollmentDependent>();
    }
}
