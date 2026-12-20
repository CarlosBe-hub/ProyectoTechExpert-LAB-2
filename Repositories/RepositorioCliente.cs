using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioCliente : RepositorioBase, IRepositorioCliente
{
    public RepositorioCliente(IConfiguration configuration) : base(configuration) { }

    public ResultadoPaginado<Cliente> ListarPaginado(string? busqueda, int pagina = 1, int tamanoPagina = 5)
    {
        tamanoPagina = Math.Clamp(tamanoPagina, 1, 50);
        pagina = Math.Max(1, pagina);

        var tieneFiltro = !string.IsNullOrWhiteSpace(busqueda);
        var filtroSql = tieneFiltro
            ? " AND (Nombre LIKE @busq OR Apellido LIKE @busq OR DNI LIKE @busq OR Telefono LIKE @busq OR Email LIKE @busq OR CONCAT(Nombre, ' ', Apellido) LIKE @busq OR CONCAT(Apellido, ' ', Nombre) LIKE @busq)"
            : "";

        var sqlCount = $"SELECT COUNT(*) FROM Cliente WHERE Activo = 1{filtroSql};";

        using var conn = ObtenerConexion();
        conn.Open();

        int total;
        using (var cmdCount = new MySqlCommand(sqlCount, conn))
        {
            if (tieneFiltro)
                cmdCount.Parameters.AddWithValue("@busq", $"%{busqueda!.Trim()}%");
            total = Convert.ToInt32(cmdCount.ExecuteScalar());
        }

        var resultado = new ResultadoPaginado<Cliente>
        {
            TamanoPagina = tamanoPagina,
            TotalRegistros = total
        };
        resultado.PaginaActual = Math.Clamp(pagina, 1, resultado.TotalPaginas);

        if (total == 0)
            return resultado;

        var offset = (resultado.PaginaActual - 1) * tamanoPagina;
        var sqlDatos = $"""
            SELECT IdCliente, Nombre, Apellido, Telefono, Email, DNI, Direccion, Activo
            FROM Cliente
            WHERE Activo = 1{filtroSql}
            ORDER BY Apellido, Nombre, IdCliente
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
            resultado.Items.Add(MapearCliente(reader));
        }

        return resultado;
    }

    public Cliente? ObtenerPorId(int idCliente, bool incluirInactivos = false)
    {
        var filtroActivo = incluirInactivos ? "" : " AND Activo = 1";
        var sql = $"""
            SELECT IdCliente, Nombre, Apellido, Telefono, Email, DNI, Direccion, Activo
            FROM Cliente
            WHERE IdCliente = @id{filtroActivo}
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idCliente);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearCliente(reader) : null;
    }

    public int Crear(Cliente cliente)
    {
        const string sql = """
            INSERT INTO Cliente (Nombre, Apellido, Telefono, Email, DNI, Direccion, Activo)
            VALUES (@nombre, @apellido, @telefono, @email, @dni, @direccion, 1);
            SELECT LAST_INSERT_ID();
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", cliente.Nombre.Trim());
        cmd.Parameters.AddWithValue("@apellido", cliente.Apellido.Trim());
        cmd.Parameters.AddWithValue("@telefono", cliente.Telefono.Trim());
        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(cliente.Email) ? DBNull.Value : cliente.Email.Trim());
        cmd.Parameters.AddWithValue("@dni", cliente.DNI.Trim());
        cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(cliente.Direccion) ? DBNull.Value : cliente.Direccion.Trim());

        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int Actualizar(Cliente cliente)
    {
        const string sql = """
            UPDATE Cliente
            SET Nombre = @nombre, Apellido = @apellido, Telefono = @telefono, Email = @email, DNI = @dni, Direccion = @direccion
            WHERE IdCliente = @id AND Activo = 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", cliente.Nombre.Trim());
        cmd.Parameters.AddWithValue("@apellido", cliente.Apellido.Trim());
        cmd.Parameters.AddWithValue("@telefono", cliente.Telefono.Trim());
        cmd.Parameters.AddWithValue("@email", string.IsNullOrWhiteSpace(cliente.Email) ? DBNull.Value : cliente.Email.Trim());
        cmd.Parameters.AddWithValue("@dni", cliente.DNI.Trim());
        cmd.Parameters.AddWithValue("@direccion", string.IsNullOrWhiteSpace(cliente.Direccion) ? DBNull.Value : cliente.Direccion.Trim());
        cmd.Parameters.AddWithValue("@id", cliente.IdCliente);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public int BajaLogica(int idCliente)
    {
        const string sql = "UPDATE Cliente SET Activo = 0 WHERE IdCliente = @id AND Activo = 1;";

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idCliente);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static Cliente MapearCliente(MySqlDataReader reader)
    {
        var ordEmail = reader.GetOrdinal("Email");
        var ordDir = reader.GetOrdinal("Direccion");

        return new Cliente
        {
            IdCliente = reader.GetInt32("IdCliente"),
            Nombre = reader.GetString("Nombre"),
            Apellido = reader.GetString("Apellido"),
            Telefono = reader.GetString("Telefono"),
            Email = reader.IsDBNull(ordEmail) ? null : reader.GetString(ordEmail),
            DNI = reader.GetString("DNI"),
            Direccion = reader.IsDBNull(ordDir) ? null : reader.GetString(ordDir),
            Activo = Convert.ToBoolean(reader["Activo"])
        };
    }
}