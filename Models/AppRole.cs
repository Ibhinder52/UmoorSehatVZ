using System.ComponentModel.DataAnnotations;

namespace UmoorSehat.Models;

public class AppRole
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Role Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    /// <summary>System roles (Admin) always have full access and cannot be edited or deleted.</summary>
    public bool IsSystem { get; set; }

    public List<RoleMenu> RoleMenus { get; set; } = new();
    public List<UserRole> UserRoles { get; set; } = new();
}

/// <summary>A page/menu entry. Key = MVC controller name.</summary>
public class Menu
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Key { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string GroupName { get; set; } = string.Empty;

    [StringLength(60)]
    public string? Icon { get; set; }

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public List<RoleMenu> RoleMenus { get; set; } = new();
}

/// <summary>Role → Menu mapping (which pages a role can open).</summary>
public class RoleMenu
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public AppRole? Role { get; set; }
    public int MenuId { get; set; }
    public Menu? Menu { get; set; }
}

/// <summary>User → Role mapping.</summary>
public class UserRole
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public AppUser? User { get; set; }
    public int RoleId { get; set; }
    public AppRole? Role { get; set; }
}
