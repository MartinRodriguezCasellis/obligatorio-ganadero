namespace ProyectoGanadero.DTOS.Animales
{
    public class AnimalMuestraSemenDonadaDetalleDto
    {
        public int Id { get; set; }
        public string? Codigo { get; set; }
        public string? Proveedor { get; set; }
        public string? Raza { get; set; }
        public int CantidadDisponible { get; set; }
        public string? Observacion { get; set; }
        public string RegistradoPor { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public int ServiciosUsados { get; set; }
    }
}