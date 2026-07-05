namespace ProyectoGanadero.DTOS.Predios
{
    public class ResultadoPredioDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public PredioDetalleDto? Predio { get; set; }
    }
}