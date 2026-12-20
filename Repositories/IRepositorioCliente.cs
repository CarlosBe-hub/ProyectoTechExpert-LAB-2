using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public interface IRepositorioCliente
{
    ResultadoPaginado<Cliente> ListarPaginado(string? busqueda, int pagina = 1, int tamanoPagina = 5);
    Cliente? ObtenerPorId(int idCliente, bool incluirInactivos = false);
    int Crear(Cliente cliente);
    int Actualizar(Cliente cliente);
    int BajaLogica(int idCliente);
}