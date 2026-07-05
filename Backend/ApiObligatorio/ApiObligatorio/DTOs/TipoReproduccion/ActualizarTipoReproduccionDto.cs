namespace ProyectoGanadero.DTOS.TiposReproduccion
{
    public class ActualizarTipoReproduccionDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}