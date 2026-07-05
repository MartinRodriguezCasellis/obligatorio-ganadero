namespace ProyectoGanadero.DTOS.SalidasAnimal
{
    public class EditarSalidaAnimalAdminDto
    {
        public int TipoSalidaAnimalId { get; set; }

        public DateTime Fecha { get; set; }

        public string? Motivo { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}