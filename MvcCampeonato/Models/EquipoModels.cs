using System.ComponentModel.DataAnnotations;

namespace MvcCampeonato.Models;

public class EquipoDto
{
    public int IdEquipo { get; set; }
    public string? Nombre { get; set; }
    public string? Ciudad { get; set; }
    public string? Estadio { get; set; }
    public string? Entrenador { get; set; }
    public string? Escudo { get; set; }
    public bool Estado { get; set; }
}

public class EquipoVm
{
    public int IdEquipo { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(100)]
    public string Nombre { get; set; } = "";

    [StringLength(100)]
    public string? Ciudad { get; set; }

    [StringLength(100)]
    public string? Estadio { get; set; }

    [StringLength(100)]
    public string? Entrenador { get; set; }

    [StringLength(300), Display(Name = "Escudo (URL de la imagen)")]
    public string? Escudo { get; set; }

    public bool Estado { get; set; } = true;
}
