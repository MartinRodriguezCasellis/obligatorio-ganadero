public class CrearProduccionCarneDto
{
    public int AnimalId { get; set; }

    public DateTime FechaSalida { get; set; }

    public string? MotivoSalida { get; set; }

    public string? ObservacionSalida { get; set; }

    public decimal? PesoVivoKg { get; set; }

    public decimal KilosCarneObtenidos { get; set; }

    public string? ObservacionProduccion { get; set; }

    public int RegistradoPorId { get; set; }
}