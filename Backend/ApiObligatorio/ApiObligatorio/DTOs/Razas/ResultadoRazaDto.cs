using ProyectoGanadero.DTOs.Razas;

namespace ProyectoGanadero.Dtos.Razas
{
    public class ResultadoRazaDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public RazaDetalleDto? Raza { get; set; }
    }
}