namespace ProyectoGanadero.DTOS.IngresosAnimal
{
    public class ResultadoIngresoAnimalDto
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public IngresoAnimalDetalleDto? IngresoAnimal { get; set; }
    }
}