using System.ComponentModel.DataAnnotations;

namespace DWD_project.Models
{
    public class Inquiry
    {
        [Key]
        public int InquiryID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [StringLength(255)]
        public string? Subject { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime InquiryDate { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Status { get; set; } = "New"; // e.g., New, Resolved
    }
}
