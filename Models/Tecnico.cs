using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class Tecnico
{
    public int IdTecnico { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "La especialidad es obligatoria.")]
    [StringLength(100)]
    public string Especialidad { get; set; } = string.Empty;

    [StringLength(30)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresá un email válido.")]
    [StringLength(120)]
    public string Email { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public string NombreCompleto => $"{Apellido}, {Nombre}";
}