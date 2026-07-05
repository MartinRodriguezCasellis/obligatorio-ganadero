namespace ProyectoGanadero.DTOS.MovimientosPredio
{
    public class MoverAnimalDto
    {
        public int AnimalId { get; set; }
        public int PredioNuevoId { get; set; }
        public DateTime Fecha { get; set; }
        public string? Observacion { get; set; }
        public int RegistradoPorId { get; set; }
    }
}