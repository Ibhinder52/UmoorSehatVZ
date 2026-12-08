using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;

namespace UmoorSehat.Controllers;

public class MedicalIssuesController : Controller
{
    private readonly ApplicationDbContext _db;

    public MedicalIssuesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var query = _db.MedicalIssues.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m =>
                m.Name.ToLower().Contains(term) ||
                (m.Category != null && m.Category.ToLower().Contains(term)));
        }

        ViewBag.Search = search;
        return View(await query.OrderByDescending(m => m.IsActive).ThenBy(m => m.Name).ToListAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MedicalIssue());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicalIssue model)
    {
        if (!ModelState.IsValid) return View(model);

        model.CreatedAt = DateTime.Now;
        _db.MedicalIssues.Add(model);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Medical Issue '{model.Name}' created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.MedicalIssues.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MedicalIssue model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var existing = await _db.MedicalIssues.FindAsync(id);
        if (existing == null) return NotFound();

        existing.Name = model.Name;
        existing.Category = model.Category;
        existing.SeverityLevel = model.SeverityLevel;
        existing.Description = model.Description;
        existing.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Medical Issue '{existing.Name}' updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.MedicalIssues.FindAsync(id);
        if (item != null)
        {
            _db.MedicalIssues.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Medical Issue '{item.Name}' removed.";
        }
        return RedirectToAction(nameof(Index));
    }
}
