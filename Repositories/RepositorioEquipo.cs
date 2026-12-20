using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioEquipo : RepositorioBase, IRepositorioEquipo
{
    public RepositorioEquipo(IConfiguration configuration) : base(configuration) { }

    public ResultadoPaginado<Equipo> ListarPaginado(string? busqueda, int? idCliente = null, int? idTipoEquipo = null, int pagina = 1, int tamanoPagina = 5)
    {
        tamanoPagina = Math.Clamp(tamanoPagina, 1, 50);
        pagina = Math.Max(1, pagina);

        var condiciones = "e.Activo = 1";
        if (idCliente.HasValue)
            condiciones += " AND e.IdCliente = @idCliente";
        if (idTipoEquipo.HasValue)
            condiciones += " AND e.IdTipoEquipo = @idTipoEquipo";

        var tieneFiltro = !string.IsNullOrWhiteSpace(busqueda);
        if (tieneFiltro)
            condiciones += " AND (te.Nombre LIKE @busq OR m.Nombre LIKE @busq OR e.Modelo LIKE @busq OR e.NroSerie LIKE @busq OR c.Nombre LIKE @busq OR c.Apellido LIKE @busq OR c.DNI LIKE @busq OR CONCAT(c.Nombre, ' ', c.Apellido) LIKE @busq OR CONCAT(c.Apellido, ' ', c.Nombre) LIKE @busq)";

        var sqlCount = $"""
            SELECT COUNT(*)
            FROM Equipo e
            INNER JOIN Cliente c ON c.IdCliente = e.IdCliente
            INNER JOIN TipoEquipo te ON te.IdTipoEquipo = e.IdTipoEquipo
            INNER JOIN Marca m ON m.IdMarca = e.IdMarca
            WHERE {condiciones};
            """;

        using var conn = ObtenerConexion();
        conn.Open();

        int total;
        using (var cmdCount = new MySqlCommand(sqlCount, conn))
        {
            AgregarParametrosFiltro(cmdCount, idCliente, idTipoEquipo, tieneFiltro ? busqueda : null);
            total = Convert.ToInt32(cmdCount.ExecuteScalar());
        }

        var resultado = new ResultadoPaginado<Equipo>
        {
            TamanoPagina = tamanoPagina,
            TotalRegistros = total
        };
        resultado.PaginaActual = Math.Clamp(pagina, 1, resultado.TotalPaginas);

        if (total == 0)
            return resultado;

        var offset = (resultado.PaginaActual - 1) * tamanoPagina;
        var sqlDatos = $"""
            SELECT e.IdEquipo, e.IdTipoEquipo, e.IdMarca, e.Modelo, e.NroSerie, e.Foto, e.IdCliente, e.Activo,
                   te.Nombre AS TipoNombre,
                   m.Nombre AS MarcaNombre,
                   CONCAT(c.Apellido, ', ', c.Nombre) AS NombreCliente
            FROM Equipo e
            INNER JOIN Cliente c ON c.IdCliente = e.IdCliente
            INNER JOIN TipoEquipo te ON te.IdTipoEquipo = e.IdTipoEquipo
            INNER JOIN Marca m ON m.IdMarca = e.IdMarca
            WHERE {condiciones}
            ORDER BY e.IdEquipo DESC
            LIMIT @limit OFFSET @offset;
            """;

        using var cmd = new MySqlCommand(sqlDatos, conn);
        AgregarParametrosFiltro(cmd, idCliente, idTipoEquipo, tieneFiltro ? busqueda : null);
        cmd.Parameters.AddWithValue("@limit", tamanoPagina);
        cmd.Parameters.AddWithValue("@offset", offset);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            resultado.Items.Add(MapearEquipo(reader));
        }

        return resultado;
    }

    public Equipo? ObtenerPorId(int idEquipo)
    {
        const string sql = """
            SELECT e.IdEquipo, e.IdTipoEquipo, e.IdMarca, e.Modelo, e.NroSerie, e.Foto, e.IdCliente, e.Activo,
                   te.Nombre AS TipoNombre,
                   m.Nombre AS MarcaNombre,
                   CONCAT(c.Apellido, ', ', c.Nombre) AS NombreCliente
            FROM Equipo e
            INNER JOIN Cliente c ON c.IdCliente = e.IdCliente
            INNER JOIN TipoEquipo te ON te.IdTipoEquipo = e.IdTipoEquipo
            INNER JOIN Marca m ON m.IdMarca = e.IdMarca
            WHERE e.IdEquipo = @id AND e.Activo = 1
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idEquipo);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearEquipo(reader) : null;
    }

    public int Crear(Equipo equipo)
    {
        const string sql = """
            INSERT INTO Equipo (IdTipoEquipo, IdMarca, Modelo, NroSerie, Foto, IdCliente, Activo)
            VALUES (@idTipoEquipo, @idMarca, @modelo, @nroSerie, @foto, @idCliente, 1);
            SELECT LAST_INSERT_ID();
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@idTipoEquipo", equipo.IdTipoEquipo);
        cmd.Parameters.AddWithValue("@idMarca", equipo.IdMarca);
        cmd.Parameters.AddWithValue("@modelo", equipo.Modelo.Trim());
        cmd.Parameters.AddWithValue("@nroSerie", string.IsNullOrWhiteSpace(equipo.NroSerie) ? DBNull.Value : equipo.NroSerie.Trim());
        cmd.Parameters.AddWithValue("@foto", string.IsNullOrWhiteSpace(equipo.Foto) ? DBNull.Value : equipo.Foto.Trim());
        cmd.Parameters.AddWithValue("@idCliente", equipo.IdCliente);

        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int Actualizar(Equipo equipo)
    {
        const string sql = """
            UPDATE Equipo
            SET IdTipoEquipo = @idTipoEquipo, IdMarca = @idMarca, Modelo = @modelo, NroSerie = @nroSerie, Foto = @foto, IdCliente = @idCliente
            WHERE IdEquipo = @id AND Activo = 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@idTipoEquipo", equipo.IdTipoEquipo);
        cmd.Parameters.AddWithValue("@idMarca", equipo.IdMarca);
        cmd.Parameters.AddWithValue("@modelo", equipo.Modelo.Trim());
        cmd.Parameters.AddWithValue("@nroSerie", string.IsNullOrWhiteSpace(equipo.NroSerie) ? DBNull.Value : equipo.NroSerie.Trim());
        cmd.Parameters.AddWithValue("@foto", string.IsNullOrWhiteSpace(equipo.Foto) ? DBNull.Value : equipo.Foto.Trim());
        cmd.Parameters.AddWithValue("@idCliente", equipo.IdCliente);
        cmd.Parameters.AddWithValue("@id", equipo.IdEquipo);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public int BajaLogica(int idEquipo)
    {
        const string sql = "UPDATE Equipo SET Activo = 0 WHERE IdEquipo = @id AND Activo = 1;";

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idEquipo);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static void AgregarParametrosFiltro(MySqlCommand cmd, int? idCliente, int? idTipoEquipo, string? busqueda)
    {
        if (idCliente.HasValue)
            cmd.Parameters.AddWithValue("@idCliente", idCliente.Value);
        if (idTipoEquipo.HasValue)
            cmd.Parameters.AddWithValue("@idTipoEquipo", idTipoEquipo.Value);
        if (!string.IsNullOrWhiteSpace(busqueda))
            cmd.Parameters.AddWithValue("@busq", $"%{busqueda.Trim()}%");
    }

    private static Equipo MapearEquipo(MySqlDataReader reader)
    {
        var ordSerie = reader.GetOrdinal("NroSerie");
        var ordFoto = reader.GetOrdinal("Foto");

        return new Equipo
        {
            IdEquipo = reader.GetInt32("IdEquipo"),
            IdTipoEquipo = reader.GetInt32("IdTipoEquipo"),
            IdMarca = reader.GetInt32("IdMarca"),
            Modelo = reader.GetString("Modelo"),
            NroSerie = reader.IsDBNull(ordSerie) ? null : reader.GetString(ordSerie),
            Foto = reader.IsDBNull(ordFoto) ? null : reader.GetString(ordFoto),
            IdCliente = reader.GetInt32("IdCliente"),
            Activo = Convert.ToBoolean(reader["Activo"]),
            TipoNombre = reader.GetString("TipoNombre"),
            MarcaNombre = reader.GetString("MarcaNombre"),
            NombreCliente = reader.GetString("NombreCliente")
        };
    }
}