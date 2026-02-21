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
    public class InquiriesController : Controller
    {
        private readonly DWD_projectContext _context;

        public InquiriesController(DWD_projectContext context)
        {
            _context = context;
        }

        // GET: Inquiries
        public async Task<IActionResult> Index()
        {
              return _context.Inquiry != null ? 
                          View(await _context.Inquiry.ToListAsync()) :
                          Problem("Entity set 'DWD_projectContext.Inquiry'  is null.");
        }

        // GET: Inquiries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Inquiry == null)
            {
                return NotFound();
            }

            var inquiry = await _context.Inquiry
                .FirstOrDefaultAsync(m => m.InquiryID == id);
            if (inquiry == null)
            {
                return NotFound();
            }

            return View(inquiry);
        }

        // GET: Inquiries/Create
        public IActionResult Create()
        {
            var model = new Inquiry
            {
                InquiryDate = DateTime.Now, // Matching your DB design
                Status = "New"              // Default status from your schema
            };
            return View(model);
        }

        // POST: Inquiries/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("InquiryID,Name,Email,Subject,Message,InquiryDate,Status")] Inquiry inquiry)
        {
            if (ModelState.IsValid)
            {
                _context.Add(inquiry);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "GuestDashboard");
            }
            return View(inquiry);
        }

        // GET: Inquiries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Inquiry == null)
            {
                return NotFound();
            }

            var inquiry = await _context.Inquiry.FindAsync(id);
            if (inquiry == null)
            {
                return NotFound();
            }
            return View(inquiry);
        }

        // POST: Inquiries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InquiryID,Name,Email,Subject,Message,InquiryDate,Status")] Inquiry inquiry)
        {
            if (id != inquiry.InquiryID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inquiry);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InquiryExists(inquiry.InquiryID))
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
            return View(inquiry);
        }

        // GET: Inquiries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Inquiry == null)
            {
                return NotFound();
            }

            var inquiry = await _context.Inquiry
                .FirstOrDefaultAsync(m => m.InquiryID == id);
            if (inquiry == null)
            {
                return NotFound();
            }

            return View(inquiry);
        }

        // POST: Inquiries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Inquiry == null)
            {
                return Problem("Entity set 'DWD_projectContext.Inquiry'  is null.");
            }
            var inquiry = await _context.Inquiry.FindAsync(id);
            if (inquiry != null)
            {
                _context.Inquiry.Remove(inquiry);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InquiryExists(int id)
        {
          return (_context.Inquiry?.Any(e => e.InquiryID == id)).GetValueOrDefault();
        }
    }
}
