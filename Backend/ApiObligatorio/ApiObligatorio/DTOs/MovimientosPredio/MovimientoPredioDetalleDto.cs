namespace ProyectoGanadero.DTOS.MovimientosPredio
{
    public class MovimientoPredioDetalleDto
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }
        public int? NumeroCaravanaAnimal { get; set; }

        public int PredioId { get; set; }
        public string NombrePredio { get; set; } = string.Empty;

        public DateTime FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}