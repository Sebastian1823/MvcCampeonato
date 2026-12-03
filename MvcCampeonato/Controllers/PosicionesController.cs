using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;
using MvcCampeonato.Services;

namespace MvcCampeonato.Controllers;

[Authorize]
public class PosicionesController : Controller
{
    private readonly ApiService _api;

    public PosicionesController(ApiService api) => _api = api;

    public async Task<IActionResult> Index(int? idCampeonato, int? numeroFecha)
    {
        var vm = new PosicionesVm { IdCampeonato = idCampeonato, NumeroFecha = numeroFecha };

        var rc = await _api.GetAsync<List<CampeonatoDto>>("api/Campeonatos");
        if (!rc.Ok) TempData["Error"] = rc.Error;
        vm.Campeonatos = rc.Data ?? new();

        if (idCampeonato.HasValue)
        {
            var rf = await _api.GetAsync<List<FechaDto>>($"api/Fechas/{idCampeonato.Value}");
            if (!rf.Ok) TempData["Error"] = rf.Error;
            vm.Fechas = rf.Data ?? new();

            var url = numeroFecha.HasValue
                ? $"api/Posiciones/{idCampeonato.Value}/{numeroFecha.Value}"
                : $"api/Posiciones/{idCampeonato.Value}";

            var rp = await _api.GetAsync<List<PosicionDto>>(url);
            if (!rp.Ok) TempData["Error"] = rp.Error;
            vm.Posiciones = rp.Data ?? new();
        }

        return View(vm);
    }
}
