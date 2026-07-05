namespace ProyectoGanadero.DTOS.ProduccionesLeche
{
    public class ActualizarProduccionLecheDto
    {
        public int AnimalId { get; set; }

        public DateTime Fecha { get; set; }

        public decimal CantidadDeLitros { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}