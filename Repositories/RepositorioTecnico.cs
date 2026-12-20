using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioTecnico : RepositorioBase, IRepositorioTecnico
{
    public RepositorioTecnico(IConfiguration configuration) : base(configuration) { }

    public ResultadoPaginado<Tecnico> ListarPaginado(string? busqueda, int pagina = 1, int tamanoPagina = 5)
    {
        tamanoPagina = Math.Clamp(tamanoPagina, 1, 50);
        pagina = Math.Max(1, pagina);

        var tieneFiltro = !string.IsNullOrWhiteSpace(busqueda);
        var filtroSql = tieneFiltro
            ? " AND (Nombre LIKE @busq OR Apellido LIKE @busq OR Especialidad LIKE @busq OR Email LIKE @busq OR CONCAT(Nombre, ' ', Apellido) LIKE @busq OR CONCAT(Apellido, ' ', Nombre) LIKE @busq)"
            : "";

        var sqlCount = $"SELECT COUNT(*) FROM Tecnico WHERE Activo = 1{filtroSql};";

        using var conn = ObtenerConexion();
        conn.Open();

        int total;
        using (var cmdCount = new MySqlCommand(sqlCount, conn))
        {
            if (tieneFiltro)
                cmdCount.Parameters.AddWithValue("@busq", $"%{busqueda!.Trim()}%");
            total = Convert.ToInt32(cmdCount.ExecuteScalar());
        }

        var resultado = new ResultadoPaginado<Tecnico>
        {
            TamanoPagina = tamanoPagina,
            TotalRegistros = total
        };
        resultado.PaginaActual = Math.Clamp(pagina, 1, resultado.TotalPaginas);

        if (total == 0)
            return resultado;

        var offset = (resultado.PaginaActual - 1) * tamanoPagina;
        var sqlDatos = $"""
            SELECT IdTecnico, Nombre, Apellido, Especialidad, Telefono, Email, Activo
            FROM Tecnico
            WHERE Activo = 1{filtroSql}
            ORDER BY Apellido, Nombre, IdTecnico
            LIMIT @limit OFFSET @offset;
            """;

        using var cmd = new MySqlCommand(sqlDatos, conn);
        if (tieneFiltro)
            cmd.Parameters.AddWithValue("@busq", $"%{busqueda!.Trim()}%");
        cmd.Parameters.AddWithValue("@limit", tamanoPagina);
        cmd.Parameters.AddWithValue("@offset", offset);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            resultado.Items.Add(MapearTecnico(reader));
        }

        return resultado;
    }

    public List<Tecnico> ListarTodosActivos()
    {
        const string sql = """
            SELECT IdTecnico, Nombre, Apellido, Especialidad, Telefono, Email, Activo
            FROM Tecnico
            WHERE Activo = 1
            ORDER BY Apellido, Nombre;
            """;

        var lista = new List<Tecnico>();
        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(MapearTecnico(reader));
        }

        return lista;
    }

    public Tecnico? ObtenerPorId(int idTecnico)
    {
        const string sql = """
            SELECT IdTecnico, Nombre, Apellido, Especialidad, Telefono, Email, Activo
            FROM Tecnico
            WHERE IdTecnico = @id AND Activo = 1
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idTecnico);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearTecnico(reader) : null;
    }

    public int Crear(Tecnico tecnico)
    {
        const string sql = """
            INSERT INTO Tecnico (Nombre, Apellido, Especialidad, Telefono, Email, Activo)
            VALUES (@nombre, @apellido, @especialidad, @telefono, @email, 1);
            SELECT LAST_INSERT_ID();
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", tecnico.Nombre.Trim());
        cmd.Parameters.AddWithValue("@apellido", tecnico.Apellido.Trim());
        cmd.Parameters.AddWithValue("@especialidad", tecnico.Especialidad.Trim());
        cmd.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(tecnico.Telefono) ? DBNull.Value : tecnico.Telefono.Trim());
        cmd.Parameters.AddWithValue("@email", tecnico.Email.Trim());

        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int Actualizar(Tecnico tecnico)
    {
        const string sql = """
            UPDATE Tecnico
            SET Nombre = @nombre, Apellido = @apellido, Especialidad = @especialidad, Telefono = @telefono, Email = @email
            WHERE IdTecnico = @id AND Activo = 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", tecnico.Nombre.Trim());
        cmd.Parameters.AddWithValue("@apellido", tecnico.Apellido.Trim());
        cmd.Parameters.AddWithValue("@especialidad", tecnico.Especialidad.Trim());
        cmd.Parameters.AddWithValue("@telefono", string.IsNullOrWhiteSpace(tecnico.Telefono) ? DBNull.Value : tecnico.Telefono.Trim());
        cmd.Parameters.AddWithValue("@email", tecnico.Email.Trim());
        cmd.Parameters.AddWithValue("@id", tecnico.IdTecnico);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public int BajaLogica(int idTecnico)
    {
        const string sql = "UPDATE Tecnico SET Activo = 0 WHERE IdTecnico = @id AND Activo = 1;";

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idTecnico);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static Tecnico MapearTecnico(MySqlDataReader reader)
    {
        var ordTel = reader.GetOrdinal("Telefono");

        return new Tecnico
        {
            IdTecnico = reader.GetInt32("IdTecnico"),
            Nombre = reader.GetString("Nombre"),
            Apellido = reader.GetString("Apellido"),
            Especialidad = reader.GetString("Especialidad"),
            Telefono = reader.IsDBNull(ordTel) ? null : reader.GetString(ordTel),
            Email = reader.GetString("Email"),
            Activo = Convert.ToBoolean(reader["Activo"])
        };
    }
}