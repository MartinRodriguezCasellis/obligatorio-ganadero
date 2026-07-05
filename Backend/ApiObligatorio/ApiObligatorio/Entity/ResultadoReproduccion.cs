namespace ProyectoGanadero.Entity;

public class ResultadoReproduccion
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public List<ServicioReproductivo> ServiciosReproductivos { get; set; } = new();
}