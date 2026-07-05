namespace ProyectoGanadero.DTOS.Celos
{
    public class CeloDetalleDto
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }
        public int? NumeroCaravanaAnimal { get; set; }

        public DateTime FechaDeteccion { get; set; }
        public DateTime? FechaFin { get; set; }

        public int DetectadoPorId { get; set; }
        public string NombreDetectadoPor { get; set; } = string.Empty;

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public string? Observacion { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}