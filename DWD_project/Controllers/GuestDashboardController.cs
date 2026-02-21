using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DWD_project.Data;
using DWD_project.Models;

namespace DWD_project.Controllers
{
    public class GuestDashboardController : Controller
    {
        private readonly DWD_projectContext _context;

        public GuestDashboardController(DWD_projectContext context)
        {
            _context = context;
        }

        // GET: GuestDashboard
        public async Task<IActionResult> Index(string eventCategory, string searchString)
        {
            // 1. Get categories for the search dropdown
            IQueryable<string> categoryQuery = from e in _context.Event
                                               orderby e.Category
                                               select e.Category;

            // 2. Fetch Events (Limited info for guests)
            var events = from e in _context.Event select e;

            if (!string.IsNullOrEmpty(searchString))
                events = events.Where(s => s.Venue!.Contains(searchString));

            if (!string.IsNullOrEmpty(eventCategory))
                events = events.Where(x => x.Category == eventCategory);

            // 3. Fetch Reviews so guests can see feedback
            var reviews = await _context.Review.Include(r => r.Event).OrderByDescending(r => r.ReviewDate).Take(5).ToListAsync();

            // 4. Using your existing ViewModel structure
            var viewModel = new EventSearchViewModel
            {
                Events = await events.ToListAsync(),
                Categories = new SelectList(await categoryQuery.Distinct().ToListAsync()),
                EventCategory = eventCategory,
                SearchString = searchString
                // Note: We leave MyBookings null for guests
            };

            ViewBag.RecentReviews = reviews;

            return View(viewModel);






            /* return _context.Event != null ? 
                         View(await _context.Event.ToListAsync()) :
                         Problem("Entity set 'DWD_projectContext.Event'  is null.");*/
        }

        // GET: GuestDashboard/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Event == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.EventID == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // GET: GuestDashboard/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: GuestDashboard/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventID,Name,Description,Category,StartDate,EndDate,Venue,TicketPrice,TotalTickets")] Event @event)
        {
            if (ModelState.IsValid)
            {
                _context.Add(@event);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(@event);
        }

        // GET: GuestDashboard/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Event == null)
            {
                return NotFound();
            }

            var @event = await _context.Event.FindAsync(id);
            if (@event == null)
            {
                return NotFound();
            }
            return View(@event);
        }

        // POST: GuestDashboard/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventID,Name,Description,Category,StartDate,EndDate,Venue,TicketPrice,TotalTickets")] Event @event)
        {
            if (id != @event.EventID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(@event);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventID))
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
            return View(@event);
        }

        // GET: GuestDashboard/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Event == null)
            {
                return NotFound();
            }

            var @event = await _context.Event
                .FirstOrDefaultAsync(m => m.EventID == id);
            if (@event == null)
            {
                return NotFound();
            }

            return View(@event);
        }

        // POST: GuestDashboard/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Event == null)
            {
                return Problem("Entity set 'DWD_projectContext.Event'  is null.");
            }
            var @event = await _context.Event.FindAsync(id);
            if (@event != null)
            {
                _context.Event.Remove(@event);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id)
        {
          return (_context.Event?.Any(e => e.EventID == id)).GetValueOrDefault();
        }
    }
}
