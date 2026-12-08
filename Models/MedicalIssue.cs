using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class MedicalIssue
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Medical issue (Bimari) name is required")]
    [StringLength(120)]
    [Display(Name = "Bimari / Medical Issue")]
    public string Name { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Category { get; set; } = "General";

    [StringLength(30)]
    [Display(Name = "Severity Level")]
    public string? SeverityLevel { get; set; } = "Moderate";

    [StringLength(400)]
    public string? Description { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<DoctorVisit> DoctorVisits { get; set; } = new List<DoctorVisit>();
}
