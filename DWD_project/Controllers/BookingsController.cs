using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DWD_project.Data;
using DWD_project.Models;
using Microsoft.AspNetCore.Authorization;

namespace DWD_project.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly DWD_projectContext _context;

        public BookingsController(DWD_projectContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index()
        {
            var dWD_projectContext = _context.Booking.Include(b => b.Event).Include(b => b.Member);
            return View(await dWD_projectContext.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Booking == null)
            {
                return NotFound();
            }

            var booking = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Member)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        // 1. Changed to 'async Task<IActionResult>' to fix CS4032
        // 2. Added 'int memberId' to the parameters to fix CS0103
        public async Task<IActionResult> Create(int eventId, int memberId)
        {
            // Fetch the items from the database
            var eventItem = await _context.Event.FindAsync(eventId);
            var memberItem = await _context.Member.FindAsync(memberId);

            // Error handling in case they aren't found
            if (eventItem == null || memberItem == null)
            {
                return NotFound();
            }

            // Set ViewBag data for your "trash-free" View
            ViewBag.EventName = eventItem.Name;
            ViewBag.EventPrice = eventItem.TicketPrice;
            ViewBag.MemberEmail = memberItem.Email;

            // Initialize the booking object
            var booking = new Booking
            {
                EventID = eventId,
                MemberID = memberId,
                BookingDate = DateTime.Now,
                NumberOfTickets = 1,
                TotalPrice = eventItem.TicketPrice // Initial calculation for 1 ticket
            };

            return View(booking);
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MemberID,EventID,NumberOfTickets,SeatType")] Booking booking)
        {
            // 1. Get the Event details from DB to get the real price and current stock
            var eventItem = await _context.Event.FindAsync(booking.EventID);

            if (eventItem == null)
            {
                return NotFound();
            }

            // 2. Logic: Check if enough tickets are available
            if (booking.NumberOfTickets > eventItem.TotalTickets)
            {
                ModelState.AddModelError("NumberOfTickets", $"Only {eventItem.TotalTickets} tickets available.");
            }

            if (ModelState.IsValid)
            {
                // 3. Logic: Calculate Total Price on the server (Security)
                booking.TotalPrice = eventItem.TicketPrice * booking.NumberOfTickets;
                booking.BookingDate = DateTime.Now;

                // 4. Logic: Deduct the tickets from the Event table
                eventItem.TotalTickets -= booking.NumberOfTickets;

                _context.Update(eventItem); // Update event stock
                _context.Add(booking);      // Add the new booking

                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "MemberDashboard");
            }

            // If we got this far, something failed, reload ViewBags for the form
            ViewBag.EventName = eventItem.Name;
            ViewBag.EventPrice = eventItem.TicketPrice;
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingID,MemberID,EventID,BookingDate,NumberOfTickets,SeatType,TotalPrice")] Booking booking)
        {
            if (id != booking.BookingID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EventID"] = new SelectList(_context.Event, "EventID", "Name", booking.EventID);
            ViewData["MemberID"] = new SelectList(_context.Member, "MemberID", "Email", booking.MemberID);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Booking == null)
            {
                return NotFound();
            }

            var booking = await _context.Booking
                .Include(b => b.Event)
                .Include(b => b.Member)
                .FirstOrDefaultAsync(m => m.BookingID == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Booking == null)
            {
                return Problem("Entity set 'DWD_projectContext.Booking'  is null.");
            }
            var booking = await _context.Booking.FindAsync(id);
            if (booking != null)
            {
                _context.Booking.Remove(booking);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
          return (_context.Booking?.Any(e => e.BookingID == id)).GetValueOrDefault();
        }
    }
}
