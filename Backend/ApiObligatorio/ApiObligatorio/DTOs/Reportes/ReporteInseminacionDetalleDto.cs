namespace ProyectoGanadero.DTOS.Reportes
{
    public class ReporteInseminacionDetalleDto
    {
        public int ServicioReproductivoId { get; set; }
        public DateTime Fecha { get; set; }

        public int ResponsableId { get; set; }
        public string Responsable { get; set; } = string.Empty;

        public int HembraId { get; set; }
        public int? NumeroCaravanaHembra { get; set; }

        public int? MachoId { get; set; }
        public int? NumeroCaravanaMacho { get; set; }

        public int? MuestraSemenId { get; set; }
        public string? CodigoMuestraSemen { get; set; }

        public string TipoReproduccion { get; set; } = string.Empty;
        public string Resultado { get; set; } = string.Empty;

        public DateTime? FechaConfirmacion { get; set; }
        public bool EsExitosa { get; set; }

        public string? Observacion { get; set; }
    }
}