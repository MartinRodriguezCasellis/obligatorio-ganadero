namespace ProyectoGanadero.DTOS.ProduccionesLeche
{
    public class ResultadoProduccionLecheDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public ProduccionLecheDetalleDto? ProduccionLeche { get; set; }
    }
}