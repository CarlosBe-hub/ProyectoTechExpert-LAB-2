using System.ComponentModel.DataAnnotations;

namespace ProyectoTechExpertWEB2.Models;

public class Stock
{
    public int IdStock { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(60)]
    public string Categoria { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "La cantidad no puede ser negativa.")]
    public int Cantidad { get; set; }

    [Range(typeof(decimal), "0", "99999999", ErrorMessage = "Ingresá un precio válido.")]
    public decimal PrecioUnitario { get; set; }

    [StringLength(255)]
    public string? Descripcion { get; set; }

    public string? Imagen { get; set; }

    [Required(ErrorMessage = "El estado es obligatorio.")]
    [StringLength(30)]
    public string Estado { get; set; } = "Disponible";

    public DateTime FechaIngreso { get; set; }

    public bool Activo { get; set; } = true;

    public bool StockBajo => Cantidad <= 5;
}