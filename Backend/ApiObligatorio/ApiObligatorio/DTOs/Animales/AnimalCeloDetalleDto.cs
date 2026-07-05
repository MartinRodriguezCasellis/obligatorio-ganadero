public class AnimalCeloDetalleDto
{
    public int Id { get; set; }
    public DateTime FechaDeteccion { get; set; }
    public DateTime? FechaFin { get; set; }
    public string DetectadoPor { get; set; } = string.Empty;
    public string RegistradoPor { get; set; } = string.Empty;
    public string? Observacion { get; set; }
}