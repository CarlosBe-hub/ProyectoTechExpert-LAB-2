using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class Cliente
{
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [StringLength(30)]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Ingresá un email válido.")]
    [StringLength(120)]
    public string? Email { get; set; }

    [Required(ErrorMessage = "El DNI es obligatorio.")]
    [StringLength(20)]
    public string DNI { get; set; } = string.Empty;

    [StringLength(180)]
    [Display(Name = "Dirección")]
    public string? Direccion { get; set; }

    public bool Activo { get; set; } = true;

    public string NombreCompleto => $"{Apellido}, {Nombre}";
}