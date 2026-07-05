namespace ProyectoGanadero.DTOS.ProduccionesLeche
{
    public class CrearProduccionLecheDto
    {
        public int AnimalId { get; set; }

        public DateTime Fecha { get; set; }

        public decimal CantidadDeLitros { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}