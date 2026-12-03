using System.ComponentModel.DataAnnotations;

namespace MvcCampeonato.Models;

public class LoginVm
{
    [Required, EmailAddress]
    public string Correo { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public class LoginRespuesta
{
    public string Token { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Rol { get; set; } = "";
    public DateTime Expira { get; set; }
}
