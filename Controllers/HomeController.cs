using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;
using UmoorSehat.Models.ViewModels;

namespace UmoorSehat.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var vm = new DashboardViewModel
        {
            TotalPatients = await _db.Patients.CountAsync(),
            TotalDoctors = await _db.Doctors.CountAsync(d => d.IsActive),
            TotalVisitsThisMonth = await _db.DoctorVisits.CountAsync(v => v.VisitDate >= monthStart),
            PendingRemindersCount = await _db.DoctorVisits.CountAsync(v => v.RevisitRequired && !v.RevisitCompleted && !v.ReminderSent),
            OverdueRemindersCount = await _db.DoctorVisits.CountAsync(v => v.RevisitRequired && !v.RevisitCompleted && v.RevisitDate < today),
            ActiveEventsCount = await _db.UmoorEvents.CountAsync(e => e.IsActive && e.EventDate >= today),
            EmergencyContactsCount = await _db.EmergencyContacts.CountAsync(c => c.IsActive),
            TotalMedicalIssues = await _db.MedicalIssues.CountAsync(m => m.IsActive),

            UpcomingRevisits = await _db.DoctorVisits
                .Include(v => v.Doctor)
                .Include(v => v.MedicalIssue)
                .Where(v => v.RevisitRequired && !v.RevisitCompleted)
                .OrderBy(v => v.RevisitDate)
                .Take(8)
                .ToListAsync(),

            RecentVisits = await _db.DoctorVisits
                .Include(v => v.Doctor)
                .Include(v => v.MedicalIssue)
                .OrderByDescending(v => v.VisitDate)
                .ThenByDescending(v => v.Id)
                .Take(6)
                .ToListAsync(),

            UpcomingEvents = await _db.UmoorEvents
                .Include(e => e.Registrations)
                .Where(e => e.IsActive)
                .OrderByDescending(e => e.EventDate >= today)
                .ThenBy(e => e.EventDate)
                .Take(5)
                .ToListAsync(),

            WeeklyDoctors = await _db.Doctors
                .Where(d => d.IsActive)
                .OrderBy(d => d.FullName)
                .Take(6)
                .ToListAsync()
        };

        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
