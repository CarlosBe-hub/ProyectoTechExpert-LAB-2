using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioMarca
{
    List<Marca> ListarActivos();
    Marca? ObtenerPorId(int idMarca, bool incluirInactivos = false);
    Marca? ObtenerPorNombre(string nombre);
    int Crear(Marca marca);
}