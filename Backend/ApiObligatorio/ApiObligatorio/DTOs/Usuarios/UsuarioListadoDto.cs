namespace ProyectoGanadero.DTOs.Usuarios;

public class UsuarioListadoDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public int RolId { get; set; }
    public string Rol { get; set; } = string.Empty;

    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}