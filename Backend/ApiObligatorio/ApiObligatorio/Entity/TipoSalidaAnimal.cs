namespace ProyectoGanadero.Entity;

public class TipoSalidaAnimal
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public List<SalidaAnimal> SalidasAnimal { get; set; } = new();
}