public class AnimalProduccionCarneDetalleDto
{
    public int Id { get; set; }
    public decimal? PesoVivoKg { get; set; }
    public decimal KilosCarneObtenidos { get; set; }
    public string? Observacion { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}
