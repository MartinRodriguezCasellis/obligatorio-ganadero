namespace ProyectoGanadero.DTOS.Auth
{
    public class ResultadoLoginDto
    {
        public bool Exito { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public LoginRespuestaDto? Login { get; set; }
    }
}