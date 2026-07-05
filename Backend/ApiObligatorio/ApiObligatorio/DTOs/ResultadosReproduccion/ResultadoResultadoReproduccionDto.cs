namespace ProyectoGanadero.DTOS.ResultadosReproduccion
{
    public class ResultadoResultadoReproduccionDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public ResultadoReproduccionDetalleDto? ResultadoReproduccion { get; set; }
    }
}