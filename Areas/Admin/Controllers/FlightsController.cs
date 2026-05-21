using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TravelApp.Data;
using TravelApp.Models;

namespace TravelApp.Areas.Admin.Controllers; 

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class FlightsController : Controller
{
    private readonly ApplicationDbContext _context;

    public FlightsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Create()
    {
        var airports = await _context.Airports.ToListAsync();
        ViewBag.Airports = new SelectList(airports, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken] 
    public async Task<IActionResult> Create(Flight flight)
    {
        if (ModelState.IsValid) 
        {
            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var airports = await _context.Airports.ToListAsync();
        ViewBag.Airports = new SelectList(airports, "Id", "Name");

        return View(flight);
    }

    public async Task<IActionResult> Index()
    {
        var flights = await _context.Flights
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .ToListAsync();

        return View(flights);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight == null)
        {
            return NotFound();
        }

        var airports = await _context.Airports.ToListAsync();
        ViewBag.Airports = new SelectList(airports, "Id", "Name");

        return View(flight);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Flight flight)
    {
        if (id != flight.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            _context.Flights.Update(flight);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        var airports = await _context.Airports.ToListAsync();
        ViewBag.Airports = new SelectList(airports, "Id", "Name");
        return View(flight);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var flight = await _context.Flights
            .Include(f => f.DepartureAirport)
            .Include(f => f.ArrivalAirport)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (flight == null)
        {
            return NotFound();
        }

        return View(flight);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var flight = await _context.Flights.FindAsync(id);
        if (flight != null)
        {
            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
