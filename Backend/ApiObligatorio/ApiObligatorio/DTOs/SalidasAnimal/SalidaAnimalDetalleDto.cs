namespace ProyectoGanadero.DTOS.SalidasAnimal
{
    public class SalidaAnimalDetalleDto
    {
        public int Id { get; set; }

        public int AnimalId { get; set; }
        public int? NumeroCaravanaAnimal { get; set; }

        public int TipoSalidaAnimalId { get; set; }
        public string NombreTipoSalidaAnimal { get; set; } = string.Empty;

        public DateTime Fecha { get; set; }

        public string? Motivo { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public bool TieneProduccionCarne { get; set; }
    }
}