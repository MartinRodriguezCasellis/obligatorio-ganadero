namespace ProyectoGanadero.DTOS.Nacimientos
{
    public class NacimientoDetalleDto
    {
        public int Id { get; set; }

        public int CriaId { get; set; }
        public int? NumeroCaravanaCria { get; set; }
        public string? DescripcionCria { get; set; }
        public DateTime? FechaNacimientoCria { get; set; }

        public int RazaIdCria { get; set; }
        public string NombreRazaCria { get; set; } = string.Empty;

        public int SexoAnimalIdCria { get; set; }
        public string NombreSexoAnimalCria { get; set; } = string.Empty;

        public int? MadreId { get; set; }
        public int? NumeroCaravanaMadre { get; set; }

        public int? PadreId { get; set; }
        public int? NumeroCaravanaPadre { get; set; }

        public int? ServicioReproductivoId { get; set; }

        public int? AsistidoPorId { get; set; }
        public string? NombreAsistidoPor { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}