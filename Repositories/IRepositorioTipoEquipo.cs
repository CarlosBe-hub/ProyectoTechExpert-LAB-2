using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioTipoEquipo
{
    List<TipoEquipo> ListarActivos();
    TipoEquipo? ObtenerPorId(int idTipoEquipo, bool incluirInactivos = false);
}