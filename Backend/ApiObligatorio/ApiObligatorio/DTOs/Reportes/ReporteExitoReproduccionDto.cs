namespace ProyectoGanadero.DTOS.Reportes
{
    public class ReporteExitoReproduccionDto
    {
        public int ResponsableId { get; set; }
        public string Responsable { get; set; } = string.Empty;
        public int TotalServicios { get; set; }
        public int ServiciosExitosos { get; set; }
        public decimal PorcentajeExito { get; set; }
    }
}