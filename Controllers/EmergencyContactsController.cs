using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;

namespace UmoorSehat.Controllers;

public class EmergencyContactsController : Controller
{
    private readonly ApplicationDbContext _db;

    public EmergencyContactsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var contacts = await _db.EmergencyContacts
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Title)
            .ToListAsync();
        return View(contacts);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EmergencyContact());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmergencyContact model, string? returnUrl)
    {
        if (!ModelState.IsValid) return View(model);

        model.CreatedAt = DateTime.Now;
        _db.EmergencyContacts.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Emergency contact '{model.Title}' added to Directory.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var contact = await _db.EmergencyContacts.FindAsync(id);
        if (contact == null) return NotFound();
        return View(contact);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmergencyContact model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var existing = await _db.EmergencyContacts.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Title = model.Title;
        existing.Category = model.Category;
        existing.PhoneNumber = model.PhoneNumber;
        existing.AlternatePhone = model.AlternatePhone;
        existing.Availability = model.Availability;
        existing.Address = model.Address;
        existing.Notes = model.Notes;
        existing.DisplayOrder = model.DisplayOrder;
        existing.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Emergency contact '{existing.Title}' updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var contact = await _db.EmergencyContacts.FindAsync(id);
        if (contact != null)
        {
            _db.EmergencyContacts.Remove(contact);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Emergency contact '{contact.Title}' removed.";
        }
        return RedirectToAction(nameof(Index));
    }
}
