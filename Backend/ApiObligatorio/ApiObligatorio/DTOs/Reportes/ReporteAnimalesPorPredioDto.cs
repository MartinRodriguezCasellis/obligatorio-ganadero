namespace ProyectoGanadero.DTOS.Reportes
{
    public class ReporteAnimalesPorPredioDto
    {
        public int PredioId { get; set; }
        public string Predio { get; set; } = string.Empty;
        public int CantidadAnimalesActivos { get; set; }
    }
}