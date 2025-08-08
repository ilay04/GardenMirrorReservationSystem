using Microsoft.AspNetCore.Mvc;
using GardenMirrorReservationSystem.Models;
using GardenMirrorReservationSystem.Data;

namespace GardenMirrorReservationSystem.Controllers
{
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Reservation/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Reservation/Create
        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {
            Console.WriteLine("Form Submitted"); // Check Output window in VS

            if (ModelState.IsValid)
            {
                _context.Reservations.Add(reservation);
                _context.SaveChanges();
                return RedirectToAction("Success");
            }

            return View(reservation);
        }

        public IActionResult Success()
        {
            return View();
        }

        // GET: /Reservation/AdminDashboard
        public IActionResult AdminDashboard()
        {
            var reservations = _context.Reservations.OrderByDescending(r => r.Date).ToList();
            return View(reservations);
        }

        public IActionResult UpdateStatus(int id, string status)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation != null)
            {
                reservation.Status = status;
                _context.SaveChanges();
            }
            return RedirectToAction("AdminDashboard");
        }

        public IActionResult Delete(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                _context.SaveChanges();
            }
            return RedirectToAction("AdminDashboard");
        }

    }
}
