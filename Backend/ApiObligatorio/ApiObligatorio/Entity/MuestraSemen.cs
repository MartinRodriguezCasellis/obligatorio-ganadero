namespace ProyectoGanadero.Entity;

public class MuestraSemen
{
    public int Id { get; set; }

    public string? Codigo { get; set; }

    public int? DonanteAnimalId { get; set; }
    public string? NombreDonanteExterno { get; set; }

    public string? Proveedor { get; set; }

    public int? RazaId { get; set; }

    public int CantidadDisponible { get; set; }

    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }
    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal? DonanteAnimal { get; set; }
    public Raza? Raza { get; set; }
    public Usuario RegistradoPor { get; set; } = null!;

    public List<ServicioReproductivo> ServiciosReproductivos { get; set; } = new();
}