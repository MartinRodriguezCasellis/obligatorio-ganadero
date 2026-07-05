namespace ProyectoGanadero.DTOS.Roles
{
    public class ResultadoRolDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public RolDetalleDto? Rol { get; set; }
    }
}