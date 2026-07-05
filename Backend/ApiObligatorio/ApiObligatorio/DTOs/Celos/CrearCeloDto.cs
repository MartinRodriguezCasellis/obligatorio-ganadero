namespace ProyectoGanadero.DTOS.Celos
{
    public class CrearCeloDto
    {
        public int AnimalId { get; set; }

        public DateTime FechaDeteccion { get; set; }

        public int DetectadoPorId { get; set; }
        public int RegistradoPorId { get; set; }

        public string? Observacion { get; set; }
    }
}