using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;
using MvcCampeonato.Services;

namespace MvcCampeonato.Controllers;

[Authorize(Roles = "Administrador")]
public class EquiposController : Controller
{
    private static readonly string[] ExtensionesPermitidas = { ".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg" };
    private const long TamanoMaximo = 2 * 1024 * 1024; // 2 MB

    private readonly ApiService _api;
    private readonly IWebHostEnvironment _env;

    public EquiposController(ApiService api, IWebHostEnvironment env)
    {
        _api = api;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var r = await _api.GetAsync<List<EquipoDto>>("api/Equipos");
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data ?? new List<EquipoDto>());
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new EquipoVm());

    [HttpPost]
    public async Task<IActionResult> Create(EquipoVm vm, IFormFile? archivoEscudo)
    {
        if (!ModelState.IsValid) return View("Form", vm);

        if (!await AplicarEscudoAsync(vm, archivoEscudo))
            return View("Form", vm);

        var r = await _api.PostAsync<EquipoDto>("api/Equipos", Cuerpo(vm));
        if (!r.Ok)
        {
            ModelState.AddModelError("", r.Error ?? "No se pudo crear el equipo.");
            return View("Form", vm);
        }

        TempData["Ok"] = "Equipo creado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var r = await _api.GetAsync<EquipoDto>($"api/Equipos/{id}");
        if (!r.Ok || r.Data == null)
        {
            TempData["Error"] = r.Error ?? "Equipo no encontrado.";
            return RedirectToAction(nameof(Index));
        }

        var e = r.Data;
        return View("Form", new EquipoVm
        {
            IdEquipo = e.IdEquipo,
            Nombre = e.Nombre ?? "",
            Ciudad = e.Ciudad,
            Estadio = e.Estadio,
            Entrenador = e.Entrenador,
            Escudo = e.Escudo,
            Estado = e.Estado
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EquipoVm vm, IFormFile? archivoEscudo)
    {
        vm.IdEquipo = id;
        if (!ModelState.IsValid) return View("Form", vm);

        if (!await AplicarEscudoAsync(vm, archivoEscudo))
            return View("Form", vm);

        var r = await _api.PutAsync<object>($"api/Equipos/{id}", Cuerpo(vm));
        if (!r.Ok)
        {
            ModelState.AddModelError("", r.Error ?? "No se pudo guardar el equipo.");
            return View("Form", vm);
        }

        TempData["Ok"] = "Equipo actualizado.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await _api.DeleteAsync<object>($"api/Equipos/{id}");
        if (r.Ok) TempData["Ok"] = "Equipo eliminado.";
        else TempData["Error"] = r.Error;
        return RedirectToAction(nameof(Index));
    }

    // Si se eligió una imagen, la guarda en wwwroot/escudos y deja la ruta en vm.Escudo.
    // Si no se eligió, conserva el escudo que ya traía el equipo.
    private async Task<bool> AplicarEscudoAsync(EquipoVm vm, IFormFile? archivo)
    {
        if (archivo == null || archivo.Length == 0) return true;

        var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (!ExtensionesPermitidas.Contains(ext))
        {
            ModelState.AddModelError("", "El escudo debe ser una imagen (png, jpg, jpeg, webp, gif o svg).");
            return false;
        }
        if (archivo.Length > TamanoMaximo)
        {
            ModelState.AddModelError("", "El escudo no debe pesar más de 2 MB.");
            return false;
        }

        var carpeta = Path.Combine(_env.WebRootPath, "escudos");
        Directory.CreateDirectory(carpeta);

        var nombreArchivo = $"{Slug(vm.Nombre)}-{Guid.NewGuid().ToString("N")[..6]}{ext}";
        var rutaFisica = Path.Combine(carpeta, nombreArchivo);

        await using (var fs = new FileStream(rutaFisica, FileMode.Create))
            await archivo.CopyToAsync(fs);

        ModelState.Remove(nameof(vm.Escudo)); // para que la vista use el valor nuevo
        vm.Escudo = "/escudos/" + nombreArchivo;
        return true;
    }

    private static string Slug(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return "equipo";
        var sb = new StringBuilder();
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        var s = Regex.Replace(sb.ToString().ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        return s.Length == 0 ? "equipo" : s;
    }

    private static object Cuerpo(EquipoVm vm) => new
    {
        nombre = vm.Nombre,
        ciudad = vm.Ciudad,
        estadio = vm.Estadio,
        entrenador = vm.Entrenador,
        escudo = vm.Escudo,
        estado = vm.Estado
    };
}
