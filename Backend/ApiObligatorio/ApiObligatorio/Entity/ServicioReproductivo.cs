namespace ProyectoGanadero.Entity;

public class ServicioReproductivo
{
    public int Id { get; set; }

    public int HembraId { get; set; }

    public int? MachoId { get; set; }

    public int? MuestraSemenId { get; set; }

    public int TipoReproduccionId { get; set; }

    public int? CeloId { get; set; }

    public DateTime Fecha { get; set; }

    public int ResponsableId { get; set; }
    public int RegistradoPorId { get; set; }

    public int ResultadoReproduccionId { get; set; }

    public DateTime? FechaConfirmacion { get; set; }

    public bool PartoCerrado { get; set; } = false;

    public string? Observacion { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    public Animal Hembra { get; set; } = null!;
    public Animal? Macho { get; set; }

    public MuestraSemen? MuestraSemen { get; set; }

    public TipoReproduccion TipoReproduccion { get; set; } = null!;
    public Celo? Celo { get; set; }

    public Usuario Responsable { get; set; } = null!;
    public Usuario RegistradoPor { get; set; } = null!;

    public ResultadoReproduccion ResultadoReproduccion { get; set; } = null!;

    public List<Nacimiento> Nacimientos { get; set; } = new();
}