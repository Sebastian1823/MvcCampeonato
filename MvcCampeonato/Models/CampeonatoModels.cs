using System.ComponentModel.DataAnnotations;

namespace MvcCampeonato.Models;

public class CampeonatoDto
{
    public int IdCampeonato { get; set; }
    public string? Nombre { get; set; }
    public int Anio { get; set; }
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFin { get; set; }
    public string? Estado { get; set; }
}

public class CampeonatoVm
{
    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [Range(2000, 2100, ErrorMessage = "El año debe estar entre 2000 y 2100")]
    [Display(Name = "Año")]
    public int Anio { get; set; } = DateTime.Today.Year;

    [Display(Name = "Fecha de inicio")]
    public DateOnly FechaInicio { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Fecha de fin")]
    public DateOnly FechaFin { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(3));

    [Required(ErrorMessage = "El estado es obligatorio"), StringLength(20)]
    public string Estado { get; set; } = "";
}
