namespace ProyectoGanadero.DTOs.Especies;

public class EspecieListadoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}