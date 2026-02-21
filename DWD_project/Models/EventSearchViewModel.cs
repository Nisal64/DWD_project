using Microsoft.AspNetCore.Mvc.Rendering;

namespace DWD_project.Models
{
    public class EventSearchViewModel
    {
        public List<Event>? Events { get; set; } // The filtered results [cite: 1096]
        public SelectList? Categories { get; set; } // The dropdown list [cite: 1097]
        public string? EventCategory { get; set; } // Selected category [cite: 1098]
        public string? SearchString { get; set; } // For Location/Venue [cite: 1099]
        public DateTime? SearchDate { get; set; } // Filter by date
        public decimal? MaxPrice { get; set; } // Filter by budget

        // NEW: List for the member's current bookings
        public List<Booking>? MyBookings { get; set; }

        public Member Member { get; set; }
    }
}
