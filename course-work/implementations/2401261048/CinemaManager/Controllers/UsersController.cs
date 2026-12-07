using CinemaManager.Models;
using CinemaManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaManager.Controllers;

///  достъп само за администратори
[Authorize(Roles = Roles.Admin)]
public class UsersController(UserManager<IdentityUser> users, IUserService userService) : Controller
{
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var vm = new ListViewModel<UserRow>
        {
            Advanced = true, Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Имейл", FilterLabel = "Роля (Administrator / User)",
            SortOptions = new() { ["email"] = "Имейл (А-Я)", ["email_desc"] = "Имейл (Я-А)", ["role"] = "Роля" }
        };
        var result = await userService.GetPageAsync(search, filter, sort, page);
        vm.SetItems(result.Items, result.Page, result.TotalPages);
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
