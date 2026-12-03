using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;
using MvcCampeonato.Services;

namespace MvcCampeonato.Controllers;

[Authorize(Roles = "Administrador")]
public class FixtureController : Controller
{
    private readonly ApiService _api;

    public FixtureController(ApiService api) => _api = api;

    public async Task<IActionResult> Index(int? idCampeonato)
    {
        var vm = new FixtureIndexVm { IdCampeonato = idCampeonato };

        var rc = await _api.GetAsync<List<CampeonatoDto>>("api/Campeonatos");
        if (!rc.Ok) TempData["Error"] = rc.Error;
        vm.Campeonatos = rc.Data ?? new();

        if (idCampeonato.HasValue)
        {
            var rf = await _api.GetAsync<List<FechaDto>>($"api/Fechas/{idCampeonato.Value}");
            if (!rf.Ok) TempData["Error"] = rf.Error;
            vm.Fechas = rf.Data ?? new();
        }

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Generar(int idCampeonato)
    {
        var r = await _api.PostAsync<FixtureRespuestaDto>($"api/Fechas/generar/{idCampeonato}");

        if (r.Ok) TempData["Ok"] = r.Data?.Mensaje ?? "Fixture generado.";
        else TempData["Error"] = r.Error;

        return RedirectToAction(nameof(Index), new { idCampeonato });
    }

    public async Task<IActionResult> Partidos(int idFecha, int idCampeonato)
    {
        var r = await _api.GetAsync<List<PartidoDto>>($"api/Partidos/{idFecha}");
        if (!r.Ok) TempData["Error"] = r.Error;

        ViewData["IdCampeonato"] = idCampeonato;
        return View(r.Data ?? new List<PartidoDto>());
    }
}
