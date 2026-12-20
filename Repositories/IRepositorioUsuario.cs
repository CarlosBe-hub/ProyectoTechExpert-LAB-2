using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioUsuario
{
    Usuario? ObtenerPorEmailOUsername(string identificador);
    Usuario? ObtenerPorId(int idUsuario);
    int ActualizarAvatar(int idUsuario, string? rutaAvatar);
    int ActualizarHashPassword(int idUsuario, string nuevoHash);
}