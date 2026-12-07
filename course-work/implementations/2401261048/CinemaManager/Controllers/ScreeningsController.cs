using CinemaManager.Data;
using CinemaManager.Helpers;
using CinemaManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Controllers;

[Authorize(Roles = Roles.Admin)]
public class ScreeningsController(AppDbContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var adv = User.Identity?.IsAuthenticated == true;
        var vm = new ListViewModel<Screening>
        {
            Advanced = adv, Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Филм", FilterLabel = "Зала или език",
            SortOptions = new()
            {
                ["start"] = "Начало (най-рано)", ["start_desc"] = "Начало (най-късно)",
                ["price"] = "Цена (нарастваща)", ["price_desc"] = "Цена (намаляваща)", ["movie"] = "Филм (А-Я)"
            }
        };
        IEnumerable<Screening> q = await db.Screenings.AsNoTracking()
            .Include(s => s.Movie).Include(s => s.Hall).OrderBy(s => s.Id).ToListAsync();
        if (adv)
        {
            q = q.Where(s => s.Movie!.Title.Has(search) && (s.Hall!.Name.Has(filter) || s.Language.Has(filter)));
            q = sort switch
            {
                "start_desc" => q.OrderByDescending(s => s.StartTime),
                "price" => q.OrderBy(s => s.TicketPrice),
                "price_desc" => q.OrderByDescending(s => s.TicketPrice),
                "movie" => q.OrderBy(s => s.Movie!.Title),
                _ => q.OrderBy(s => s.StartTime)
            };
        }
        vm.SetItems(q, page);
        return View(vm);
    }

    public async Task<IActionResult> Create() { await LoadLists(); return View("Form", new Screening()); }

    public async Task<IActionResult> Edit(int id)
    {
        var s = await db.Screenings.FindAsync(id);
        if (s == null) return NotFound();
        await LoadLists();
        return View("Form", s);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Screening s)
    {
        var hall = await db.Halls.FindAsync(s.HallId);
        if (hall != null && s.AvailableSeats > hall.Capacity)
            ModelState.AddModelError(nameof(s.AvailableSeats), $"Свободните места не може да надвишават капацитета на залата ({hall.Capacity}).");
        if (!ModelState.IsValid) { await LoadLists(); return View("Form", s); }
        if (s.Id == 0) db.Screenings.Add(s); else db.Screenings.Update(s);
        await db.SaveChangesAsync();
        TempData["Success"] = "Прожекцията е запазена.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await db.Screenings.FindAsync(id);
        if (s != null) { db.Screenings.Remove(s); await db.SaveChangesAsync(); TempData["Success"] = "Прожекцията е изтрита."; }
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadLists()
    {
        ViewBag.Movies = await db.Movies.OrderBy(m => m.Title)
            .Select(m => new SelectListItem(m.Title, m.Id.ToString())).ToListAsync();
        ViewBag.Halls = await db.Halls.OrderBy(h => h.Name)
            .Select(h => new SelectListItem(h.Name, h.Id.ToString())).ToListAsync();
    }
}
