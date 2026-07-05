namespace ProyectoGanadero.DTOs.Animales;

public class AnimalListadoDto
{
    public int Id { get; set; }
    public int? NumeroCaravana { get; set; }
    public string? Descripcion { get; set; }

    public DateTime? FechaNacimiento { get; set; }
    public int? EdadAproximada { get; set; }

    public bool Activo { get; set; }

    public int RazaId { get; set; }
    public string Raza { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;

    public int SexoAnimalId { get; set; }
    public string Sexo { get; set; } = string.Empty;
}