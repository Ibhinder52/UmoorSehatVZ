using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;
using UmoorSehat.Models;
using UmoorSehat.Models.ViewModels;

namespace UmoorSehat.Controllers;

public class RolesController : Controller
{
    private readonly ApplicationDbContext _db;

    public RolesController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _db.AppRoles
            .Include(r => r.RoleMenus).ThenInclude(rm => rm.Menu)
            .Include(r => r.UserRoles)
            .OrderByDescending(r => r.IsSystem).ThenBy(r => r.Name)
            .ToListAsync();
        return View(roles);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadMenusAsync();
        return View(new RoleFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoleFormViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        if (await _db.AppRoles.AnyAsync(r => r.Name == model.Name))
            ModelState.AddModelError(nameof(model.Name), "A role with this name already exists.");
        if (!ModelState.IsValid)
        {
            await LoadMenusAsync();
            return View(model);
        }

        var role = new AppRole { Name = model.Name, Description = model.Description };
        foreach (var menuId in await ValidMenuIdsAsync(model.SelectedMenuIds))
            role.RoleMenus.Add(new RoleMenu { MenuId = menuId });
        _db.AppRoles.Add(role);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Role '{role.Name}' created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = await _db.AppRoles.Include(r => r.RoleMenus).FirstOrDefaultAsync(r => r.Id == id);
        if (role == null) return NotFound();
        if (role.IsSystem)
        {
            TempData["Error"] = "The Admin role always has full access and cannot be edited.";
            return RedirectToAction(nameof(Index));
        }

        await LoadMenusAsync();
        return View(new RoleFormViewModel
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            SelectedMenuIds = role.RoleMenus.Select(a => a.MenuId).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RoleFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        var role = await _db.AppRoles.Include(r => r.RoleMenus).FirstOrDefaultAsync(r => r.Id == id);
        if (role == null) return NotFound();
        if (role.IsSystem) return RedirectToAction(nameof(Index));

        model.Name = model.Name?.Trim() ?? string.Empty;
        if (await _db.AppRoles.AnyAsync(r => r.Name == model.Name && r.Id != id))
            ModelState.AddModelError(nameof(model.Name), "A role with this name already exists.");
        if (!ModelState.IsValid)
        {
            await LoadMenusAsync();
            return View(model);
        }

        role.Name = model.Name;
        role.Description = model.Description;

        var wanted = (await ValidMenuIdsAsync(model.SelectedMenuIds)).ToHashSet();
        _db.RoleMenus.RemoveRange(role.RoleMenus.Where(a => !wanted.Contains(a.MenuId)));
        var existing = role.RoleMenus.Select(a => a.MenuId).ToHashSet();
        foreach (var menuId in wanted.Where(m => !existing.Contains(m)))
            role.RoleMenus.Add(new RoleMenu { MenuId = menuId });

        await _db.SaveChangesAsync();
        TempData["Success"] = $"Role '{role.Name}' updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _db.AppRoles.Include(r => r.UserRoles).FirstOrDefaultAsync(r => r.Id == id);
        if (role == null) return RedirectToAction(nameof(Index));

        if (role.IsSystem)
            TempData["Error"] = "The Admin role cannot be deleted.";
        else if (role.UserRoles.Count > 0)
            TempData["Error"] = $"Role '{role.Name}' is assigned to {role.UserRoles.Count} user(s). Remove it from them first.";
        else
        {
            _db.AppRoles.Remove(role);
            await _db.SaveChangesAsync();
            TempData["Success"] = $"Role '{role.Name}' deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMenusAsync() =>
        ViewBag.Menus = await _db.Menus.Where(m => m.IsActive).OrderBy(m => m.SortOrder).ToListAsync();

    private async Task<List<int>> ValidMenuIdsAsync(IEnumerable<int> ids)
    {
        var requested = ids.Distinct().ToList();
        return await _db.Menus.Where(m => requested.Contains(m.Id)).Select(m => m.Id).ToListAsync();
    }
}
