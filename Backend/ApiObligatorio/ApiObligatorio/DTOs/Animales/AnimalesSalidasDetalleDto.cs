public class AnimalSalidaDetalleDto
{
    public int Id { get; set; }
    public string TipoSalida { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string? Motivo { get; set; }
    public string? Observacion { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
}
