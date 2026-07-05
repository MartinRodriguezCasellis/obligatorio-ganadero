namespace ProyectoGanadero.Entity;

public class Especie
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public List<Raza> Razas { get; set; } = new();
}