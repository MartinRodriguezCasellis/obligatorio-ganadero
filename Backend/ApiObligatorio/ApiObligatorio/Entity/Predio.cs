namespace ProyectoGanadero.Entity;

public class Predio
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? Ubicacion { get; set; }

    public bool Activo { get; set; } = true;

    public List<MovimientoPredio> MovimientosPredio { get; set; } = new();
}