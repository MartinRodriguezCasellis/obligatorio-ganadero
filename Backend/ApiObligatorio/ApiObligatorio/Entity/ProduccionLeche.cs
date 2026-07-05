namespace ProyectoGanadero.Entity;

public class ProduccionLeche
{
    public int Id { get; set; }

    public int AnimalId { get; set; }

    public DateTime Fecha { get; set; }

    public decimal CantidadDeLitros { get; set; }

    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Animal { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;
}