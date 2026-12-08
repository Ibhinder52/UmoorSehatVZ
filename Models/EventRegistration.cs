using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class EventRegistration
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please select an event")]
    [Display(Name = "Umoor Sehhat Event")]
    public int UmoorEventId { get; set; }
    public UmoorEvent? UmoorEvent { get; set; }

    [Required]
    [Display(Name = "Date")]
    [DataType(DataType.Date)]
    public DateTime EntryDate { get; set; } = DateTime.Today;

    public int? PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "ITS number is required")]
    [StringLength(20)]
    [Display(Name = "ITS No")]
    public string ItsNumber { get; set; } = string.Empty;

    [Range(0, 120)]
    public int Age { get; set; }

    [StringLength(20)]
    [Display(Name = "Phone / WhatsApp")]
    public string? PhoneNumber { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<EventRegistrationFieldValue> CustomFieldValues { get; set; } = new List<EventRegistrationFieldValue>();
}

public class EventRegistrationFieldValue
{
    public int Id { get; set; }

    public int EventRegistrationId { get; set; }
    public EventRegistration? EventRegistration { get; set; }

    [Required]
    [StringLength(80)]
    public string FieldLabel { get; set; } = string.Empty;

    [StringLength(30)]
    public string FieldType { get; set; } = "Text";

    [StringLength(500)]
    public string? FieldValue { get; set; }
}
