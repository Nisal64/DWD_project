using System.ComponentModel.DataAnnotations;

namespace DWD_project.Models
{
    public class Review
    {
        [Key]
        public int ReviewID { get; set; }

        [Required]
        public int MemberID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [Required]
        [StringLength(500)]
        public string Comment { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime ReviewDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual Member? Member { get; set; }
        public virtual Event? Event { get; set; }
    }
}
