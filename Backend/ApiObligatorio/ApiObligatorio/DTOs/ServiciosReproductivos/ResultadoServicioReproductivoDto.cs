namespace ProyectoGanadero.DTOS.ServiciosReproductivos
{
    public class ResultadoServicioReproductivoDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public ServicioReproductivoDetalleDto? ServicioReproductivo { get; set; }
    }
}