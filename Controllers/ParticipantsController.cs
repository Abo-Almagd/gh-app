using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParticipantsApp.Data;
using ParticipantsApp.Models;

namespace ParticipantsApp.Controllers;

[Authorize] // any logged-in user can view
public class ParticipantsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ParticipantsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Participants
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Participants.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term) ||
                p.JobDescription.Contains(term) ||
                p.Address.Contains(term));
        }

        ViewData["Search"] = search;
        var participants = await query.OrderBy(p => p.Name).ToListAsync();
        return View(participants);
    }

    // GET: /Participants/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var participant = await _context.Participants.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
        if (participant is null) return NotFound();
        return View(participant);
    }

    // GET: /Participants/Create
    [Authorize(Roles = DbSeeder.AdminRole)]
    public IActionResult Create() => View(new Participant());

    // POST: /Participants/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Create(Participant participant)
    {
        if (!ModelState.IsValid) return View(participant);

        _context.Add(participant);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"\"{participant.Name}\" was added successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Participants/Edit/5
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Edit(int id)
    {
        var participant = await _context.Participants.FindAsync(id);
        if (participant is null) return NotFound();
        return View(participant);
    }

    // POST: /Participants/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Edit(int id, Participant participant)
    {
        if (id != participant.Id) return NotFound();
        if (!ModelState.IsValid) return View(participant);

        try
        {
            _context.Update(participant);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"\"{participant.Name}\" was updated successfully.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Participants.AnyAsync(p => p.Id == id))
                return NotFound();
            throw;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: /Participants/Delete/5
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> Delete(int id)
    {
        var participant = await _context.Participants.AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
        if (participant is null) return NotFound();
        return View(participant);
    }

    // POST: /Participants/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var participant = await _context.Participants.FindAsync(id);
        if (participant is not null)
        {
            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"\"{participant.Name}\" was deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
