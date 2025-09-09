using Microsoft.AspNetCore.Mvc;
using ToursAndTravels.Data;
using ToursAndTravels.Models;

namespace ToursAndTravels.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }
        // Show booking form
        [HttpGet]
        public IActionResult Create(string tourName)
        {
            var booking = new Booking
            {
                TourName = tourName
            };
            return View(booking);
        }
        // Save booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Booking booking)
        {
            if (ModelState.IsValid)
            {
                booking.TotalPrice = booking.NoOfPersons * 5000; // Example price logic
                _context.Bookings.Add(booking);
                _context.SaveChanges();
                return RedirectToAction("Success");
            }
            return View(booking);
        }
        // Success page
        public IActionResult Success()
        {
            return View();
        }
    }
}
