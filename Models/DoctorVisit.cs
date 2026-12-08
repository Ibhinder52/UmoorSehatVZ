using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class DoctorVisit
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Visit Date")]
    [DataType(DataType.Date)]
    public DateTime VisitDate { get; set; } = DateTime.Today;

    [Display(Name = "Doctor")]
    public int? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    [Display(Name = "Patient Record")]
    public int? PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required(ErrorMessage = "Patient name is required")]
    [StringLength(120)]
    [Display(Name = "Name")]
    public string PatientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ITS number is required")]
    [StringLength(20)]
    [Display(Name = "ITS Number")]
    public string ItsNumber { get; set; } = string.Empty;

    [Range(0, 120)]
    public int Age { get; set; }

    [StringLength(20)]
    [Display(Name = "Phone / WhatsApp")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Bimari (Medical Issue)")]
    public int? MedicalIssueId { get; set; }
    public MedicalIssue? MedicalIssue { get; set; }

    [StringLength(200)]
    [Display(Name = "Bimari Details")]
    public string? BimariText { get; set; }

    [StringLength(1000)]
    public string? Remarks { get; set; }

    [Display(Name = "Revisit Required")]
    public bool RevisitRequired { get; set; }

    [Display(Name = "Revisit Date")]
    [DataType(DataType.Date)]
    public DateTime? RevisitDate { get; set; }

    [Display(Name = "Reminder Sent")]
    public bool ReminderSent { get; set; }

    public DateTime? ReminderSentAt { get; set; }

    [StringLength(40)]
    public string? ReminderChannel { get; set; }

    [StringLength(300)]
    public string? ReminderNotes { get; set; }

    [Display(Name = "Revisit Completed")]
    public bool RevisitCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
