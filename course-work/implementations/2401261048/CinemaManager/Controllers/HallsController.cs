using CinemaManager.Models;
using CinemaManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaManager.Controllers;

[Authorize(Roles = Roles.Admin)]
public class HallsController(IHallService halls) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, string? filter, string? sort, int page = 1)
    {
        var vm = new ListViewModel<Hall>
        {
            Advanced = User.Identity?.IsAuthenticated == true,
            Search = search, Filter = filter, Sort = sort,
            SearchLabel = "Име на зала", FilterLabel = "Мин. капацитет",
            SortOptions = new()
            {
                ["name"] = "Име (А-Я)", ["capacity_desc"] = "Капацитет (намаляващ)",
                ["capacity"] = "Капацитет (нарастващ)", ["floor"] = "Етаж"
            }
        };

        if (vm.Advanced)
        {
            var result = await halls.GetPageAsync(search, filter, sort, page);
            vm.SetItems(result.Items, result.Page, result.TotalPages);
        }
        else
        {
            vm.Items = await halls.GetAllAsync();
        }
        return View(vm);
    }

    public IActionResult Create() => View("Form", new Hall());

    public async Task<IActionResult> Edit(int id)
    {
        var h = await halls.GetAsync(id);
        return h == null ? NotFound() : View("Form", h);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Hall h)
    {
        if (!ModelState.IsValid) return View("Form", h);
        await halls.SaveAsync(h);
        TempData["Success"] = "Залата е запазена.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await halls.DeleteAsync(id)) TempData["Success"] = "Залата е изтрита.";
        else TempData["Error"] = "В залата има прожекции и тя не може да бъде изтрита.";
        return RedirectToAction(nameof(Index));
    }
}
