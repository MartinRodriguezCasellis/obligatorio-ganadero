namespace ProyectoGanadero.Entity;

public class Animal
{
    public int Id { get; set; }

    public int? NumeroCaravana { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public int? EdadAproximada { get; set; }

    public bool Activo { get; set; } = true;

    public int RazaId { get; set; }
    public int SexoAnimalId { get; set; }

    public int? PadreId { get; set; }
    public int? MadreId { get; set; }

    public Raza Raza { get; set; } = null!;
    public SexoAnimal SexoAnimal { get; set; } = null!;

    public Animal? Padre { get; set; }
    public Animal? Madre { get; set; }

    public List<Animal> HijosComoPadre { get; set; } = new();
    public List<Animal> HijosComoMadre { get; set; } = new();

    public IngresoAnimal? IngresoAnimal { get; set; }

    public List<MovimientoPredio> MovimientosPredio { get; set; } = new();
    public List<Celo> Celos { get; set; } = new();

    public List<ServicioReproductivo> ServiciosComoHembra { get; set; } = new();
    public List<ServicioReproductivo> ServiciosComoMacho { get; set; } = new();

    public List<MuestraSemen> MuestrasSemenDonadas { get; set; } = new();

    public Nacimiento? NacimientoComoCria { get; set; }

    public List<ProduccionLeche> ProduccionesLeche { get; set; } = new();

    public SalidaAnimal? SalidaAnimal { get; set; }
}