namespace ProyectoGanadero.DTOS.MuestrasSemen
{
    public class ActualizarMuestraSemenDto
    {
        public string? Codigo { get; set; }

        public int? DonanteAnimalId { get; set; }
        public string? NombreDonanteExterno { get; set; }

        public string? Proveedor { get; set; }

        public int? RazaId { get; set; }

        public int CantidadDisponible { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
    }
}