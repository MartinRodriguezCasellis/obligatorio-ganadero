namespace ProyectoGanadero.DTOS.Animales
{
    public class ResultadoAnimalDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public AnimalDetalleDto? Animal { get; set; }
    }
}