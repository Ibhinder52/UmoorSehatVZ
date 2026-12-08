using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;

namespace UmoorSehat.Controllers;

public class VisitsController : Controller
{
    private readonly ApplicationDbContext _db;

    public VisitsController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, string? revisitFilter, DateTime? fromDate, DateTime? toDate)
    {
        var query = _db.DoctorVisits
            .Include(v => v.Doctor)
            .Include(v => v.MedicalIssue)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(v =>
                v.PatientName.ToLower().Contains(term) ||
                v.ItsNumber.ToLower().Contains(term) ||
                (v.BimariText != null && v.BimariText.ToLower().Contains(term)) ||
                (v.Remarks != null && v.Remarks.ToLower().Contains(term)));
        }

        if (fromDate.HasValue)
            query = query.Where(v => v.VisitDate >= fromDate.Value.Date);

        if (toDate.HasValue)
            query = query.Where(v => v.VisitDate <= toDate.Value.Date);

        if (revisitFilter == "Yes")
            query = query.Where(v => v.RevisitRequired);
        else if (revisitFilter == "PendingReminder")
            query = query.Where(v => v.RevisitRequired && !v.ReminderSent && !v.RevisitCompleted);
        else if (revisitFilter == "SentReminder")
            query = query.Where(v => v.RevisitRequired && v.ReminderSent);

        ViewBag.Search = search;
        ViewBag.RevisitFilter = revisitFilter;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

        var visits = await query
            .OrderByDescending(v => v.VisitDate)
            .ThenByDescending(v => v.Id)
            .ToListAsync();

        return View(visits);
    }

    public async Task<IActionResult> Reminders(string? status)
    {
        var query = _db.DoctorVisits
            .Include(v => v.Doctor)
            .Include(v => v.MedicalIssue)
            .Where(v => v.RevisitRequired);

        var today = DateTime.Today;
        if (status == "Sent")
            query = query.Where(v => v.ReminderSent && !v.RevisitCompleted);
        else if (status == "Completed")
            query = query.Where(v => v.RevisitCompleted);
        else if (status == "Overdue")
            query = query.Where(v => !v.RevisitCompleted && v.RevisitDate < today);
        else if (status == "All")
        {
            // all revisit records
        }
        else
        {
            status = "Pending";
            query = query.Where(v => !v.RevisitCompleted && !v.ReminderSent);
        }

        ViewBag.Status = status;
        var items = await query
            .OrderBy(v => v.RevisitDate ?? DateTime.MaxValue)
            .ToListAsync();

        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReminderSent(int id, string? channel, string? notes, string? returnUrl)
    {
        var visit = await _db.DoctorVisits.FindAsync(id);
        if (visit == null) return NotFound();

        visit.ReminderSent = true;
        visit.ReminderSentAt = DateTime.Now;
        visit.ReminderChannel = string.IsNullOrWhiteSpace(channel) ? "WhatsApp" : channel.Trim();
        visit.ReminderNotes = notes?.Trim();
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Revisit reminder logged for {visit.PatientName} via {visit.ReminderChannel}.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Reminders));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRevisitCompleted(int id, string? returnUrl)
    {
        var visit = await _db.DoctorVisits.FindAsync(id);
        if (visit == null) return NotFound();

        visit.RevisitCompleted = true;
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Revisit marked completed for {visit.PatientName}.";
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Reminders));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var visit = await _db.DoctorVisits.FindAsync(id);
        if (visit == null) return NotFound();

        ViewBag.Doctors = await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
        ViewBag.MedicalIssues = await _db.MedicalIssues.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();
        return View(visit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DoctorVisit model)
    {
        if (id != model.Id) return BadRequest();
        if (model.RevisitRequired && !model.RevisitDate.HasValue)
            ModelState.AddModelError(nameof(model.RevisitDate), "Revisit date is required when Revisit is Yes.");

        if (!ModelState.IsValid)
        {
            ViewBag.Doctors = await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync();
            ViewBag.MedicalIssues = await _db.MedicalIssues.Where(m => m.IsActive).OrderBy(m => m.Name).ToListAsync();
            return View(model);
        }

        var existing = await _db.DoctorVisits.FindAsync(id);
        if (existing == null) return NotFound();

        existing.VisitDate = model.VisitDate;
        existing.DoctorId = model.DoctorId;
        existing.PatientName = model.PatientName;
        existing.ItsNumber = model.ItsNumber;
        existing.Age = model.Age;
        existing.PhoneNumber = model.PhoneNumber;
        existing.MedicalIssueId = model.MedicalIssueId;
        if (model.MedicalIssueId.HasValue && string.IsNullOrWhiteSpace(model.BimariText))
        {
            var issue = await _db.MedicalIssues.FindAsync(model.MedicalIssueId.Value);
            existing.BimariText = issue?.Name;
        }
        else
        {
            existing.BimariText = model.BimariText;
        }
        existing.Remarks = model.Remarks;
        existing.RevisitRequired = model.RevisitRequired;
        existing.RevisitDate = model.RevisitRequired ? model.RevisitDate : null;
        existing.RevisitCompleted = model.RevisitCompleted;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Doctor Visit updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var visit = await _db.DoctorVisits.FindAsync(id);
        if (visit != null)
        {
            _db.DoctorVisits.Remove(visit);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Doctor Visit deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
