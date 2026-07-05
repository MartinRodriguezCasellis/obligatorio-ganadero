namespace ProyectoGanadero.DTOS.Animales
{
    public class EditarAnimalAdminDto
    {
        public int? NumeroCaravana { get; set; }
        public string? Descripcion { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? EdadAproximada { get; set; }

        public int RazaId { get; set; }
        public int SexoAnimalId { get; set; }

        public int? PadreId { get; set; }
        public int? MadreId { get; set; }

        public bool Activo { get; set; }
    }
}