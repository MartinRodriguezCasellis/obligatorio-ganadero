
public class AnimalProduccionLecheDetalleDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal CantidadDeLitros { get; set; }
    public string? Observacion { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
}