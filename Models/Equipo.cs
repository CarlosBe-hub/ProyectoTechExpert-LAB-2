using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class Equipo
{
    public int IdEquipo { get; set; }

    [Required(ErrorMessage = "Seleccioná un tipo de equipo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un tipo de equipo válido.")]
    [Display(Name = "Tipo de equipo")]
    public int IdTipoEquipo { get; set; }

    [Required(ErrorMessage = "Seleccioná una marca.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná una marca válida.")]
    [Display(Name = "Marca")]
    public int IdMarca { get; set; }

    [Required(ErrorMessage = "El modelo es obligatorio.")]
    [StringLength(80)]
    public string Modelo { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "N° de serie")]
    public string? NroSerie { get; set; }

    public string? Foto { get; set; }

    [Required(ErrorMessage = "Seleccioná un cliente.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un cliente válido.")]
    [Display(Name = "Cliente")]
    public int IdCliente { get; set; }

    public bool Activo { get; set; } = true;

    // Solo lectura (cargados por JOIN)
    public string? TipoNombre { get; set; }
    public string? MarcaNombre { get; set; }
    public string? NombreCliente { get; set; }
}