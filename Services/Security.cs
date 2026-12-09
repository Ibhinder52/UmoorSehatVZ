using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using UmoorSehat.Data;

namespace UmoorSehat.Services;

public static class PasswordHelper
{
    private const int Iterations = 210_000;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        return $"v1.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string stored)
    {
        var parts = stored.Split('.');
        if (parts.Length != 4 || parts[0] != "v1" || !int.TryParse(parts[1], out var iterations))
            return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

public record PageInfo(string Key, string Title, string Group, string Icon);

/// <summary>All pages that can be granted to a role. Key = MVC controller name.</summary>
public static class PageCatalog
{
    public static readonly IReadOnlyList<PageInfo> Pages = new List<PageInfo>
    {
        new("Home", "Dashboard", "Main", "bi-speedometer2"),
        new("Entries", "New Entry (Visit / Event)", "Main", "bi-plus-circle"),
        new("Visits", "Doctor Visits & Revisit Reminders", "Main", "bi-clipboard2-pulse"),
        new("Events", "Events", "Main", "bi-calendar-heart"),
        new("Directory", "Directory", "Main", "bi-telephone-plus"),
        new("Doctors", "Doctor Master", "Masters", "bi-person-badge"),
        new("MedicalIssues", "Medical Issue Master", "Masters", "bi-heart-pulse"),
        new("Patients", "Patient Details Master", "Masters", "bi-people"),
        new("EmergencyContacts", "Emergency Numbers Master", "Masters", "bi-hospital"),
        new("Users", "User Management", "Administration", "bi-person-gear"),
        new("Roles", "Role & Page Access", "Administration", "bi-shield-lock"),
    };

    public static bool IsValid(string key) => Pages.Any(p => p.Key == key);
}

public enum AccessState { Allowed, Denied, InvalidUser }

/// <summary>Resolves the current user's page access from the database (once per request).</summary>
public class PageAccessService
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _http;
    private Task<(bool valid, bool isAdmin, HashSet<string> pages)>? _cache;

    public PageAccessService(ApplicationDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    private Task<(bool valid, bool isAdmin, HashSet<string> pages)> LoadAsync() => _cache ??= LoadCoreAsync();

    private async Task<(bool, bool, HashSet<string>)> LoadCoreAsync()
    {
        var principal = _http.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true ||
            !int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return (false, false, new HashSet<string>());

        var user = await _db.AppUsers.AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.IsActive,
                IsSystem = u.UserRoles.Any(ur => ur.Role!.IsSystem),
                Pages = u.UserRoles
                    .SelectMany(ur => ur.Role!.RoleMenus)
                    .Where(rm => rm.Menu!.IsActive)
                    .Select(rm => rm.Menu!.Key)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (user == null || !user.IsActive)
            return (false, false, new HashSet<string>());

        return (true, user.IsSystem, user.Pages.ToHashSet());
    }

    public async Task<bool> CanAccessAsync(string pageKey)
    {
        var (valid, isAdmin, pages) = await LoadAsync();
        return valid && (isAdmin || pages.Contains(pageKey));
    }

    public async Task<AccessState> CheckAsync(string pageKey)
    {
        var (valid, isAdmin, pages) = await LoadAsync();
        if (!valid) return AccessState.InvalidUser;
        return isAdmin || pages.Contains(pageKey) ? AccessState.Allowed : AccessState.Denied;
    }
}

/// <summary>Global filter: every page requires login, and the role must grant the controller's page.</summary>
public class PageAccessFilter : IAsyncAuthorizationFilter
{
    private readonly PageAccessService _access;

    public PageAccessFilter(PageAccessService access) => _access = access;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return;

        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        if (context.ActionDescriptor is not ControllerActionDescriptor cad)
            return;

        // Account pages (logout, change password, access denied) and the error page need login only.
        if (cad.ControllerName == "Account" || cad.ActionName == "Error")
            return;

        var state = await _access.CheckAsync(cad.ControllerName);
        if (state == AccessState.InvalidUser)
        {
            // Deleted or deactivated while signed in.
            await context.HttpContext.SignOutAsync();
            context.Result = new ChallengeResult();
        }
        else if (state == AccessState.Denied)
        {
            context.Result = new ForbidResult();
        }
    }
}
