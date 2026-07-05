namespace ProyectoGanadero.DTOS.Reportes
{
    public class ReporteDashboardDto
    {
        public int AnimalesActivos { get; set; }
        public int PrediosActivos { get; set; }

        public int ServiciosReproductivos { get; set; }
        public int ServiciosReproductivosAbiertos { get; set; }
        public int ServiciosReproductivosCerrados { get; set; }

        public int ServiciosPendientesCantidad { get; set; }
        public int PartosAbiertosCantidad { get; set; }

        public int CelosRegistrados { get; set; }
        public int CelosAbiertosCantidad { get; set; }

        public int Nacimientos { get; set; }

        public int ProduccionesLecheRegistradas { get; set; }
        public decimal ProduccionLecheTotal { get; set; }

        public int ProduccionesCarneRegistradas { get; set; }
        public decimal ProduccionCarneTotal { get; set; }

        public int SalidasAnimal { get; set; }

        public int MuestrasSemenDisponibles { get; set; }
        public int MuestrasSemenBajoStock { get; set; }

        public int UsuariosActivos { get; set; }

        public List<ReporteCeloAbiertoDto> CelosAbiertos { get; set; } = new();
        public List<ReporteServicioPendienteDto> ServiciosPendientes { get; set; } = new();
        public List<ReportePartoAbiertoDto> PartosAbiertos { get; set; } = new();
    }
}