namespace ProyectoGanadero.DTOS.TiposIngresoAnimal
{
    public class ResultadoTipoIngresoAnimalDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public TipoIngresoAnimalDetalleDto? TipoIngresoAnimal { get; set; }
    }
}