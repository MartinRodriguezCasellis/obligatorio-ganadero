namespace ProyectoGanadero.DTOS.SexosAnimal
{
    public class ResultadoSexoAnimalDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public SexoAnimalDetalleDto? SexoAnimal { get; set; }
    }
}