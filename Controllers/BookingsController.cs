using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelApp.Data;
using TravelApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace TravelApp.Controllers;

public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Create(int flightId)
    {
        var flight = await _context.Flights
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .FirstOrDefaultAsync(f => f.Id == flightId);

        if (flight == null)
        {
            return NotFound("Flight not found.");
        }

        var booking = new Booking
        {
            FlightId = flight.Id,
            Flight = flight
        };

        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Booking booking)
    {
        booking.BookingDate = DateTime.Now;

        ModelState.Remove("Flight");

        if (ModelState.IsValid)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction("Success");
        }

        booking.Flight = await _context.Flights
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .FirstOrDefaultAsync(f => f.Id == booking.FlightId);

        return View(booking);
    }

    public IActionResult Success()
    {
        return View();
    }
}
