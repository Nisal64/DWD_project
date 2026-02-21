using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DWD_project.Data;
using DWD_project.Models;
using Microsoft.AspNetCore.Authorization;

namespace DWD_project.Controllers;

[Authorize]
public class MemberDashboardController : Controller
{
    private readonly DWD_projectContext _context;

    public MemberDashboardController(DWD_projectContext context)
    {
        _context = context;
    }

    // GET: MemberDashboard
    public async Task<IActionResult> Index(string eventCategory, string searchString, DateTime? searchDate, decimal? maxPrice)
    {
        var userEmail = User.Identity.Name;

        // 2. Fetch the Member record so we can get their FirstName
        var member = await _context.Member.FirstOrDefaultAsync(m => m.Email == userEmail);

        var myBookings = _context.Booking
                         .Include(b => b.Event)
                         .Where(b => b.MemberID == member.MemberID);

        // Get unique categories for the dropdown 
        IQueryable<string> categoryQuery = from e in _context.Event
                                           orderby e.Category
                                           select e.Category;

        var events = from e in _context.Event
                     select e;

        // Search by Location (Venue)
        if (!string.IsNullOrEmpty(searchString))
        {
            events = events.Where(s => s.Venue!.Contains(searchString));
        }

        // Filter by Category
        if (!string.IsNullOrEmpty(eventCategory))
        {
            events = events.Where(x => x.Category == eventCategory);
        }

        // Filter by Date
        if (searchDate.HasValue)
        {
            events = events.Where(x => x.StartDate.Date == searchDate.Value.Date);
        }

        // Filter by Max Price
        if (maxPrice.HasValue)
        {
            events = events.Where(x => x.TicketPrice <= maxPrice.Value);
        }

        // Store categories and filters in ViewBag to keep the View clean
        ViewBag.EventCategory = new SelectList(await categoryQuery.Distinct().ToListAsync());
        ViewBag.CurrentFilter = searchString;
        ViewBag.CurrentDate = searchDate?.ToString("yyyy-MM-dd");
        ViewBag.CurrentPrice = maxPrice;

       // var myBookings = _context.Booking.Include(b => b.Event).AsQueryable();

        var viewModel = new EventSearchViewModel
        {
            Events = await events.ToListAsync(),
            MyBookings = await myBookings.ToListAsync(), // Send bookings to the view
            Categories = new SelectList(await categoryQuery.Distinct().ToListAsync()),
            Member = member // This allows us to use @Model.Member.FirstName in the View
            // ... keep other filter properties ...
        };

        //  return View(await events.ToListAsync());
        return View(viewModel);


    }
}