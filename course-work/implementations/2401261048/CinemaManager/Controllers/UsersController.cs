using CinemaManager.Helpers;
using CinemaManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaManager.Controllers;

///  достъп само за администратори
[Authorize(Roles = Roles.Admin)]
public class UsersController(UserManager<IdentityUser> users) : Controller
{
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var vm = new ListViewModel<UserRow>
        {
            Advanced = true, Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Имейл", FilterLabel = "Роля (Administrator / User)",
            SortOptions = new() { ["email"] = "Имейл (А-Я)", ["email_desc"] = "Имейл (Я-А)", ["role"] = "Роля" }
        };
        var rows = new List<UserRow>();
        foreach (var u in users.Users.ToList())
        {
            var roles = await users.GetRolesAsync(u);
            rows.Add(new UserRow { Id = u.Id, Email = u.Email ?? "", Role = roles.FirstOrDefault() ?? "—" });
        }
        IEnumerable<UserRow> q = rows.Where(r => r.Email.Has(search) && r.Role.Has(filter));
        q = sort switch
        {
            "email_desc" => q.OrderByDescending(r => r.Email),
            "role" => q.OrderBy(r => r.Role).ThenBy(r => r.Email),
            _ => q.OrderBy(r => r.Email)
        };
        vm.SetItems(q, page);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetRole(string id, string role)
    {
        var u = await users.FindByIdAsync(id);
        if (u == null || (role != Roles.Admin && role != Roles.User)) return RedirectToAction(nameof(Index));
        if (u.Id == users.GetUserId(User)) { TempData["Error"] = "Не можете да променяте собствената си роля."; return RedirectToAction(nameof(Index)); }
        await users.RemoveFromRolesAsync(u, await users.GetRolesAsync(u));
        await users.AddToRoleAsync(u, role);
        TempData["Success"] = $"Ролята на {u.Email} е променена на {role}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var u = await users.FindByIdAsync(id);
        if (u == null) return RedirectToAction(nameof(Index));
        if (u.Id == users.GetUserId(User)) { TempData["Error"] = "Не можете да изтриете себе си."; return RedirectToAction(nameof(Index)); }
        await users.DeleteAsync(u);
        TempData["Success"] = "Потребителят е изтрит.";
        return RedirectToAction(nameof(Index));
    }
}
