namespace ProyectoGanadero.DTOS.MovimientosPredio
{
    public class ResultadoMovimientoPredioDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public MovimientoPredioDetalleDto? MovimientoPredio { get; set; }
    }
}