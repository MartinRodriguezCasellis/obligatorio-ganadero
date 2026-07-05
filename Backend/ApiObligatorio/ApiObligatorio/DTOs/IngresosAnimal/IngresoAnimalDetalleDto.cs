namespace ProyectoGanadero.DTOS.IngresosAnimal
{
    public class IngresoAnimalDetalleDto
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }

        public int? NumeroCaravanaAnimal { get; set; }

        public int TipoIngresoAnimalId { get; set; }

        public string NombreTipoIngresoAnimal { get; set; } = string.Empty;

        public DateTime FechaIngreso { get; set; }

        public string? Origen { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }

        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}