using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Doctor name is required")]
    [StringLength(120)]
    [Display(Name = "Doctor Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialization is required")]
    [StringLength(100)]
    public string Specialization { get; set; } = "General Physician";

    [Required(ErrorMessage = "Phone number is required")]
    [StringLength(20)]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "WhatsApp Number")]
    public string? WhatsAppNumber { get; set; }

    [StringLength(120)]
    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(120)]
    [Display(Name = "Visit Schedule")]
    public string VisitSchedule { get; set; } = "Mon, Wed, Fri (Weekly Thrice)";

    [StringLength(150)]
    [Display(Name = "Clinic / Markaz Location")]
    public string? ClinicLocation { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Display(Name = "Show in Directory")]
    public bool ShowInDirectory { get; set; } = true;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<DoctorVisit> DoctorVisits { get; set; } = new List<DoctorVisit>();
}
