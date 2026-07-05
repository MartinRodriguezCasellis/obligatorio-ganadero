
public class AnimalNacimientoComoCriaDetalleDto
{
    public int Id { get; set; }
    public int? ServicioReproductivoId { get; set; }
    public string? AsistidoPor { get; set; }
    public string? Observacion { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
}