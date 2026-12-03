namespace MvcCampeonato.Models;

public class FechaDto
{
    public int IdFecha { get; set; }
    public int IdCampeonato { get; set; }
    public int NumeroFecha { get; set; }
    public DateOnly FechaProgramada { get; set; }
    public int TotalPartidos { get; set; }
}

public class FixtureRespuestaDto
{
    public int IdCampeonato { get; set; }
    public int TotalFechas { get; set; }
    public int TotalPartidos { get; set; }
    public string? Mensaje { get; set; }
}

public class PartidoDto
{
    public int IdPartido { get; set; }
    public int IdFecha { get; set; }
    public int NumeroFecha { get; set; }
    public int IdEquipoLocal { get; set; }
    public string? EquipoLocal { get; set; }
    public string? EscudoLocal { get; set; }
    public int IdEquipoVisitante { get; set; }
    public string? EquipoVisitante { get; set; }
    public string? EscudoVisitante { get; set; }
    public DateTime FechaHora { get; set; }
    public string? Estadio { get; set; }
    public string? Estado { get; set; }
    public int? GolesLocal { get; set; }
    public int? GolesVisitante { get; set; }
}

public class FixtureIndexVm
{
    public List<CampeonatoDto> Campeonatos { get; set; } = new();
    public int? IdCampeonato { get; set; }
    public List<FechaDto> Fechas { get; set; } = new();
}
