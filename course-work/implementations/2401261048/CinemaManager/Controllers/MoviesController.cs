using CinemaManager.Data;
using CinemaManager.Helpers;
using CinemaManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Controllers;

[Authorize(Roles = Roles.Admin)]
public class MoviesController(AppDbContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var adv = User.Identity?.IsAuthenticated == true;
        var vm = new ListViewModel<Movie>
        {
            Advanced = adv, Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Заглавие", FilterLabel = "Жанр",
            SortOptions = new()
            {
                ["title"] = "Заглавие (А-Я)", ["title_desc"] = "Заглавие (Я-А)",
                ["rating_desc"] = "Рейтинг (намаляващ)", ["rating"] = "Рейтинг (нарастващ)",
                ["date_desc"] = "Премиера (най-нови)", ["duration"] = "Продължителност"
            }
        };
        IEnumerable<Movie> q = await db.Movies.AsNoTracking().OrderBy(m => m.Id).ToListAsync();
        if (adv)
        {
            q = q.Where(m => m.Title.Has(search) && m.Genre.Has(filter));
            q = sort switch
            {
                "title_desc" => q.OrderByDescending(m => m.Title),
                "rating_desc" => q.OrderByDescending(m => m.Rating),
                "rating" => q.OrderBy(m => m.Rating),
                "date_desc" => q.OrderByDescending(m => m.ReleaseDate),
                "duration" => q.OrderBy(m => m.DurationMinutes),
                _ => q.OrderBy(m => m.Title)
            };
        }
        vm.SetItems(q, page);
        return View(vm);
    }

    public IActionResult Create() => View("Form", new Movie());

    public async Task<IActionResult> Edit(int id)
    {
        var m = await db.Movies.FindAsync(id);
        return m == null ? NotFound() : View("Form", m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Movie m)
    {
        if (!ModelState.IsValid) return View("Form", m);
        if (m.Id == 0) db.Movies.Add(m); else db.Movies.Update(m);
        await db.SaveChangesAsync();
        TempData["Success"] = "Филмът е запазен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await db.Movies.FindAsync(id);
        if (m != null)
        {
            if (await db.Screenings.AnyAsync(s => s.MovieId == id))
                TempData["Error"] = "Филмът има прожекции и не може да бъде изтрит.";
            else { db.Movies.Remove(m); await db.SaveChangesAsync(); TempData["Success"] = "Филмът е изтрит."; }
        }
        return RedirectToAction(nameof(Index));
    }
}
