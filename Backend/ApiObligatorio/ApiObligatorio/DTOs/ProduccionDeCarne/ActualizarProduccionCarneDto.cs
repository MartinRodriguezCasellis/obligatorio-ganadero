namespace ProyectoGanadero.DTOS.ProduccionesCarne
{
    public class ActualizarProduccionCarneDto
    {
        public decimal? PesoVivoKg { get; set; }

        public decimal KilosCarneObtenidos { get; set; }

        public string? ObservacionProduccion { get; set; }

        public string? MotivoSalida { get; set; }

        public string? ObservacionSalida { get; set; }

        public int RegistradoPorId { get; set; }
    }
}