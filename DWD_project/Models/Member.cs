using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DWD_project.Models
{
    public class Member
    {
        [Key]
        public int MemberID { get; set; } //

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty; //

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty; //

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty; //

        [Required]
        [DataType(DataType.Password)]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty; //

        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        //public DateTime RegistrationDate { get; set; } // Automatically handled
        // Remove the [DatabaseGenerated] attribute line
        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string? EventPreferences { get; set; } 


    }
}
