namespace ProyectoGanadero.Entity;

public class ProduccionCarne
{
    public int Id { get; set; }

    public int SalidaAnimalId { get; set; }

    public decimal? PesoVivoKg { get; set; }

    public decimal KilosCarneObtenidos { get; set; }

    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public SalidaAnimal SalidaAnimal { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;
}