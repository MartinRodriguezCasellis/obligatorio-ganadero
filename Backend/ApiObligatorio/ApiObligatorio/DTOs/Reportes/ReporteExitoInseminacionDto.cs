namespace ProyectoGanadero.DTOS.Reportes
{
    public class ReporteExitoInseminacionDto
    {
        public int? ResponsableId { get; set; }
        public string Responsable { get; set; } = "Todos";

        public int TotalInseminaciones { get; set; }
        public int InseminacionesExitosas { get; set; }
        public decimal PorcentajeExito { get; set; }

        public List<ReporteInseminacionDetalleDto> Detalles { get; set; } = new();
    }
}