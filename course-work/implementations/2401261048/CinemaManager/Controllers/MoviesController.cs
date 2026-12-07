using CinemaManager.Models;
using CinemaManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaManager.Controllers;

[Authorize(Roles = Roles.Admin)]
public class MoviesController(IMovieService movies) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var vm = new ListViewModel<Movie>
        {
            Advanced = User.Identity?.IsAuthenticated == true,
            Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Заглавие", FilterLabel = "Жанр",
            SortOptions = new()
            {
                ["title"] = "Заглавие (А-Я)", ["title_desc"] = "Заглавие (Я-А)",
                ["rating_desc"] = "Рейтинг (намаляващ)", ["rating"] = "Рейтинг (нарастващ)",
                ["date_desc"] = "Премиера (най-нови)", ["duration"] = "Продължителност"
            }
        };

        if (vm.Advanced)
        {
            var result = await movies.GetPageAsync(search, filter, sort, page);
            vm.SetItems(result.Items, result.Page, result.TotalPages);
        }
        else
        {
            vm.Items = await movies.GetAllAsync();
        }
        return View(vm);
    }

    public IActionResult Create() => View("Form", new Movie());

    public async Task<IActionResult> Edit(int id)
    {
        var m = await movies.GetAsync(id);
        return m == null ? NotFound() : View("Form", m);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Movie m)
    {
        if (!ModelState.IsValid) return View("Form", m);
        await movies.SaveAsync(m);
        TempData["Success"] = "Филмът е запазен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await movies.DeleteAsync(id)) TempData["Success"] = "Филмът е изтрит.";
        else TempData["Error"] = "Филмът има прожекции и не може да бъде изтрит.";
        return RedirectToAction(nameof(Index));
    }
}
