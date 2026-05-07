using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEaseApp.Data;
using EventEaseApp.Models;

namespace EventEaseApp.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Bookings
        public async Task<IActionResult> Index(string searchString, DateTime? startDate, DateTime? endDate, string sortBy)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["StartDateFilter"] = startDate?.ToString("yyyy-MM-dd");
            ViewData["EndDateFilter"] = endDate?.ToString("yyyy-MM-dd");
            ViewData["CurrentSort"] = sortBy;

            var bookingsQuery = _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .Select(b => new BookingDetailsViewModel
                {
                    BookingId = b.BookingId,
                    EventTitle = b.Event.Title,
                    VenueName = b.Venue.Name,
                    BookingDate = b.BookingDate,
                    VenueImageUrl = b.Venue.ImageUrl
                });

            // Apply Search
            if (!String.IsNullOrEmpty(searchString))
            {
                int searchId;
                bool isNumeric = int.TryParse(searchString, out searchId);

                bookingsQuery = bookingsQuery.Where(b => 
                    b.EventTitle.Contains(searchString) || 
                    (isNumeric && b.BookingId == searchId));
            }

            // Apply Date Filters
            if (startDate.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.BookingDate >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                bookingsQuery = bookingsQuery.Where(b => b.BookingDate <= endDate.Value.AddDays(1).AddTicks(-1));
            }

            // Apply Sorting
            switch (sortBy)
            {
                case "date_asc":
                    bookingsQuery = bookingsQuery.OrderBy(b => b.BookingDate);
                    break;
                case "event_asc":
                    bookingsQuery = bookingsQuery.OrderBy(b => b.EventTitle);
                    break;
                case "event_desc":
                    bookingsQuery = bookingsQuery.OrderByDescending(b => b.EventTitle);
                    break;
                case "venue_asc":
                    bookingsQuery = bookingsQuery.OrderBy(b => b.VenueName);
                    break;
                case "venue_desc":
                    bookingsQuery = bookingsQuery.OrderByDescending(b => b.VenueName);
                    break;
                default: // Default sort by date descending
                    bookingsQuery = bookingsQuery.OrderByDescending(b => b.BookingDate);
                    break;
            }

            return View(await bookingsQuery.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title");
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name");
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,EventId,VenueId,BookingDate")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                // Double booking validation
                var existingBooking = await _context.Bookings
                    .FirstOrDefaultAsync(b => b.VenueId == booking.VenueId && b.BookingDate == booking.BookingDate);
                
                if (existingBooking != null)
                {
                    ModelState.AddModelError("", "This venue is already booked for the selected date and time.");
                    ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title", booking.EventId);
                    ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name", booking.VenueId);
                    return View(booking);
                }

                _context.Add(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking created successfully!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name", booking.VenueId);
            return View(booking);
        }

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name", booking.VenueId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,EventId,VenueId,BookingDate")] Booking booking)
        {
            if (id != booking.BookingId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Double booking validation (excluding current booking)
                    var existingBooking = await _context.Bookings
                        .FirstOrDefaultAsync(b => b.VenueId == booking.VenueId && b.BookingDate == booking.BookingDate && b.BookingId != booking.BookingId);
                    
                    if (existingBooking != null)
                    {
                        ModelState.AddModelError("", "This venue is already booked for the selected date and time.");
                        ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title", booking.EventId);
                        ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name", booking.VenueId);
                        return View(booking);
                    }

                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId))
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
            ViewData["EventId"] = new SelectList(_context.Events, "EventId", "Title", booking.EventId);
            ViewData["VenueId"] = new SelectList(_context.Venues, "VenueId", "Name", booking.VenueId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);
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
            var booking = await _context.Bookings.FindAsync(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Booking deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Booking not found for deletion.";
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }
    }
}
