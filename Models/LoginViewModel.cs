using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresá tu usuario o email.")]
    [Display(Name = "Usuario o Email")]
    public string UsuarioOEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresá tu contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Recordarme")]
    public bool Recordarme { get; set; }
}
