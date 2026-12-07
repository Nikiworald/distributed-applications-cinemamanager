using CinemaManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaManager.Controllers;

public class AccountController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(m);
        var r = await signIn.PasswordSignInAsync(m.Email, m.Password, m.RememberMe, false);
        if (r.Succeeded)
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Movies");
        ModelState.AddModelError("", "Невалиден имейл или парола.");
        return View(m);
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var u = new IdentityUser { UserName = m.Email, Email = m.Email, EmailConfirmed = true };
        var r = await users.CreateAsync(u, m.Password);
        if (!r.Succeeded)
        {
            foreach (var e in r.Errors) ModelState.AddModelError("", e.Description);
            return View(m);
        }
        await users.AddToRoleAsync(u, Roles.User);   // нов потребител = Ниво 1(user)
        await signIn.SignInAsync(u, false);
        return RedirectToAction("Index", "Movies");
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Movies");
    }

    public IActionResult AccessDenied() => View();
}
