namespace ProyectoGanadero.DTOS.IngresosAnimal
{
    public class ActualizarIngresoAnimalDto
    {
        public int TipoIngresoAnimalId { get; set; }

        public DateTime FechaIngreso { get; set; }

        public string? Origen { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}