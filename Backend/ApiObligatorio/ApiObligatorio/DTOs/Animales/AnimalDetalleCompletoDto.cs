namespace ProyectoGanadero.DTOS.Animales
{
    public class AnimalDetalleCompletoDto
    {
        public int Id { get; set; }
        public int? NumeroCaravana { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? EdadAproximada { get; set; }
        public int? EdadCalculada { get; set; }
        public bool Activo { get; set; }

        public int RazaId { get; set; }
        public string NombreRaza { get; set; } = string.Empty;
        public string NombreEspecie { get; set; } = string.Empty;

        public int SexoAnimalId { get; set; }
        public string NombreSexoAnimal { get; set; } = string.Empty;

        public int? PadreId { get; set; }
        public int? NumeroCaravanaPadre { get; set; }

        public int? MadreId { get; set; }
        public int? NumeroCaravanaMadre { get; set; }

        public string? PredioActual { get; set; }
        public decimal TotalLitrosProducidos { get; set; }

        public AnimalIngresoDetalleDto? Ingreso { get; set; }
        public List<AnimalMovimientoDetalleDto> MovimientosPredio { get; set; } = new();
        public AnimalSalidaDetalleDto? Salida { get; set; }
        public AnimalProduccionCarneDetalleDto? ProduccionCarne { get; set; }
        public List<AnimalProduccionLecheDetalleDto> ProduccionesLeche { get; set; } = new();
        public List<AnimalCeloDetalleDto> Celos { get; set; } = new();
        public List<AnimalServicioDetalleDto> ServiciosComoHembra { get; set; } = new();
        public List<AnimalServicioDetalleDto> ServiciosComoMacho { get; set; } = new();
        public AnimalNacimientoComoCriaDetalleDto? NacimientoComoCria { get; set; }
        public List<AnimalHijoDetalleDto> HijosComoMadre { get; set; } = new();
        public List<AnimalHijoDetalleDto> HijosComoPadre { get; set; } = new();

        public List<AnimalMuestraSemenDonadaDetalleDto> MuestrasSemenDonadas { get; set; } = new();
    }
}