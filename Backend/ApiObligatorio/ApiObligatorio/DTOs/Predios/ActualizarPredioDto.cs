namespace ProyectoGanadero.DTOS.Predios
{
    public class ActualizarPredioDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}