using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class AppUser
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "User Name")]
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? LastLoginAt { get; set; }

    public List<UserRole> UserRoles { get; set; } = new();
}
