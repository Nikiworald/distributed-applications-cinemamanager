using CinemaManager.Data;
using CinemaManager.Helpers;
using CinemaManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Controllers;

[Authorize(Roles = Roles.Admin)]
public class HallsController(AppDbContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var adv = User.Identity?.IsAuthenticated == true;
        var vm = new ListViewModel<Hall>
        {
            Advanced = adv, Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Име на зала", FilterLabel = "Мин. капацитет",
            SortOptions = new()
            {
                ["name"] = "Име (А-Я)", ["capacity_desc"] = "Капацитет (намаляващ)",
                ["capacity"] = "Капацитет (нарастващ)", ["floor"] = "Етаж"
            }
        };
        IEnumerable<Hall> q = await db.Halls.AsNoTracking().OrderBy(h => h.Id).ToListAsync();
        if (adv)
        {
            q = q.Where(h => h.Name.Has(search));
            if (int.TryParse(filter, out var min)) q = q.Where(h => h.Capacity >= min);
            q = sort switch
            {
                "capacity_desc" => q.OrderByDescending(h => h.Capacity),
                "capacity" => q.OrderBy(h => h.Capacity),
                "floor" => q.OrderBy(h => h.Floor),
                _ => q.OrderBy(h => h.Name)
            };
        }
        vm.SetItems(q, page);
        return View(vm);
    }

    public IActionResult Create() => View("Form", new Hall());

    public async Task<IActionResult> Edit(int id)
    {
        var h = await db.Halls.FindAsync(id);
        return h == null ? NotFound() : View("Form", h);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Hall h)
    {
        if (!ModelState.IsValid) return View("Form", h);
        if (h.Id == 0) db.Halls.Add(h); else db.Halls.Update(h);
        await db.SaveChangesAsync();
        TempData["Success"] = "Залата е запазена.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var h = await db.Halls.FindAsync(id);
        if (h != null)
        {
            if (await db.Screenings.AnyAsync(s => s.HallId == id))
                TempData["Error"] = "В залата има прожекции и тя не може да бъде изтрита.";
            else { db.Halls.Remove(h); await db.SaveChangesAsync(); TempData["Success"] = "Залата е изтрита."; }
        }
        return RedirectToAction(nameof(Index));
    }
}
