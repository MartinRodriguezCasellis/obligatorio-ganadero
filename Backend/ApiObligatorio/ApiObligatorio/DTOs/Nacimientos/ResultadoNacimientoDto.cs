namespace ProyectoGanadero.DTOS.Nacimientos
{
    public class ResultadoNacimientoDto
    {
        public bool Exito { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public NacimientoDetalleDto? Nacimiento { get; set; }
    }
}