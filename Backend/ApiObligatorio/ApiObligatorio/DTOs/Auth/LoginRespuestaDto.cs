namespace ProyectoGanadero.DTOS.Auth
{
    public class LoginRespuestaDto
    {
        public string Token { get; set; } = string.Empty;

        public int UsuarioId { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Rol { get; set; } = string.Empty;

        public DateTime FechaExpiracion { get; set; }
    }
}