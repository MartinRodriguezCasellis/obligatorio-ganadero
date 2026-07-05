namespace ProyectoGanadero.DTOS.Celos
{
    public class ResultadoCeloDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public CeloDetalleDto? Celo { get; set; }
    }
}