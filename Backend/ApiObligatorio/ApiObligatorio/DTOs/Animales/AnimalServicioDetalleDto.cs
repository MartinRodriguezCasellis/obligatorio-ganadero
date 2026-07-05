public class AnimalServicioDetalleDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string TipoReproduccion { get; set; } = string.Empty;
    public string Resultado { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public int? NumeroCaravanaHembra { get; set; }
    public int? NumeroCaravanaMacho { get; set; }
    public string? CodigoMuestraSemen { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public bool PartoCerrado { get; set; }
    public string? Observacion { get; set; }
}
