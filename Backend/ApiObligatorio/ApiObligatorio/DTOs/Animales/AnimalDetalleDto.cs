namespace ProyectoGanadero.DTOS.Animales
{
    public class AnimalDetalleDto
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

        public int SexoAnimalId { get; set; }
        public string NombreSexoAnimal { get; set; } = string.Empty;

        public int? PadreId { get; set; }
        public int? NumeroCaravanaPadre { get; set; }

        public int? MadreId { get; set; }
        public int? NumeroCaravanaMadre { get; set; }

        public string? PredioActual { get; set; }
        public decimal TotalLitrosProducidos { get; set; }
    }
}