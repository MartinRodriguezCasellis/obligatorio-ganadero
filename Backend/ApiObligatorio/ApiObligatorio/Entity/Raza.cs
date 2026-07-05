namespace ProyectoGanadero.Entity;

public class Raza
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int EspecieId { get; set; }
    public bool Activo { get; set; } = true;

    public Especie Especie { get; set; } = null!;
    public List<Animal> Animales { get; set; } = new();
    public List<MuestraSemen> MuestrasSemen { get; set; } = new();
}