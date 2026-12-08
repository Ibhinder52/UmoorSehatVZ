using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;

namespace UmoorSehat.Controllers;

public class PatientsController : Controller
{
    private readonly ApplicationDbContext _db;

    public PatientsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.Patients
            .Include(p => p.DoctorVisits)
            .Include(p => p.EventRegistrations)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.FullName.ToLower().Contains(term) ||
                p.ItsNumber.ToLower().Contains(term) ||
                (p.PhoneNumber != null && p.PhoneNumber.ToLower().Contains(term)));
        }

        ViewBag.Search = search;
        return View(await query.OrderByDescending(p => p.UpdatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var patient = await _db.Patients
            .Include(p => p.DoctorVisits)
                .ThenInclude(v => v.Doctor)
            .Include(p => p.DoctorVisits)
                .ThenInclude(v => v.MedicalIssue)
            .Include(p => p.EventRegistrations)
                .ThenInclude(r => r.UmoorEvent)
            .Include(p => p.EventRegistrations)
                .ThenInclude(r => r.CustomFieldValues)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Patient());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Patient model)
    {
        if (!ModelState.IsValid) return View(model);

        model.CreatedAt = DateTime.Now;
        model.UpdatedAt = DateTime.Now;
        _db.Patients.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Patient '{model.FullName}' registered.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Patient model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var existing = await _db.Patients.FindAsync(id);
        if (existing == null) return NotFound();

        existing.FullName = model.FullName;
        existing.ItsNumber = model.ItsNumber;
        existing.Age = model.Age;
        existing.Gender = model.Gender;
        existing.PhoneNumber = model.PhoneNumber;
        existing.BloodGroup = model.BloodGroup;
        existing.Address = model.Address;
        existing.MedicalHistory = model.MedicalHistory;
        existing.EmergencyContactName = model.EmergencyContactName;
        existing.EmergencyContactPhone = model.EmergencyContactPhone;
        existing.UpdatedAt = DateTime.Now;

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Patient '{existing.FullName}' updated.";
        return RedirectToAction(nameof(Details), new { id = existing.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient != null)
        {
            _db.Patients.Remove(patient);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Patient '{patient.FullName}' removed.";
        }
        return RedirectToAction(nameof(Index));
    }
}
