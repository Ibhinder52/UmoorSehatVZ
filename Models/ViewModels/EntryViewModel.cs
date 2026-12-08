using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models.ViewModels;

public class UnifiedEntryViewModel
{
    [Required]
    [Display(Name = "Select Type")]
    public string EntryType { get; set; } = "DoctorVisit"; // "DoctorVisit" or "UmoorSehhatEvent"

    [Required]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Today;

    // Doctor Visit Fields
    [Display(Name = "Attending Doctor")]
    public int? DoctorId { get; set; }

    [Display(Name = "Name")]
    [StringLength(120)]
    public string? VisitPatientName { get; set; }

    [Display(Name = "ITS Number")]
    [StringLength(20)]
    public string? VisitItsNumber { get; set; }

    [Display(Name = "Age")]
    [Range(0, 120)]
    public int? VisitAge { get; set; }

    [Display(Name = "Phone / WhatsApp")]
    [StringLength(20)]
    public string? VisitPhoneNumber { get; set; }

    [Display(Name = "Bimari (Medical Issue)")]
    public int? MedicalIssueId { get; set; }

    [Display(Name = "Custom / Additional Bimari")]
    [StringLength(200)]
    public string? CustomBimari { get; set; }

    [Display(Name = "Remarks")]
    [StringLength(1000)]
    public string? Remarks { get; set; }

    [Display(Name = "Revisit")]
    public string RevisitOption { get; set; } = "No"; // "Yes" or "No"

    [Display(Name = "Revisit Date")]
    [DataType(DataType.Date)]
    public DateTime? RevisitDate { get; set; }

    // Umoor Sehhat Event Fields
    [Display(Name = "Select Event")]
    public int? UmoorEventId { get; set; }

    [Display(Name = "Name")]
    [StringLength(120)]
    public string? EventParticipantName { get; set; }

    [Display(Name = "ITS No")]
    [StringLength(20)]
    public string? EventItsNumber { get; set; }

    [Display(Name = "Age")]
    [Range(0, 120)]
    public int? EventAge { get; set; }

    [Display(Name = "Phone / WhatsApp")]
    [StringLength(20)]
    public string? EventPhoneNumber { get; set; }

    [Display(Name = "Description")]
    [StringLength(1000)]
    public string? EventDescription { get; set; }

    public List<DynamicFieldInput> DynamicFields { get; set; } = new();
}

public class DynamicFieldInput
{
    public string FieldLabel { get; set; } = string.Empty;
    public string FieldType { get; set; } = "Text";
    public string? FieldValue { get; set; }
    public bool SaveToEventTemplate { get; set; }
}

public class DashboardViewModel
{
    public int TotalPatients { get; set; }
    public int TotalDoctors { get; set; }
    public int TotalVisitsThisMonth { get; set; }
    public int PendingRemindersCount { get; set; }
    public int OverdueRemindersCount { get; set; }
    public int ActiveEventsCount { get; set; }
    public int EmergencyContactsCount { get; set; }
    public int TotalMedicalIssues { get; set; }

    public List<DoctorVisit> UpcomingRevisits { get; set; } = new();
    public List<DoctorVisit> RecentVisits { get; set; } = new();
    public List<UmoorEvent> UpcomingEvents { get; set; } = new();
    public List<Doctor> WeeklyDoctors { get; set; } = new();
}

public class DirectoryViewModel
{
    public string? SearchQuery { get; set; }
    public string? CategoryFilter { get; set; }
    public List<Doctor> Doctors { get; set; } = new();
    public List<EmergencyContact> EmergencyContacts { get; set; } = new();
}
