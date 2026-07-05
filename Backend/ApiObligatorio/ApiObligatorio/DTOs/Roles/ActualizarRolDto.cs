namespace ProyectoGanadero.DTOS.Roles
{
    public class ActualizarRolDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public bool Activo { get; set; }
    }
}