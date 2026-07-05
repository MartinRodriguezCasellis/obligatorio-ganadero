namespace ProyectoGanadero.Entity;

public class TipoIngresoAnimal
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool Activo { get; set; } = true;

    public List<IngresoAnimal> IngresosAnimal { get; set; } = new();
}