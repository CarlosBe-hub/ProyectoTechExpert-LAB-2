using MySql.Data.MySqlClient;

namespace ProyectoTechExpertWEB2.Repositories;

public abstract class RepositorioBase
{
    private readonly string _connectionString;

    protected RepositorioBase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("TechExpert")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'TechExpert' en appsettings.json.");
    }

    protected MySqlConnection ObtenerConexion()
    {
        return new MySqlConnection(_connectionString);
    }
}