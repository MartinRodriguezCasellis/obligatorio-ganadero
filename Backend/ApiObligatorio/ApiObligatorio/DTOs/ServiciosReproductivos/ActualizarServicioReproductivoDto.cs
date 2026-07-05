namespace ProyectoGanadero.DTOS.ServiciosReproductivos
{
    public class ActualizarServicioReproductivoDto
    {
        public int ResponsableId { get; set; }

        public int ResultadoReproduccionId { get; set; }

        public DateTime? FechaConfirmacion { get; set; }

        public bool PartoCerrado { get; set; }

        public string? Observacion { get; set; }
    }
}