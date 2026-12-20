using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioStock : RepositorioBase, IRepositorioStock
{
    public RepositorioStock(IConfiguration configuration) : base(configuration) { }

    public ResultadoPaginado<Stock> ListarPaginado(
        string? busqueda,
        string? categoria = null,
        string? estado = null,
        bool soloStockBajo = false,
        int pagina = 1,
        int tamanoPagina = 5)
    {
        tamanoPagina = Math.Clamp(tamanoPagina, 1, 50);
        pagina = Math.Max(1, pagina);

        var condiciones = "Activo = 1";
        if (!string.IsNullOrWhiteSpace(busqueda))
            condiciones += " AND (Nombre LIKE @busq OR Categoria LIKE @busq OR Descripcion LIKE @busq)";
        if (!string.IsNullOrWhiteSpace(categoria))
            condiciones += " AND Categoria = @categoria";
        if (!string.IsNullOrWhiteSpace(estado))
            condiciones += " AND Estado = @estado";
        if (soloStockBajo)
            condiciones += " AND Cantidad <= 5";

        var sqlCount = $"SELECT COUNT(*) FROM Stock WHERE {condiciones};";

        using var conn = ObtenerConexion();
        conn.Open();

        int total;
        using (var cmdCount = new MySqlCommand(sqlCount, conn))
        {
            AgregarParametrosFiltro(cmdCount, busqueda, categoria, estado);
            total = Convert.ToInt32(cmdCount.ExecuteScalar());
        }

        var resultado = new ResultadoPaginado<Stock>
        {
            TamanoPagina = tamanoPagina,
            TotalRegistros = total
        };
        resultado.PaginaActual = Math.Clamp(pagina, 1, resultado.TotalPaginas);

        if (total == 0)
            return resultado;

        var offset = (resultado.PaginaActual - 1) * tamanoPagina;
        var sqlDatos = $"""
            SELECT IdStock, Nombre, Categoria, Cantidad, PrecioUnitario, Descripcion, Imagen, Estado, FechaIngreso, Activo
            FROM Stock
            WHERE {condiciones}
            ORDER BY Nombre, IdStock
            LIMIT @limit OFFSET @offset;
            """;

        using var cmd = new MySqlCommand(sqlDatos, conn);
        AgregarParametrosFiltro(cmd, busqueda, categoria, estado);
        cmd.Parameters.AddWithValue("@limit", tamanoPagina);
        cmd.Parameters.AddWithValue("@offset", offset);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            resultado.Items.Add(Mapear(reader));
        }

        return resultado;
    }

    public List<string> ListarCategorias()
    {
        const string sql = """
            SELECT DISTINCT Categoria
            FROM Stock
            WHERE Activo = 1 AND Categoria IS NOT NULL AND TRIM(Categoria) <> ''
            ORDER BY Categoria;
            """;

        var lista = new List<string>();
        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(reader.GetString(0));
        }

        return lista;
    }

    public Stock? ObtenerPorId(int idStock)
    {
        const string sql = """
            SELECT IdStock, Nombre, Categoria, Cantidad, PrecioUnitario, Descripcion, Imagen, Estado, FechaIngreso, Activo
            FROM Stock
            WHERE IdStock = @id AND Activo = 1
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idStock);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Mapear(reader) : null;
    }

    public int Crear(Stock item)
    {
        const string sql = """
            INSERT INTO Stock (Nombre, Categoria, Cantidad, PrecioUnitario, Descripcion, Imagen, Estado, FechaIngreso, Activo)
            VALUES (@nombre, @categoria, @cantidad, @precioUnitario, @descripcion, @imagen, @estado, NOW(), 1);
            SELECT LAST_INSERT_ID();
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", item.Nombre.Trim());
        cmd.Parameters.AddWithValue("@categoria", item.Categoria.Trim());
        cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
        cmd.Parameters.AddWithValue("@precioUnitario", item.PrecioUnitario);
        cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(item.Descripcion) ? DBNull.Value : item.Descripcion.Trim());
        cmd.Parameters.AddWithValue("@imagen", string.IsNullOrWhiteSpace(item.Imagen) ? DBNull.Value : item.Imagen.Trim());
        cmd.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(item.Estado) ? "Disponible" : item.Estado.Trim());

        conn.Open();
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int Actualizar(Stock item)
    {
        const string sql = """
            UPDATE Stock
            SET Nombre = @nombre,
                Categoria = @categoria,
                Cantidad = @cantidad,
                PrecioUnitario = @precioUnitario,
                Descripcion = @descripcion,
                Imagen = @imagen,
                Estado = @estado
            WHERE IdStock = @id AND Activo = 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@nombre", item.Nombre.Trim());
        cmd.Parameters.AddWithValue("@categoria", item.Categoria.Trim());
        cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
        cmd.Parameters.AddWithValue("@precioUnitario", item.PrecioUnitario);
        cmd.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(item.Descripcion) ? DBNull.Value : item.Descripcion.Trim());
        cmd.Parameters.AddWithValue("@imagen", string.IsNullOrWhiteSpace(item.Imagen) ? DBNull.Value : item.Imagen.Trim());
        cmd.Parameters.AddWithValue("@estado", string.IsNullOrWhiteSpace(item.Estado) ? "Disponible" : item.Estado.Trim());
        cmd.Parameters.AddWithValue("@id", item.IdStock);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public int BajaLogica(int idStock)
    {
        const string sql = "UPDATE Stock SET Activo = 0 WHERE IdStock = @id AND Activo = 1;";

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idStock);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static void AgregarParametrosFiltro(MySqlCommand cmd, string? busqueda, string? categoria, string? estado)
    {
        if (!string.IsNullOrWhiteSpace(busqueda))
            cmd.Parameters.AddWithValue("@busq", $"%{busqueda.Trim()}%");
        if (!string.IsNullOrWhiteSpace(categoria))
            cmd.Parameters.AddWithValue("@categoria", categoria.Trim());
        if (!string.IsNullOrWhiteSpace(estado))
            cmd.Parameters.AddWithValue("@estado", estado.Trim());
    }

    private static Stock Mapear(MySqlDataReader reader)
    {
        var ordDesc = reader.GetOrdinal("Descripcion");
        var ordImagen = reader.GetOrdinal("Imagen");

        return new Stock
        {
            IdStock = reader.GetInt32("IdStock"),
            Nombre = reader.GetString("Nombre"),
            Categoria = reader.GetString("Categoria"),
            Cantidad = reader.GetInt32("Cantidad"),
            PrecioUnitario = reader.GetDecimal("PrecioUnitario"),
            Descripcion = reader.IsDBNull(ordDesc) ? null : reader.GetString(ordDesc),
            Imagen = reader.IsDBNull(ordImagen) ? null : reader.GetString(ordImagen),
            Estado = reader.GetString("Estado"),
            FechaIngreso = reader.GetDateTime("FechaIngreso"),
            Activo = Convert.ToBoolean(reader["Activo"])
        };
    }
}