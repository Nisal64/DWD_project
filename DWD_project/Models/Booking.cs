using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DWD_project.Models
{
    public class Booking
    {
        [Key]
        public int BookingID { get; set; }

        [Required]
        public int MemberID { get; set; }

        [Required]
        public int EventID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Number of tickets must be at least 1")]
        public int NumberOfTickets { get; set; }

        [StringLength(50)]
        public string? SeatType { get; set; } // e.g., VIP, Standard

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TotalPrice { get; set; }

        // Navigation properties for Entity Framework
        public virtual Member? Member { get; set; }
        public virtual Event? Event { get; set; }



    }
}
