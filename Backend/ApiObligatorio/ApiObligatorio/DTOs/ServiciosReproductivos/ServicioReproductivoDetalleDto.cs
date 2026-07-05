namespace ProyectoGanadero.DTOS.ServiciosReproductivos
{
    public class ServicioReproductivoDetalleDto
    {
        public int Id { get; set; }

        public int HembraId { get; set; }
        public int? NumeroCaravanaHembra { get; set; }

        public int? MachoId { get; set; }
        public int? NumeroCaravanaMacho { get; set; }

        public int? MuestraSemenId { get; set; }
        public string? CodigoMuestraSemen { get; set; }

        public int TipoReproduccionId { get; set; }
        public string NombreTipoReproduccion { get; set; } = string.Empty;

        public int? CeloId { get; set; }

        public DateTime Fecha { get; set; }

        public int ResponsableId { get; set; }
        public string NombreResponsable { get; set; } = string.Empty;

        public int RegistradoPorId { get; set; }
        public string NombreRegistradoPor { get; set; } = string.Empty;

        public int ResultadoReproduccionId { get; set; }
        public string NombreResultadoReproduccion { get; set; } = string.Empty;

        public DateTime? FechaConfirmacion { get; set; }

        public bool PartoCerrado { get; set; }

        public string? Observacion { get; set; }

        public DateTime FechaRegistro { get; set; }
    }
}