namespace ProyectoGanadero.DTOS.Usuarios
{
    public class ResultadoUsuarioDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public UsuarioDetalleDto? Usuario { get; set; }
    }
}