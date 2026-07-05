public class AnimalIngresoDetalleDto
{
    public int Id { get; set; }
    public string TipoIngreso { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public string? Origen { get; set; }
    public string? Observacion { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}