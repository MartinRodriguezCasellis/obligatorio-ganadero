namespace ProyectoGanadero.DTOS.ProduccionesCarne
{
    public class ResultadoProduccionCarneDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public ProduccionCarneDetalleDto? ProduccionCarne { get; set; }
    }
}