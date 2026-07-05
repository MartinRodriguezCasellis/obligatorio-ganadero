namespace ProyectoGanadero.DTOS.Nacimientos
{
    public class CrearNacimientoDto
    {
        public int? NumeroCaravanaCria { get; set; }
        public string? DescripcionCria { get; set; }
        public DateTime FechaNacimientoCria { get; set; }

        public int RazaIdCria { get; set; }
        public int SexoAnimalIdCria { get; set; }

        public int? MadreId { get; set; }
        public int? PadreId { get; set; }

        public int PredioInicialId { get; set; }
        public string? ObservacionMovimientoInicial { get; set; }

        public int? ServicioReproductivoId { get; set; }
        public bool CerrarParto { get; set; }

        public int? AsistidoPorId { get; set; }
        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}