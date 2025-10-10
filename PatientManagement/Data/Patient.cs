using System.ComponentModel.DataAnnotations;

namespace PatientManagement.Data
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required, StringLength(100), EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(10)]
        public string Gender { get; set; }

        [Required]
        [Phone]
        public int ContactNumber { get; set; }

        [Range(0, 300)]
        public double Weight { get; set; }

        [Range(0, 300)]
        public double Height { get; set; }

        [Required, StringLength(250)]   
        public string Address { get; set; }

        [Required]
        [StringLength(500)]
        public string MedicalComments { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }


    }
}
