using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;
using MvcCampeonato.Services;

namespace MvcCampeonato.Controllers;

[Authorize(Roles = "Administrador")]
public class CampeonatosController : Controller
{
    private readonly ApiService _api;

    public CampeonatosController(ApiService api) => _api = api;

    public async Task<IActionResult> Index()
    {
        var r = await _api.GetAsync<List<CampeonatoDto>>("api/Campeonatos");
        if (!r.Ok) TempData["Error"] = r.Error;
        return View(r.Data ?? new List<CampeonatoDto>());
    }

    [HttpGet]
    public IActionResult Create() => View(new CampeonatoVm());

    [HttpPost]
    public async Task<IActionResult> Create(CampeonatoVm vm)
    {
        if (vm.FechaFin < vm.FechaInicio)
            ModelState.AddModelError(nameof(vm.FechaFin), "La fecha de fin no puede ser anterior a la de inicio.");

        if (!ModelState.IsValid) return View(vm);

        var r = await _api.PostAsync<CampeonatoDto>("api/Campeonatos", new
        {
            nombre = vm.Nombre,
            anio = vm.Anio,
            fechaInicio = vm.FechaInicio,
            fechaFin = vm.FechaFin,
            estado = vm.Estado
        });

        if (!r.Ok)
        {
            ModelState.AddModelError("", r.Error ?? "No se pudo crear el campeonato.");
            return View(vm);
        }

        TempData["Ok"] = "Campeonato creado.";
        return RedirectToAction(nameof(Index));
    }
}
