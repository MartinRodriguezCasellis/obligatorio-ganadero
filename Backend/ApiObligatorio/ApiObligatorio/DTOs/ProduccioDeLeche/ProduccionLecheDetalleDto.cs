namespace ProyectoGanadero.DTOS.ProduccionesLeche
{
    public class ProduccionLecheDetalleDto
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }
        public int? NumeroCaravanaAnimal { get; set; }

        public DateTime Fecha { get; set; }

        public decimal CantidadDeLitros { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}