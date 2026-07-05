namespace ProyectoGanadero.DTOS.Reportes
{
    public class ReporteCeloAbiertoDto
    {
        public int Id { get; set; }
        public int AnimalId { get; set; }
        public int? NumeroCaravanaAnimal { get; set; }
        public DateTime FechaDeteccion { get; set; }
        public string DetectadoPor { get; set; } = string.Empty;
        public string? Observacion { get; set; }
    }
}