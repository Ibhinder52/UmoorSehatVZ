using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;

namespace UmoorSehat.Controllers;

public class DoctorsController : Controller
{
    private readonly ApplicationDbContext _db;

    public DoctorsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Doctors.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(d =>
                d.FullName.ToLower().Contains(term) ||
                d.Specialization.ToLower().Contains(term) ||
                d.VisitSchedule.ToLower().Contains(term));
        }

        ViewBag.Search = search;
        return View(await query.OrderByDescending(d => d.IsActive).ThenBy(d => d.FullName).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new Doctor());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Doctor model, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        model.CreatedAt = DateTime.Now;
        _db.Doctors.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Doctor '{model.FullName}' added successfully.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor == null) return NotFound();
        return View(doctor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Doctor model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var existing = await _db.Doctors.FindAsync(id);
        if (existing == null) return NotFound();

        existing.FullName = model.FullName;
        existing.Specialization = model.Specialization;
        existing.PhoneNumber = model.PhoneNumber;
        existing.WhatsAppNumber = model.WhatsAppNumber;
        existing.Email = model.Email;
        existing.VisitSchedule = model.VisitSchedule;
        existing.ClinicLocation = model.ClinicLocation;
        existing.Notes = model.Notes;
        existing.ShowInDirectory = model.ShowInDirectory;
        existing.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Doctor '{existing.FullName}' updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var doctor = await _db.Doctors.FindAsync(id);
        if (doctor != null)
        {
            _db.Doctors.Remove(doctor);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Doctor '{doctor.FullName}' removed.";
        }
        return RedirectToAction(nameof(Index));
    }
}
