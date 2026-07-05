namespace ProyectoGanadero.DTOs.Razas
{
    public class RazaDetalleDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int EspecieId { get; set; }
        public string NombreEspecie { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}