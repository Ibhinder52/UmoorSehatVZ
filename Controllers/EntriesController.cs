using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;
using UmoorSehat.Models.ViewModels;

namespace UmoorSehat.Controllers;

public class EntriesController : Controller
{
    private readonly ApplicationDbContext _db;

    public EntriesController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Create(string? type, int? eventId)
    {
        var vm = new UnifiedEntryViewModel
        {
            EntryType = type == "UmoorSehhatEvent" ? "UmoorSehhatEvent" : "DoctorVisit",
            Date = DateTime.Today,
            UmoorEventId = eventId
        };

        await PopulateDropdownsAsync();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UnifiedEntryViewModel model)
    {
        if (model.EntryType == "DoctorVisit")
        {
            if (string.IsNullOrWhiteSpace(model.VisitPatientName))
                ModelState.AddModelError(nameof(model.VisitPatientName), "Patient name is required.");
            if (string.IsNullOrWhiteSpace(model.VisitItsNumber))
                ModelState.AddModelError(nameof(model.VisitItsNumber), "ITS number is required.");
            if (!model.VisitAge.HasValue)
                ModelState.AddModelError(nameof(model.VisitAge), "Age is required.");
            if (model.RevisitOption == "Yes" && !model.RevisitDate.HasValue)
                ModelState.AddModelError(nameof(model.RevisitDate), "Please select a Revisit Date.");

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }

            var patient = await UpsertPatientAsync(
                model.VisitItsNumber!.Trim(),
                model.VisitPatientName!.Trim(),
                model.VisitAge!.Value,
                model.VisitPhoneNumber?.Trim());

            string? bimariText = model.CustomBimari?.Trim();
            if (model.MedicalIssueId.HasValue)
            {
                var issue = await _db.MedicalIssues.FindAsync(model.MedicalIssueId.Value);
                if (issue != null)
                {
                    bimariText = string.IsNullOrWhiteSpace(bimariText)
                        ? issue.Name
                        : $"{issue.Name} ({bimariText})";
                }
            }

            var visit = new DoctorVisit
            {
                VisitDate = model.Date,
                DoctorId = model.DoctorId,
                PatientId = patient.Id,
                PatientName = model.VisitPatientName.Trim(),
                ItsNumber = model.VisitItsNumber.Trim(),
                Age = model.VisitAge.Value,
                PhoneNumber = model.VisitPhoneNumber?.Trim(),
                MedicalIssueId = model.MedicalIssueId,
                BimariText = bimariText,
                Remarks = model.Remarks?.Trim(),
                RevisitRequired = model.RevisitOption == "Yes",
                RevisitDate = model.RevisitOption == "Yes" ? model.RevisitDate : null
            };

            _db.DoctorVisits.Add(visit);
            await _db.SaveChangesAsync();

            TempData["Success"] = visit.RevisitRequired
                ? $"Doctor Visit saved for {visit.PatientName}. Revisit scheduled for {visit.RevisitDate:dd MMM yyyy}."
                : $"Doctor Visit saved for {visit.PatientName}.";

            return RedirectToAction("Index", "Visits");
        }
        else if (model.EntryType == "UmoorSehhatEvent")
        {
            if (!model.UmoorEventId.HasValue)
                ModelState.AddModelError(nameof(model.UmoorEventId), "Please select or create an Umoor Sehhat Event.");
            if (string.IsNullOrWhiteSpace(model.EventParticipantName))
                ModelState.AddModelError(nameof(model.EventParticipantName), "Name is required.");
            if (string.IsNullOrWhiteSpace(model.EventItsNumber))
                ModelState.AddModelError(nameof(model.EventItsNumber), "ITS No is required.");
            if (!model.EventAge.HasValue)
                ModelState.AddModelError(nameof(model.EventAge), "Age is required.");

            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync();
                return View(model);
            }

            var patient = await UpsertPatientAsync(
                model.EventItsNumber!.Trim(),
                model.EventParticipantName!.Trim(),
                model.EventAge!.Value,
                model.EventPhoneNumber?.Trim());

            var registration = new EventRegistration
            {
                UmoorEventId = model.UmoorEventId!.Value,
                EntryDate = model.Date,
                PatientId = patient.Id,
                Name = model.EventParticipantName.Trim(),
                ItsNumber = model.EventItsNumber.Trim(),
                Age = model.EventAge.Value,
                PhoneNumber = model.EventPhoneNumber?.Trim(),
                Description = model.EventDescription?.Trim()
            };

            var selectedEvent = await _db.UmoorEvents
                .Include(e => e.CustomFields)
                .FirstOrDefaultAsync(e => e.Id == model.UmoorEventId.Value);

            foreach (var field in model.DynamicFields.Where(f => !string.IsNullOrWhiteSpace(f.FieldLabel)))
            {
                var label = field.FieldLabel.Trim();
                var type = string.IsNullOrWhiteSpace(field.FieldType) ? "Text" : field.FieldType.Trim();

                registration.CustomFieldValues.Add(new EventRegistrationFieldValue
                {
                    FieldLabel = label,
                    FieldType = type,
                    FieldValue = field.FieldValue?.Trim()
                });

                if (field.SaveToEventTemplate && selectedEvent != null &&
                    !selectedEvent.CustomFields.Any(cf => cf.FieldLabel.Equals(label, StringComparison.OrdinalIgnoreCase)))
                {
                    selectedEvent.CustomFields.Add(new EventCustomField
                    {
                        FieldLabel = label,
                        FieldType = type,
                        SortOrder = selectedEvent.CustomFields.Count + 1
                    });
                }
            }

            _db.EventRegistrations.Add(registration);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Umoor Sehhat Event entry saved for {registration.Name}.";
            return RedirectToAction("Details", "Events", new { id = registration.UmoorEventId });
        }

        ModelState.AddModelError("", "Invalid entry type selected.");
        await PopulateDropdownsAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> LookupPatient(string itsNumber)
    {
        if (string.IsNullOrWhiteSpace(itsNumber))
            return Json(new { found = false });

        var patient = await _db.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ItsNumber == itsNumber.Trim());

        if (patient == null)
            return Json(new { found = false });

        return Json(new
        {
            found = true,
            fullName = patient.FullName,
            age = patient.Age,
            phoneNumber = patient.PhoneNumber ?? "",
            medicalHistory = patient.MedicalHistory ?? ""
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetEventFields(int eventId)
    {
        var fields = await _db.EventCustomFields
            .AsNoTracking()
            .Where(f => f.UmoorEventId == eventId)
            .OrderBy(f => f.SortOrder)
            .Select(f => new
            {
                f.Id,
                f.FieldLabel,
                f.FieldType,
                f.IsRequired
            })
            .ToListAsync();

        return Json(fields);
    }

    public record QuickEventRequest(string EventName, DateTime EventDate, string? Location, string? Description);

    [HttpPost]
    public async Task<IActionResult> QuickCreateEvent([FromBody] QuickEventRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.EventName))
            return BadRequest(new { message = "Event name is required." });

        var ev = new UmoorEvent
        {
            EventName = req.EventName.Trim(),
            EventDate = req.EventDate == default ? DateTime.Today : req.EventDate,
            Location = req.Location?.Trim(),
            Description = req.Description?.Trim(),
            Status = "Upcoming",
            IsActive = true
        };

        _db.UmoorEvents.Add(ev);
        await _db.SaveChangesAsync();

        return Json(new { id = ev.Id, eventName = ev.EventName, eventDate = ev.EventDate.ToString("dd MMM yyyy") });
    }

    public record QuickBimariRequest(string Name, string? Category);

    [HttpPost]
    public async Task<IActionResult> QuickCreateBimari([FromBody] QuickBimariRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest(new { message = "Bimari name is required." });

        var existing = await _db.MedicalIssues
            .FirstOrDefaultAsync(m => m.Name.ToLower() == req.Name.Trim().ToLower());

        if (existing != null)
            return Json(new { id = existing.Id, name = existing.Name });

        var issue = new MedicalIssue
        {
            Name = req.Name.Trim(),
            Category = string.IsNullOrWhiteSpace(req.Category) ? "General" : req.Category.Trim(),
            SeverityLevel = "Moderate",
            IsActive = true
        };

        _db.MedicalIssues.Add(issue);
        await _db.SaveChangesAsync();

        return Json(new { id = issue.Id, name = issue.Name });
    }

    private async Task<Patient> UpsertPatientAsync(string itsNumber, string fullName, int age, string? phoneNumber)
    {
        var patient = await _db.Patients.FirstOrDefaultAsync(p => p.ItsNumber == itsNumber);
        if (patient == null)
        {
            patient = new Patient
            {
                ItsNumber = itsNumber,
                FullName = fullName,
                Age = age,
                PhoneNumber = phoneNumber,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();
        }
        else
        {
            patient.FullName = fullName;
            patient.Age = age;
            if (!string.IsNullOrWhiteSpace(phoneNumber))
                patient.PhoneNumber = phoneNumber;
            patient.UpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();
        }
        return patient;
    }

    private async Task PopulateDropdownsAsync()
    {
        ViewBag.Doctors = await _db.Doctors
            .Where(d => d.IsActive)
            .OrderBy(d => d.FullName)
            .ToListAsync();

        ViewBag.MedicalIssues = await _db.MedicalIssues
            .Where(m => m.IsActive)
            .OrderBy(m => m.Name)
            .ToListAsync();

        ViewBag.Events = await _db.UmoorEvents
            .Where(e => e.IsActive)
            .OrderByDescending(e => e.EventDate)
            .ToListAsync();
    }
}
