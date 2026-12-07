using CinemaManager.Models;
using CinemaManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaManager.Controllers;

[Authorize(Roles = Roles.Admin)]
public class ScreeningsController(IScreeningService screenings, IMovieService movies, IHallService halls) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var vm = new ListViewModel<Screening>
        {
            Advanced = User.Identity?.IsAuthenticated == true,
            Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Филм", FilterLabel = "Зала или език",
            SortOptions = new()
            {
                ["start"] = "Начало (най-рано)", ["start_desc"] = "Начало (най-късно)",
                ["price"] = "Цена (нарастваща)", ["price_desc"] = "Цена (намаляваща)", ["movie"] = "Филм (А-Я)"
            }
        };

        if (vm.Advanced)
        {
            var result = await screenings.GetPageAsync(search, filter, sort, page);
            vm.SetItems(result.Items, result.Page, result.TotalPages);
        }
        else
        {
            vm.Items = await screenings.GetAllAsync();
        }
        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        await LoadLists();
        return View("Form", new Screening());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var s = await screenings.GetAsync(id);
        if (s == null) return NotFound();
        await LoadLists();
        return View("Form", s);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Screening s)
    {
        if (ModelState.IsValid)
        {
            var error = await screenings.SaveAsync(s);
            if (error == null)
            {
                TempData["Success"] = "Прожекцията е запазена.";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(nameof(s.AvailableSeats), error);
        }
        await LoadLists();
        return View("Form", s);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await screenings.DeleteAsync(id);
        TempData["Success"] = "Прожекцията е изтрита.";
        return RedirectToAction(nameof(Index));
    }

    // пълни падащите менюта във формата
    private async Task LoadLists()
    {
        var allMovies = await movies.GetAllAsync();
        var allHalls = await halls.GetAllAsync();
        ViewBag.Movies = allMovies.OrderBy(m => m.Title)
            .Select(m => new SelectListItem(m.Title, m.Id.ToString())).ToList();
        ViewBag.Halls = allHalls.OrderBy(h => h.Name)
            .Select(h => new SelectListItem(h.Name, h.Id.ToString())).ToList();
    }
}
