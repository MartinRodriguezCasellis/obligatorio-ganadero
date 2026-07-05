namespace ProyectoGanadero.DTOS.TiposSalidaAnimal
{
    public class ResultadoTipoSalidaAnimalDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public TipoSalidaAnimalDetalleDto? TipoSalidaAnimal { get; set; }
    }
}