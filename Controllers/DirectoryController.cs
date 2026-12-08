using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;
using UmoorSehat.Models.ViewModels;

namespace UmoorSehat.Controllers;

public class DirectoryController : Controller
{
    private readonly ApplicationDbContext _db;

    public DirectoryController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, string? category)
    {
        var doctorsQuery = _db.Doctors
            .Where(d => d.IsActive && d.ShowInDirectory);

        var emergencyQuery = _db.EmergencyContacts
            .Where(e => e.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            doctorsQuery = doctorsQuery.Where(d =>
                d.FullName.ToLower().Contains(term) ||
                d.Specialization.ToLower().Contains(term) ||
                d.PhoneNumber.ToLower().Contains(term) ||
                d.VisitSchedule.ToLower().Contains(term));

            emergencyQuery = emergencyQuery.Where(e =>
                e.Title.ToLower().Contains(term) ||
                e.Category.ToLower().Contains(term) ||
                e.PhoneNumber.ToLower().Contains(term) ||
                (e.Address != null && e.Address.ToLower().Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            if (category == "Doctors")
            {
                emergencyQuery = emergencyQuery.Where(e => false);
            }
            else
            {
                doctorsQuery = doctorsQuery.Where(d => false);
                emergencyQuery = emergencyQuery.Where(e => e.Category == category);
            }
        }

        var vm = new DirectoryViewModel
        {
            SearchQuery = search,
            CategoryFilter = category,
            Doctors = await doctorsQuery.OrderBy(d => d.FullName).ToListAsync(),
            EmergencyContacts = await emergencyQuery.OrderBy(e => e.DisplayOrder).ThenBy(e => e.Title).ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDoctor(Doctor doctor)
    {
        if (ModelState.IsValid)
        {
            doctor.ShowInDirectory = true;
            doctor.IsActive = true;
            doctor.CreatedAt = DateTime.Now;
            _db.Doctors.Add(doctor);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Dr. {doctor.FullName} added to the Directory!";
        }
        else
        {
            TempData["Error"] = "Please fill all required Doctor fields.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddEmergencyContact(EmergencyContact contact)
    {
        if (ModelState.IsValid)
        {
            contact.IsActive = true;
            contact.CreatedAt = DateTime.Now;
            _db.EmergencyContacts.Add(contact);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{contact.Title} added to Emergency Directory!";
        }
        else
        {
            TempData["Error"] = "Please fill all required Emergency Contact fields.";
        }
        return RedirectToAction(nameof(Index));
    }
}
