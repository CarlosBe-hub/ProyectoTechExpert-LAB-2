using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioMarca : RepositorioBase, IRepositorioMarca
{
    public RepositorioMarca(IConfiguration configuration) : base(configuration) { }

    public List<Marca> ListarActivos()
    {
        const string sql = """
            SELECT IdMarca, Nombre, Activo
            FROM Marca
            WHERE Activo = 1
            ORDER BY Nombre;
            """;

        var lista = new List<Marca>();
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

    public Marca? ObtenerPorId(int idMarca, bool incluirInactivos = false)
    {
        var filtroActivo = incluirInactivos ? "" : " AND Activo = 1";
        var sql = $"""
            SELECT IdMarca, Nombre, Activo
            FROM Marca
            WHERE IdMarca = @id{filtroActivo}
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idMarca);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public Marca? ObtenerPorNombre(string nombre)
    {
        const string sql = """
            SELECT IdMarca, Nombre, Activo
            FROM Marca
            WHERE Nombre = @nombre
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", nombre.Trim());

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public int Crear(Marca marca)
    {
        const string sql = """
            INSERT INTO Marca (Nombre, Activo)
            VALUES (@nombre, 1);
            SELECT LAST_INSERT_ID();
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", marca.Nombre.Trim());

        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static Marca Mapear(MySqlDataReader reader) => new()
    {
        IdMarca = reader.GetInt32("IdMarca"),
        Nombre = reader.GetString("Nombre"),
        Activo = Convert.ToBoolean(reader["Activo"])
    };
}