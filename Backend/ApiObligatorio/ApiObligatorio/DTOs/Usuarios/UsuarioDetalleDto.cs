namespace ProyectoGanadero.DTOS.Usuarios
{
    public class UsuarioDetalleDto
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool Activo { get; set; }

        public int RolId { get; set; }
        public string NombreRol { get; set; } = string.Empty;

        public DateTime FechaAlta { get; set; }
    }
}