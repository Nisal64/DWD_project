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
    public class ReviewsController : Controller
    {
        private readonly DWD_projectContext _context;

        public ReviewsController(DWD_projectContext context)
        {
            _context = context;
        }

        // GET: Reviews
        public async Task<IActionResult> Index()
        {
            var dWD_projectContext = _context.Review.Include(r => r.Event).Include(r => r.Member);
            return View(await dWD_projectContext.ToListAsync());
        }

        // GET: Reviews/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Review == null)
            {
                return NotFound();
            }

            var review = await _context.Review
                .Include(r => r.Event)
                .Include(r => r.Member)
                .FirstOrDefaultAsync(m => m.ReviewID == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // GET: Reviews/Create
        // 1. Updated GET method to include 'int eventId' parameter
        // This fixes the CS0111 error by changing the method signature
        [HttpGet]
        public async Task<IActionResult> Create(int eventId)
        {
            // Get the currently logged-in member's email
            var userEmail = User.Identity.Name;

            // Fetch the member record and the event record
            var member = await _context.Member.FirstOrDefaultAsync(m => m.Email == userEmail);
            var eventItem = await _context.Event.FindAsync(eventId);

            if (member == null || eventItem == null)
            {
                return NotFound();
            }

            // Set ViewBags for the clean UI we built
            ViewBag.EventName = eventItem.Name;
            ViewBag.MemberEmail = member.Email;

            // Initialize the review object with the correct IDs
            var review = new Review
            {
                EventID = eventId,
                MemberID = member.MemberID,
                ReviewDate = DateTime.Now
            };

            return View(review);
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MemberID,EventID,Rating,Comment")] Review review)
        {
            // 1. Logic: Check if Event is actually finished
            var eventItem = await _context.Event.FindAsync(review.EventID);
            if (eventItem == null || eventItem.StartDate > DateTime.Now)
            {
                ModelState.AddModelError("", "You can only review an event after it has started/ended.");
            }

            // 2. Logic: Check for Duplicate Review (One per member per event)
            var existingReview = await _context.Review
                .AnyAsync(r => r.MemberID == review.MemberID && r.EventID == review.EventID);
            if (existingReview)
            {
                ModelState.AddModelError("", "You have already submitted a review for this event.");
            }

            // 3. Logic: Check for Verified Purchase (Did they book it?)
            var hasBooking = await _context.Booking
                .AnyAsync(b => b.MemberID == review.MemberID && b.EventID == review.EventID);
            if (!hasBooking)
            {
                ModelState.AddModelError("", "You can only review events you have booked tickets for.");
            }

            if (ModelState.IsValid)
            {
                review.ReviewDate = DateTime.Now;
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "MemberDashboard");
            }

            // Reload info if failed
            ViewBag.EventName = eventItem?.Name;
            return View(review);
        }

        // POST: Reviews/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReviewID,MemberID,EventID,Rating,Comment,ReviewDate")] Review review)
        {
            if (id != review.ReviewID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(review);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReviewExists(review.ReviewID))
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
            ViewData["EventID"] = new SelectList(_context.Event, "EventID", "Name", review.EventID);
            ViewData["MemberID"] = new SelectList(_context.Member, "MemberID", "Email", review.MemberID);
            return View(review);
        }

        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Review == null)
            {
                return NotFound();
            }

            var review = await _context.Review
                .Include(r => r.Event)
                .Include(r => r.Member)
                .FirstOrDefaultAsync(m => m.ReviewID == id);
            if (review == null)
            {
                return NotFound();
            }

            return View(review);
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Review == null)
            {
                return Problem("Entity set 'DWD_projectContext.Review'  is null.");
            }
            var review = await _context.Review.FindAsync(id);
            if (review != null)
            {
                _context.Review.Remove(review);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReviewExists(int id)
        {
          return (_context.Review?.Any(e => e.ReviewID == id)).GetValueOrDefault();
        }
    }
}
