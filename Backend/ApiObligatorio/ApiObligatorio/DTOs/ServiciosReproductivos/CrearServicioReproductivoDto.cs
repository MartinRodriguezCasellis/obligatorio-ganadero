namespace ProyectoGanadero.DTOS.ServiciosReproductivos
{
    public class CrearServicioReproductivoDto
    {
        public int HembraId { get; set; }

        public int? MachoId { get; set; }

        public int? MuestraSemenId { get; set; }

        public int? TipoReproduccionId { get; set; }

        public int? CeloId { get; set; }

        public DateTime Fecha { get; set; }

        public int ResponsableId { get; set; }
        public int RegistradoPorId { get; set; }
    }
}