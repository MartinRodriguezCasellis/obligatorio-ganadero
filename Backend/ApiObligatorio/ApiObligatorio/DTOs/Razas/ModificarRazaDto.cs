namespace ProyectoGanadero.DTOs.Razas
{
    public class ActualizarRazaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public int EspecieId { get; set; }
        public bool Activo { get; set; }
    }
}