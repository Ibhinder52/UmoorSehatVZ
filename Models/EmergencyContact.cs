using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class EmergencyContact
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Contact title is required")]
    [StringLength(120)]
    [Display(Name = "Service / Contact Name")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    public string Category { get; set; } = "Ambulance";

    [Required(ErrorMessage = "Phone number is required")]
    [StringLength(20)]
    [Display(Name = "Primary Phone")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Alternate Phone")]
    public string? AlternatePhone { get; set; }

    [StringLength(80)]
    [Display(Name = "Availability")]
    public string? Availability { get; set; } = "24x7";

    [StringLength(200)]
    public string? Address { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
