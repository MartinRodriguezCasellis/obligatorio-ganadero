namespace ProyectoGanadero.DTOS.SalidasAnimal
{
    public class ResultadoSalidaAnimalDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public SalidaAnimalDetalleDto? SalidaAnimal { get; set; }
    }
}