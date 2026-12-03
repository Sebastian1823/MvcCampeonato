using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MvcCampeonato.Models;
using MvcCampeonato.Services;

namespace MvcCampeonato.Controllers;

[Authorize]
public class ResultadosController : Controller
{
    private readonly ApiService _api;

    public ResultadosController(ApiService api) => _api = api;

    public async Task<IActionResult> Index(int? idCampeonato, int? idFecha)
    {
        var vm = new ResultadosVm { IdCampeonato = idCampeonato, IdFecha = idFecha };

        var rc = await _api.GetAsync<List<CampeonatoDto>>("api/Campeonatos");
        if (!rc.Ok) TempData["Error"] = rc.Error;
        vm.Campeonatos = rc.Data ?? new();

        if (idCampeonato.HasValue)
        {
            var rf = await _api.GetAsync<List<FechaDto>>($"api/Fechas/{idCampeonato.Value}");
            if (!rf.Ok) TempData["Error"] = rf.Error;
            vm.Fechas = rf.Data ?? new();
        }

        if (idFecha.HasValue)
        {
            var rp = await _api.GetAsync<List<PartidoDto>>($"api/Partidos/{idFecha.Value}");
            if (!rp.Ok) TempData["Error"] = rp.Error;
            vm.Partidos = rp.Data ?? new();
        }

        return View(vm);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Guardar(int idPartido, int golesLocal, int golesVisitante, int idCampeonato, int idFecha)
    {
        if (golesLocal < 0 || golesVisitante < 0)
        {
            TempData["Error"] = "Los goles no pueden ser negativos.";
        }
        else
        {
            var r = await _api.PutAsync<PartidoDto>($"api/Partidos/{idPartido}/resultado",
                new { golesLocal, golesVisitante });

            if (r.Ok) TempData["Ok"] = "Resultado guardado.";
            else TempData["Error"] = r.Error;
        }

        return RedirectToAction(nameof(Index), new { idCampeonato, idFecha });
    }
}
