using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class UmoorEvent
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Event name is required")]
    [StringLength(150)]
    [Display(Name = "Event Name")]
    public string EventName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Event Date")]
    [DataType(DataType.Date)]
    public DateTime EventDate { get; set; } = DateTime.Today;

    [StringLength(150)]
    public string? Location { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Display(Name = "Lead Doctor")]
    public int? LeadDoctorId { get; set; }
    public Doctor? LeadDoctor { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Upcoming";

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<EventCustomField> CustomFields { get; set; } = new List<EventCustomField>();
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
}

public class EventCustomField
{
    public int Id { get; set; }

    public int UmoorEventId { get; set; }
    public UmoorEvent? UmoorEvent { get; set; }

    [Required]
    [StringLength(80)]
    [Display(Name = "Field Label")]
    public string FieldLabel { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    [Display(Name = "Field Type")]
    public string FieldType { get; set; } = "Text"; // Text, Number, Date, YesNo

    public bool IsRequired { get; set; }

    public int SortOrder { get; set; }
}
