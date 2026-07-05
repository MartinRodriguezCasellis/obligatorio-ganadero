namespace ProyectoGanadero.DTOS.IngresosAnimal
{
    public class CrearIngresoAnimalDto
    {
        public int AnimalId { get; set; }

        public int TipoIngresoAnimalId { get; set; }

        public DateTime FechaIngreso { get; set; }

        public string? Origen { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}