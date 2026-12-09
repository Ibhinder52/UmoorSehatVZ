using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;
using UmoorSehat.Models.ViewModels;
using UmoorSehat.Services;

namespace UmoorSehat.Controllers;

public class UsersController : Controller
{
    private readonly ApplicationDbContext _db;

    public UsersController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _db.AppUsers
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .OrderBy(u => u.UserName).ToListAsync();
        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadRolesAsync();
        return View(new UserFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserFormViewModel model)
    {
        model.UserName = model.UserName?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(model.Password))
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
        if (await _db.AppUsers.AnyAsync(u => u.UserName == model.UserName))
            ModelState.AddModelError(nameof(model.UserName), "This user name is already taken.");
        var roleIds = await ValidRoleIdsAsync(model.RoleIds);
        if (roleIds.Count == 0)
            ModelState.AddModelError(nameof(model.RoleIds), "Select at least one role.");

        if (!ModelState.IsValid)
        {
            await LoadRolesAsync();
            return View(model);
        }

        var user = new AppUser
        {
            UserName = model.UserName,
            FullName = model.FullName.Trim(),
            PasswordHash = PasswordHelper.Hash(model.Password!),
            IsActive = model.IsActive,
            CreatedAt = DateTime.Now
        };
        foreach (var roleId in roleIds) user.UserRoles.Add(new UserRole { RoleId = roleId });
        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"User '{user.UserName}' created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _db.AppUsers.Include(u => u.UserRoles).FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        await LoadRolesAsync();
        return View(new UserFormViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            FullName = user.FullName,
            RoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList(),
            IsActive = user.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        var user = await _db.AppUsers
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return NotFound();

        model.UserName = model.UserName?.Trim() ?? string.Empty;
        if (await _db.AppUsers.AnyAsync(u => u.UserName == model.UserName && u.Id != id))
            ModelState.AddModelError(nameof(model.UserName), "This user name is already taken.");
        var roleIds = await ValidRoleIdsAsync(model.RoleIds);
        if (roleIds.Count == 0)
            ModelState.AddModelError(nameof(model.RoleIds), "Select at least one role.");

        // Never let the last active Admin be demoted or deactivated.
        if (user.IsActive && user.UserRoles.Any(ur => ur.Role!.IsSystem))
        {
            var staysAdmin = await _db.AppRoles.AnyAsync(r => roleIds.Contains(r.Id) && r.IsSystem);
            if ((!staysAdmin || !model.IsActive) && !await OtherActiveAdminExistsAsync(id))
                ModelState.AddModelError(string.Empty, "At least one active Admin user must remain.");
        }

        if (!ModelState.IsValid)
        {
            await LoadRolesAsync();
            return View(model);
        }

        user.UserName = model.UserName;
        user.FullName = model.FullName.Trim();
        user.IsActive = model.IsActive;
        if (!string.IsNullOrEmpty(model.Password))
            user.PasswordHash = PasswordHelper.Hash(model.Password);

        _db.UserRoles.RemoveRange(user.UserRoles.Where(ur => !roleIds.Contains(ur.RoleId)));
        var have = user.UserRoles.Select(ur => ur.RoleId).ToHashSet();
        foreach (var roleId in roleIds.Where(r => !have.Contains(r)))
            user.UserRoles.Add(new UserRole { RoleId = roleId });

        await _db.SaveChangesAsync();
        TempData["Success"] = $"User '{user.UserName}' updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _db.AppUsers
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id);
        if (user == null) return RedirectToAction(nameof(Index));

        if (user.Id.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            TempData["Error"] = "You cannot delete your own account.";
        }
        else if (user.IsActive && user.UserRoles.Any(ur => ur.Role!.IsSystem) && !await OtherActiveAdminExistsAsync(id))
        {
            TempData["Error"] = "At least one active Admin user must remain.";
        }
        else
        {
            _db.AppUsers.Remove(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"User '{user.UserName}' deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private Task<bool> OtherActiveAdminExistsAsync(int excludeUserId) =>
        _db.AppUsers.AnyAsync(u => u.Id != excludeUserId && u.IsActive && u.UserRoles.Any(ur => ur.Role!.IsSystem));

    private async Task<List<int>> ValidRoleIdsAsync(IEnumerable<int> ids)
    {
        var requested = ids.Distinct().ToList();
        return await _db.AppRoles.Where(r => requested.Contains(r.Id)).Select(r => r.Id).ToListAsync();
    }

    private async Task LoadRolesAsync() =>
        ViewBag.Roles = await _db.AppRoles.OrderBy(r => r.Name).ToListAsync();
}
