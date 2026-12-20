using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioTipoEquipo : RepositorioBase, IRepositorioTipoEquipo
{
    public RepositorioTipoEquipo(IConfiguration configuration) : base(configuration) { }

    public List<TipoEquipo> ListarActivos()
    {
        const string sql = """
            SELECT IdTipoEquipo, Nombre, Activo
            FROM TipoEquipo
            WHERE Activo = 1
            ORDER BY Nombre;
            """;

        var lista = new List<TipoEquipo>();
        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(Mapear(reader));
        }

        return lista;
    }

    public TipoEquipo? ObtenerPorId(int idTipoEquipo, bool incluirInactivos = false)
    {
        var filtroActivo = incluirInactivos ? "" : " AND Activo = 1";
        var sql = $"""
            SELECT IdTipoEquipo, Nombre, Activo
            FROM TipoEquipo
            WHERE IdTipoEquipo = @id{filtroActivo}
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idTipoEquipo);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    private static TipoEquipo Mapear(MySqlDataReader reader) => new()
    {
        IdTipoEquipo = reader.GetInt32("IdTipoEquipo"),
        Nombre = reader.GetString("Nombre"),
        Activo = Convert.ToBoolean(reader["Activo"])
    };
}