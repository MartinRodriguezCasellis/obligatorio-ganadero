namespace ProyectoGanadero.Entity;

public class MovimientoPredio
{
    public int Id { get; set; }

    public int AnimalId { get; set; }
    public int PredioId { get; set; }

    public DateTime FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }

    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Animal { get; set; } = null!;
    public Predio Predio { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;
}