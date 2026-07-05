public class AnimalMovimientoDetalleDto
{
    public int Id { get; set; }
    public string Predio { get; set; } = string.Empty;
    public DateTime FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }
    public string? Observacion { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
}