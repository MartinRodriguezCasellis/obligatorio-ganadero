namespace ProyectoGanadero.Entity;

public class SalidaAnimal
{
    public int Id { get; set; }

    public int AnimalId { get; set; }

    public int TipoSalidaAnimalId { get; set; }

    public DateTime Fecha { get; set; }

    public string? Motivo { get; set; }
    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Animal { get; set; } = null!;
    public TipoSalidaAnimal TipoSalidaAnimal { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;

    public ProduccionCarne? ProduccionCarne { get; set; }
}