using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TravelApp.Data;
using TravelApp.Models;

namespace TravelApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AirportsController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public AirportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Create()
    {
        return View();
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Create(Airport airport)
    {
        if (ModelState.IsValid)
        {
            _context.Airports.Add(airport);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(airport);
    }

    public async Task<IActionResult> Index()
    {
        var airports = await _context.Airports.ToListAsync();
        return View(airports);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var airport = await _context.Airports.FindAsync(id);

        if (airport == null)
        {
            return NotFound();
        }

        return View(airport);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Airport airport)
    {
        if (id != airport.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            _context.Airports.Update(airport);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(airport);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var airport = await _context.Airports.FindAsync(id);

        if (airport == null)
        {
            return NotFound();
        }

        return View(airport);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var airport = await _context.Airports.FindAsync(id);

        if (airport != null)
        {
            _context.Airports.Remove(airport);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
