using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;
using MvcCampeonato.Services;

namespace MvcCampeonato.Controllers;

public class AccountController : Controller
{
    private readonly ApiService _api;

    public AccountController(ApiService api) => _api = api;

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(LoginVm vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var r = await _api.PostAsync<LoginRespuesta>("api/Auth/login",
            new { correo = vm.Correo, password = vm.Password });

        if (!r.Ok || r.Data == null)
        {
            ModelState.AddModelError("", r.Error ?? "No se pudo iniciar sesión.");
            return View(vm);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, r.Data.Nombre),
            new(ClaimTypes.Email, r.Data.Correo),
            new(ClaimTypes.Role, r.Data.Rol),
            new("token", r.Data.Token)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { ExpiresUtc = r.Data.Expira, IsPersistent = false });

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    public IActionResult AccesoDenegado() => View();
}
