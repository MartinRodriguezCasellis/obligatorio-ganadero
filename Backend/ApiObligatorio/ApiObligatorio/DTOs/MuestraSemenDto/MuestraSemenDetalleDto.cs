namespace ProyectoGanadero.DTOS.MuestrasSemen
{
    public class MuestraSemenDetalleDto
    {
        public int Id { get; set; }

        public string? Codigo { get; set; }

        public int? DonanteAnimalId { get; set; }
        public int? NumeroCaravanaDonante { get; set; }

        public string? NombreDonanteExterno { get; set; }

        public string? Proveedor { get; set; }

        public int? RazaId { get; set; }
        public string? NombreRaza { get; set; }

        public int CantidadDisponible { get; set; }

        public string? Observacion { get; set; }

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }
    }
}