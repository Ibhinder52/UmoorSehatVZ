using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class Patient
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Patient name is required")]
    [StringLength(120)]
    [Display(Name = "Patient Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ITS number is required")]
    [StringLength(20)]
    [Display(Name = "ITS Number")]
    public string ItsNumber { get; set; } = string.Empty;

    [Range(0, 120, ErrorMessage = "Age must be between 0 and 120")]
    public int Age { get; set; }

    [StringLength(20)]
    public string? Gender { get; set; }

    [StringLength(20)]
    [Display(Name = "Phone / WhatsApp")]
    public string? PhoneNumber { get; set; }

    [StringLength(10)]
    [Display(Name = "Blood Group")]
    public string? BloodGroup { get; set; }

    [StringLength(250)]
    [Display(Name = "Address / Mohalla")]
    public string? Address { get; set; }

    [StringLength(500)]
    [Display(Name = "Chronic Conditions / Allergies")]
    public string? MedicalHistory { get; set; }

    [StringLength(120)]
    [Display(Name = "Emergency Contact Name")]
    public string? EmergencyContactName { get; set; }

    [StringLength(20)]
    [Display(Name = "Emergency Contact Phone")]
    public string? EmergencyContactPhone { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public ICollection<DoctorVisit> DoctorVisits { get; set; } = new List<DoctorVisit>();
    public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();
}
