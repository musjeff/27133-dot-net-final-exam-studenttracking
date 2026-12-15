using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTrackWeb.Data;
using StudentTrackWeb.Models;

namespace StudentTrackWeb.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly UserRepository _users;
    public AccountController(UserRepository users) => _users = users;

    // ---------- Register ----------
    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel m)
    {
        if (!ModelState.IsValid) return View(m);
        try
        {
            string username = m.Username.Trim();
            if (_users.UsernameExists(username))
            {
                ModelState.AddModelError(nameof(RegisterViewModel.Username), "Username already exists.");
                return View(m);
            }

            _users.Insert(username, PasswordHelper.Hash(m.Password));
            TempData["Success"] = "Account created successfully. Please log in.";
            return RedirectToAction(nameof(Login));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Database error: " + ex.Message);
            return View(m);
        }
    }

    // ---------- Login ----------
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel m, string? returnUrl)
    {
        ViewBag.ReturnUrl = returnUrl;
        if (!ModelState.IsValid) return View(m);

        try
        {
            string username = m.Username.Trim();
            var user = _users.GetByUsername(username);
            if (user == null || !PasswordHelper.Verify(m.Password, user.Value.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View(m);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Value.UserId.ToString()),
                new Claim(ClaimTypes.Name, username)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Database error: " + ex.Message);
            return View(m);
        }
    }

    // ---------- Logout ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}