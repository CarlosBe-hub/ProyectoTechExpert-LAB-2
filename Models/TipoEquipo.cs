using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class TipoEquipo
{
    public int IdTipoEquipo { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}