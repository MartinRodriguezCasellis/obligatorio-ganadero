namespace ProyectoGanadero.DTOS.ServiciosReproductivos
{
    public class EditarServicioReproductivoAdminDto
    {
        public int HembraId { get; set; }

        public int? MachoId { get; set; }

        public int? MuestraSemenId { get; set; }

        public int? TipoReproduccionId { get; set; }

        public int? CeloId { get; set; }

        public DateTime Fecha { get; set; }

        public int ResponsableId { get; set; }

        public int RegistradoPorId { get; set; }

        public int ResultadoReproduccionId { get; set; }

        public DateTime? FechaConfirmacion { get; set; }

        public bool PartoCerrado { get; set; }

        public string? Observacion { get; set; }
    }
}