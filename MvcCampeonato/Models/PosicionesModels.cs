namespace MvcCampeonato.Models;

public class PosicionDto
{
    public int Posicion { get; set; }
    public int IdEquipo { get; set; }
    public string? Equipo { get; set; }
    public string? Escudo { get; set; }
    public int Pj { get; set; }
    public int Pg { get; set; }
    public int Pe { get; set; }
    public int Pp { get; set; }
    public int Gf { get; set; }
    public int Gc { get; set; }
    public int Dg { get; set; }
    public int Pts { get; set; }
}

public class PosicionesVm
{
    public List<CampeonatoDto> Campeonatos { get; set; } = new();
    public List<FechaDto> Fechas { get; set; } = new();
    public List<PosicionDto> Posiciones { get; set; } = new();
    public int? IdCampeonato { get; set; }
    public int? NumeroFecha { get; set; }
}

public class ResultadosVm
{
    public List<CampeonatoDto> Campeonatos { get; set; } = new();
    public List<FechaDto> Fechas { get; set; } = new();
    public List<PartidoDto> Partidos { get; set; } = new();
    public int? IdCampeonato { get; set; }
    public int? IdFecha { get; set; }
}
