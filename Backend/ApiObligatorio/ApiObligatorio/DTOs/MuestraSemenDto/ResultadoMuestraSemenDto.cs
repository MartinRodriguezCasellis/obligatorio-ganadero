namespace ProyectoGanadero.DTOS.MuestrasSemen
{
    public class ResultadoMuestraSemenDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public MuestraSemenDetalleDto? MuestraSemen { get; set; }
    }
}