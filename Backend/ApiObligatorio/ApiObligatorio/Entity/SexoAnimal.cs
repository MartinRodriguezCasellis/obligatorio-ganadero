namespace ProyectoGanadero.Entity;

public class SexoAnimal
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public List<Animal> Animales { get; set; } = new();
}