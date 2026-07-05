namespace ProyectoGanadero.Entity;

public class IngresoAnimal
{
    public int Id { get; set; }

    public int AnimalId { get; set; }
    public int TipoIngresoAnimalId { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string? Origen { get; set; }
    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Animal { get; set; } = null!;
    public TipoIngresoAnimal TipoIngresoAnimal { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;
}