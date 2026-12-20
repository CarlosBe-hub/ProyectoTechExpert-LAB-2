using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioEquipo
{
    ResultadoPaginado<Equipo> ListarPaginado(string? busqueda, int? idCliente = null, int? idTipoEquipo = null, int pagina = 1, int tamanoPagina = 5);
    Equipo? ObtenerPorId(int idEquipo);
    int Crear(Equipo equipo);
    int Actualizar(Equipo equipo);
    int BajaLogica(int idEquipo);
}