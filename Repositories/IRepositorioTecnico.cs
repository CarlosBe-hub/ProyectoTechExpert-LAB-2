using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioTecnico
{
    ResultadoPaginado<Tecnico> ListarPaginado(string? busqueda, int pagina = 1, int tamanoPagina = 5);
    List<Tecnico> ListarTodosActivos();
    Tecnico? ObtenerPorId(int idTecnico);
    int Crear(Tecnico tecnico);
    int Actualizar(Tecnico tecnico);
    int BajaLogica(int idTecnico);
}