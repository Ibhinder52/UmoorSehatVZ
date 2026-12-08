using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;

namespace UmoorSehat.Controllers;

public class EventsController : Controller
{
    private readonly ApplicationDbContext _db;

    public EventsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.UmoorEvents
            .Include(e => e.LeadDoctor)
            .Include(e => e.CustomFields)
            .Include(e => e.Registrations)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(e =>
                e.EventName.ToLower().Contains(term) ||
                (e.Location != null && e.Location.ToLower().Contains(term)) ||
                (e.Description != null && e.Description.ToLower().Contains(term)));
        }

        ViewBag.Search = search;
        return View(await query.OrderByDescending(e => e.EventDate).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var ev = await _db.UmoorEvents
            .Include(e => e.LeadDoctor)
            .Include(e => e.CustomFields.OrderBy(f => f.SortOrder))
            .Include(e => e.Registrations.OrderByDescending(r => r.EntryDate).ThenByDescending(r => r.Id))
                .ThenInclude(r => r.CustomFieldValues)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null) return NotFound();
        return View(ev);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Doctors = await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
        return View(new UmoorEvent { EventDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UmoorEvent model, List<string>? fieldLabels, List<string>? fieldTypes)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Doctors = await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
            return View(model);
        }

        if (fieldLabels != null)
        {
            for (int i = 0; i < fieldLabels.Count; i++)
            {
                var label = fieldLabels[i]?.Trim();
                if (string.IsNullOrWhiteSpace(label)) continue;
                var type = (fieldTypes != null && i < fieldTypes.Count && !string.IsNullOrWhiteSpace(fieldTypes[i]))
                    ? fieldTypes[i]
                    : "Text";
                model.CustomFields.Add(new EventCustomField
                {
                    FieldLabel = label,
                    FieldType = type,
                    SortOrder = i + 1
                });
            }
        }

        model.CreatedAt = DateTime.Now;
        _db.UmoorEvents.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Event '{model.EventName}' created.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ev = await _db.UmoorEvents
            .Include(e => e.CustomFields.OrderBy(f => f.SortOrder))
            .FirstOrDefaultAsync(e => e.Id == id);

        if (ev == null) return NotFound();
        ViewBag.Doctors = await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
        return View(ev);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UmoorEvent model, List<string>? fieldLabels, List<string>? fieldTypes)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Doctors = await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
            return View(model);
        }

        var existing = await _db.UmoorEvents
            .Include(e => e.CustomFields)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existing == null) return NotFound();

        existing.EventName = model.EventName;
        existing.EventDate = model.EventDate;
        existing.Location = model.Location;
        existing.Description = model.Description;
        existing.LeadDoctorId = model.LeadDoctorId;
        existing.Status = model.Status;
        existing.IsActive = model.IsActive;

        _db.EventCustomFields.RemoveRange(existing.CustomFields);
        if (fieldLabels != null)
        {
            for (int i = 0; i < fieldLabels.Count; i++)
            {
                var label = fieldLabels[i]?.Trim();
                if (string.IsNullOrWhiteSpace(label)) continue;
                var type = (fieldTypes != null && i < fieldTypes.Count && !string.IsNullOrWhiteSpace(fieldTypes[i]))
                    ? fieldTypes[i]
                    : "Text";
                existing.CustomFields.Add(new EventCustomField
                {
                    FieldLabel = label,
                    FieldType = type,
                    SortOrder = i + 1
                });
            }
        }

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Event '{existing.EventName}' updated.";
        return RedirectToAction(nameof(Details), new { id = existing.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var ev = await _db.UmoorEvents.FindAsync(id);
        if (ev != null)
        {
            _db.UmoorEvents.Remove(ev);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Event '{ev.EventName}' deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteEntry(int id, int eventId)
    {
        var entry = await _db.EventRegistrations.FindAsync(id);
        if (entry != null)
        {
            _db.EventRegistrations.Remove(entry);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Event entry removed.";
        }
        return RedirectToAction(nameof(Details), new { id = eventId });
    }
}
