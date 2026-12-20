using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class Marca
{
    public int IdMarca { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}