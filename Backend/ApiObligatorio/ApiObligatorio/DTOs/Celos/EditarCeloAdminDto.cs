namespace ProyectoGanadero.DTOS.Celos
{
    public class EditarCeloAdminDto
    {
        public int AnimalId { get; set; }

        public DateTime FechaDeteccion { get; set; }
        public DateTime? FechaFin { get; set; }

        public int DetectadoPorId { get; set; }
        public int RegistradoPorId { get; set; }

        public string? Observacion { get; set; }
    }
}