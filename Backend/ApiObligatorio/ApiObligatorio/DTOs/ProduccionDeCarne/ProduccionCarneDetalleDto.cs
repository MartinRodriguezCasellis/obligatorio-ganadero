namespace ProyectoGanadero.DTOS.ProduccionesCarne
{
    public class ProduccionCarneDetalleDto
    {
        public int Id { get; set; }

        public int SalidaAnimalId { get; set; }

        public int AnimalId { get; set; }

        public int? NumeroCaravanaAnimal { get; set; }

        public int TipoSalidaAnimalId { get; set; }

        public string NombreTipoSalidaAnimal { get; set; } = string.Empty;

        public DateTime FechaSalidaAnimal { get; set; }

        public string? MotivoSalida { get; set; }

        public string? ObservacionSalida { get; set; }

        public decimal? PesoVivoKg { get; set; }

        public decimal KilosCarneObtenidos { get; set; }

        public string? ObservacionProduccion { get; set; }

        public int RegistradoPorId { get; set; }

        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}