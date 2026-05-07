using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventEaseApp.Data;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace EventEaseApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch counts for display on the dashboard
            ViewData["TotalVenues"] = await _context.Venues.CountAsync();
            ViewData["TotalEvents"] = await _context.Events.CountAsync();
            ViewData["TotalBookings"] = await _context.Bookings.CountAsync();

            // Example: Count upcoming bookings for the next 7 days
            ViewData["UpcomingBookings"] = await _context.Bookings
                .Where(b => b.BookingDate >= DateTime.Today && b.BookingDate <= DateTime.Today.AddDays(7))
                .CountAsync();

            return View();
        }
    }
}
