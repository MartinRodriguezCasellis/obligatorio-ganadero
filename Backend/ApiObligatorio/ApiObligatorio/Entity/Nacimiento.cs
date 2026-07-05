namespace ProyectoGanadero.Entity;

public class Nacimiento
{
    public int Id { get; set; }

    public int CriaId { get; set; }

    public int? ServicioReproductivoId { get; set; }

    public int? AsistidoPorId { get; set; }

    public string? Observacion { get; set; }

    public int RegistradoPorId { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Cria { get; set; } = null!;

    public ServicioReproductivo? ServicioReproductivo { get; set; }

    public Usuario? AsistidoPor { get; set; }

    public Usuario RegistradoPor { get; set; } = null!;
}