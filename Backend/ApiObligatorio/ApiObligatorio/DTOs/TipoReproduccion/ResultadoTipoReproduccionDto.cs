namespace ProyectoGanadero.DTOS.TiposReproduccion
{
    public class ResultadoTipoReproduccionDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public TipoReproduccionDetalleDto? TipoReproduccion { get; set; }
    }
}