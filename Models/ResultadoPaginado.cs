namespace ProyectoTechExpertWEB2.Models;

public class ResultadoPaginado<T>
{
    public List<T> Items { get; set; } = [];
    public int PaginaActual { get; set; } = 1;
    public int TamanoPagina { get; set; } = 5;
    public int TotalRegistros { get; set; }
    public int TotalPaginas => TotalRegistros == 0 ? 1 : (int)Math.Ceiling((double)TotalRegistros / TamanoPagina);
    public bool TieneAnterior => PaginaActual > 1;
    public bool TieneSiguiente => PaginaActual < TotalPaginas;
}