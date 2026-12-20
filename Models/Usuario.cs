namespace ProyectoTechExpertWEB2.Models;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = "Tecnico"; // "Administrador" o "Tecnico"
    public string? Avatar { get; set; }
    public int? IdTecnico { get; set; }
    public bool Activo { get; set; } = true;
}
