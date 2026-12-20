using MySql.Data.MySqlClient;
using ProyectoTechExpertWEB2.Models;

namespace ProyectoTechExpertWEB2.Repositories;

public class RepositorioUsuario : RepositorioBase, IRepositorioUsuario
{
    public RepositorioUsuario(IConfiguration configuration) : base(configuration) { }

    public Usuario? ObtenerPorEmailOUsername(string identificador)
    {
        const string sql = """
            SELECT IdUsuario, NombreUsuario, Email, PasswordHash, Rol, Avatar, IdTecnico, Activo
            FROM Usuario
            WHERE (Email = @email OR NombreUsuario = @usuario) AND Activo = 1
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", identificador);
        cmd.Parameters.AddWithValue("@usuario", identificador);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public Usuario? ObtenerPorId(int idUsuario)
    {
        const string sql = """
            SELECT IdUsuario, NombreUsuario, Email, PasswordHash, Rol, Avatar, IdTecnico, Activo
            FROM Usuario
            WHERE IdUsuario = @id AND Activo = 1
            LIMIT 1;
            """;

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", idUsuario);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public int ActualizarAvatar(int idUsuario, string? rutaAvatar)
    {
        const string sql = "UPDATE Usuario SET Avatar = @avatar WHERE IdUsuario = @id;";

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@avatar", (object?)rutaAvatar ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", idUsuario);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    public int ActualizarHashPassword(int idUsuario, string nuevoHash)
    {
        const string sql = "UPDATE Usuario SET PasswordHash = @hash WHERE IdUsuario = @id;";

        using var conn = ObtenerConexion();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@hash", nuevoHash);
        cmd.Parameters.AddWithValue("@id", idUsuario);

        conn.Open();
        return cmd.ExecuteNonQuery();
    }

    private static Usuario MapearUsuario(MySqlDataReader reader)
    {
        var ordAvatar = reader.GetOrdinal("Avatar");
        var ordIdTecnico = reader.GetOrdinal("IdTecnico");

        return new Usuario
        {
            IdUsuario = reader.GetInt32("IdUsuario"),
            NombreUsuario = reader.GetString("NombreUsuario"),
            Email = reader.GetString("Email"),
            PasswordHash = reader.GetString("PasswordHash"),
            Rol = reader.GetString("Rol"),
            Avatar = reader.IsDBNull(ordAvatar) ? null : reader.GetString(ordAvatar),
            IdTecnico = reader.IsDBNull(ordIdTecnico) ? null : reader.GetInt32(ordIdTecnico),
            Activo = Convert.ToBoolean(reader["Activo"])
        };
    }
}