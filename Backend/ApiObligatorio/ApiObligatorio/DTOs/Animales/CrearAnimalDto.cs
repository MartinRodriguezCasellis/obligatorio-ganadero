namespace ProyectoGanadero.DTOS.Animales
{
    public class CrearAnimalDto
    {
        public int? NumeroCaravana { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? EdadAproximada { get; set; }

        public int RazaId { get; set; }
        public int SexoAnimalId { get; set; }

        public int? PadreId { get; set; }
        public int? MadreId { get; set; }

        public int PredioInicialId { get; set; }
        public DateTime FechaDesdePredio { get; set; }
        public string? ObservacionMovimientoInicial { get; set; }

        public int TipoIngresoAnimalId { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string? Origen { get; set; }
        public string? ObservacionIngreso { get; set; }

        public int RegistradoPorId { get; set; }
    }
}