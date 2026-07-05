namespace ProyectoGanadero.DTOS.Usuarios
{
    public class ActualizarUsuarioDto
    {
        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Password { get; set; }

        public int RolId { get; set; }

        public bool Activo { get; set; }
    }
}