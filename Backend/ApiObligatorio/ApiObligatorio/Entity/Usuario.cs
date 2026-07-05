namespace ProyectoGanadero.Entity;

public class Usuario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public int RolId { get; set; }
    public DateTime FechaAlta { get; set; } = DateTime.Now;

    public Rol Rol { get; set; } = null!;

    public List<IngresoAnimal> IngresosRegistrados { get; set; } = new();
    public List<MovimientoPredio> MovimientosRegistrados { get; set; } = new();

    public List<Celo> CelosDetectados { get; set; } = new();
    public List<Celo> CelosRegistrados { get; set; } = new();

    public List<ServicioReproductivo> ServiciosComoResponsable { get; set; } = new();
    public List<ServicioReproductivo> ServiciosRegistrados { get; set; } = new();

    public List<MuestraSemen> MuestrasSemenRegistradas { get; set; } = new();

    public List<Nacimiento> NacimientosAsistidos { get; set; } = new();
    public List<Nacimiento> NacimientosRegistrados { get; set; } = new();

    public List<ProduccionLeche> ProduccionesLecheRegistradas { get; set; } = new();

    public List<SalidaAnimal> SalidasRegistradas { get; set; } = new();
    public List<ProduccionCarne> ProduccionesCarneRegistradas { get; set; } = new();
}