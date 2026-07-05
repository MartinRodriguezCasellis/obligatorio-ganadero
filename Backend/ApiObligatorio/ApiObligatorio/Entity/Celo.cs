namespace ProyectoGanadero.Entity;

public class Celo
{
    public int Id { get; set; }

    public int AnimalId { get; set; }

    public DateTime FechaDeteccion { get; set; }
    public DateTime? FechaFin { get; set; }

    public int DetectadoPorId { get; set; }
    public int RegistradoPorId { get; set; }

    public string? Observacion { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Animal { get; set; } = null!;
    public Usuario DetectadoPor { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;

    public List<ServicioReproductivo> ServiciosReproductivos { get; set; } = new();
}