using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioStock
{
    ResultadoPaginado<Stock> ListarPaginado(
        string? busqueda,
        string? categoria = null,
        string? estado = null,
        bool soloStockBajo = false,
        int pagina = 1,
        int tamanoPagina = 5);
    List<string> ListarCategorias();
    Stock? ObtenerPorId(int idStock);
    int Crear(Stock item);
    int Actualizar(Stock item);
    int BajaLogica(int idStock);
}