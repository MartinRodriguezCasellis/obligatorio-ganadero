using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Especie> Especies { get; set; }
    public DbSet<Raza> Razas { get; set; }
    public DbSet<SexoAnimal> SexosAnimal { get; set; }
    public DbSet<Animal> Animales { get; set; }
    public DbSet<TipoIngresoAnimal> TiposIngresoAnimal { get; set; }
    public DbSet<IngresoAnimal> IngresosAnimal { get; set; }
    public DbSet<Predio> Predios { get; set; }
    public DbSet<MovimientoPredio> MovimientosPredio { get; set; }
    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Celo> Celos { get; set; }
    public DbSet<TipoReproduccion> TiposReproduccion { get; set; }
    public DbSet<ResultadoReproduccion> ResultadosReproduccion { get; set; }
    public DbSet<MuestraSemen> MuestrasSemen { get; set; }
    public DbSet<ServicioReproductivo> ServiciosReproductivos { get; set; }
    public DbSet<Nacimiento> Nacimientos { get; set; }
    public DbSet<ProduccionLeche> ProduccionesLeche { get; set; }
    public DbSet<TipoSalidaAnimal> TiposSalidaAnimal { get; set; }
    public DbSet<SalidaAnimal> SalidasAnimal { get; set; }
    public DbSet<ProduccionCarne> ProduccionesCarne { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Raza>()
            .HasOne(r => r.Especie)
            .WithMany(e => e.Razas)
            .HasForeignKey(r => r.EspecieId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Raza>()
            .Property(r => r.Nombre)
            .HasMaxLength(100);

        modelBuilder.Entity<Raza>()
            .HasIndex(r => new { r.EspecieId, r.Nombre })
            .IsUnique()
            .HasDatabaseName("UX_Razas_Especie_Nombre");

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Raza)
            .WithMany(r => r.Animales)
            .HasForeignKey(a => a.RazaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.SexoAnimal)
            .WithMany(s => s.Animales)
            .HasForeignKey(a => a.SexoAnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Padre)
            .WithMany(a => a.HijosComoPadre)
            .HasForeignKey(a => a.PadreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>()
            .HasOne(a => a.Madre)
            .WithMany(a => a.HijosComoMadre)
            .HasForeignKey(a => a.MadreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<IngresoAnimal>()
            .HasOne(i => i.TipoIngresoAnimal)
            .WithMany(t => t.IngresosAnimal)
            .HasForeignKey(i => i.TipoIngresoAnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<IngresoAnimal>()
            .HasOne(i => i.Animal)
            .WithOne(a => a.IngresoAnimal)
            .HasForeignKey<IngresoAnimal>(i => i.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<IngresoAnimal>()
            .HasIndex(i => i.AnimalId)
            .IsUnique();

        modelBuilder.Entity<IngresoAnimal>()
            .HasOne(i => i.RegistradoPor)
            .WithMany(u => u.IngresosRegistrados)
            .HasForeignKey(i => i.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MovimientoPredio>()
            .HasOne(m => m.Predio)
            .WithMany(p => p.MovimientosPredio)
            .HasForeignKey(m => m.PredioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MovimientoPredio>()
            .HasOne(m => m.Animal)
            .WithMany(a => a.MovimientosPredio)
            .HasForeignKey(m => m.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MovimientoPredio>()
            .HasOne(m => m.RegistradoPor)
            .WithMany(u => u.MovimientosRegistrados)
            .HasForeignKey(m => m.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Rol)
            .WithMany(r => r.Usuarios)
            .HasForeignKey(u => u.RolId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Celo>()
            .HasOne(c => c.Animal)
            .WithMany(a => a.Celos)
            .HasForeignKey(c => c.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Celo>()
            .HasOne(c => c.DetectadoPor)
            .WithMany(u => u.CelosDetectados)
            .HasForeignKey(c => c.DetectadoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Celo>()
            .HasOne(c => c.RegistradoPor)
            .WithMany(u => u.CelosRegistrados)
            .HasForeignKey(c => c.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MuestraSemen>()
            .HasOne(m => m.DonanteAnimal)
            .WithMany(a => a.MuestrasSemenDonadas)
            .HasForeignKey(m => m.DonanteAnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MuestraSemen>()
            .HasOne(m => m.Raza)
            .WithMany(r => r.MuestrasSemen)
            .HasForeignKey(m => m.RazaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MuestraSemen>()
            .HasOne(m => m.RegistradoPor)
            .WithMany(u => u.MuestrasSemenRegistradas)
            .HasForeignKey(m => m.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.TipoReproduccion)
            .WithMany(t => t.ServiciosReproductivos)
            .HasForeignKey(s => s.TipoReproduccionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.ResultadoReproduccion)
            .WithMany(r => r.ServiciosReproductivos)
            .HasForeignKey(s => s.ResultadoReproduccionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.Hembra)
            .WithMany(a => a.ServiciosComoHembra)
            .HasForeignKey(s => s.HembraId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.Macho)
            .WithMany(a => a.ServiciosComoMacho)
            .HasForeignKey(s => s.MachoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.MuestraSemen)
            .WithMany(m => m.ServiciosReproductivos)
            .HasForeignKey(s => s.MuestraSemenId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.Celo)
            .WithMany(c => c.ServiciosReproductivos)
            .HasForeignKey(s => s.CeloId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.Responsable)
            .WithMany(u => u.ServiciosComoResponsable)
            .HasForeignKey(s => s.ResponsableId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ServicioReproductivo>()
            .HasOne(s => s.RegistradoPor)
            .WithMany(u => u.ServiciosRegistrados)
            .HasForeignKey(s => s.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Nacimiento>()
            .HasOne(n => n.Cria)
            .WithOne(a => a.NacimientoComoCria)
            .HasForeignKey<Nacimiento>(n => n.CriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Nacimiento>()
            .HasIndex(n => n.CriaId)
            .IsUnique();

        modelBuilder.Entity<Nacimiento>()
            .HasOne(n => n.ServicioReproductivo)
            .WithMany(s => s.Nacimientos)
            .HasForeignKey(n => n.ServicioReproductivoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Nacimiento>()
            .HasOne(n => n.AsistidoPor)
            .WithMany(u => u.NacimientosAsistidos)
            .HasForeignKey(n => n.AsistidoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Nacimiento>()
            .HasOne(n => n.RegistradoPor)
            .WithMany(u => u.NacimientosRegistrados)
            .HasForeignKey(n => n.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProduccionLeche>()
            .HasOne(p => p.Animal)
            .WithMany(a => a.ProduccionesLeche)
            .HasForeignKey(p => p.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProduccionLeche>()
            .HasOne(p => p.RegistradoPor)
            .WithMany(u => u.ProduccionesLecheRegistradas)
            .HasForeignKey(p => p.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SalidaAnimal>()
            .HasOne(s => s.TipoSalidaAnimal)
            .WithMany(t => t.SalidasAnimal)
            .HasForeignKey(s => s.TipoSalidaAnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SalidaAnimal>()
            .HasOne(s => s.Animal)
            .WithOne(a => a.SalidaAnimal)
            .HasForeignKey<SalidaAnimal>(s => s.AnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SalidaAnimal>()
            .HasIndex(s => s.AnimalId)
            .IsUnique();

        modelBuilder.Entity<SalidaAnimal>()
            .HasOne(s => s.RegistradoPor)
            .WithMany(u => u.SalidasRegistradas)
            .HasForeignKey(s => s.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProduccionCarne>()
            .HasOne(p => p.SalidaAnimal)
            .WithOne(s => s.ProduccionCarne)
            .HasForeignKey<ProduccionCarne>(p => p.SalidaAnimalId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProduccionCarne>()
            .HasIndex(p => p.SalidaAnimalId)
            .IsUnique();

        modelBuilder.Entity<ProduccionCarne>()
            .HasOne(p => p.RegistradoPor)
            .WithMany(u => u.ProduccionesCarneRegistradas)
            .HasForeignKey(p => p.RegistradoPorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Animal>().HasIndex(a => a.NumeroCaravana);
        modelBuilder.Entity<Animal>().HasIndex(a => a.Activo);
        modelBuilder.Entity<Animal>().HasIndex(a => a.RazaId);

        modelBuilder.Entity<MovimientoPredio>().HasIndex(m => m.AnimalId);
        modelBuilder.Entity<MovimientoPredio>().HasIndex(m => m.PredioId);
        modelBuilder.Entity<MovimientoPredio>().HasIndex(m => m.FechaHasta);

        modelBuilder.Entity<ServicioReproductivo>().HasIndex(s => s.HembraId);
        modelBuilder.Entity<ServicioReproductivo>().HasIndex(s => s.MachoId);
        modelBuilder.Entity<ServicioReproductivo>().HasIndex(s => s.MuestraSemenId);
        modelBuilder.Entity<ServicioReproductivo>().HasIndex(s => s.ResponsableId);
        modelBuilder.Entity<ServicioReproductivo>().HasIndex(s => s.ResultadoReproduccionId);

        modelBuilder.Entity<ProduccionLeche>().HasIndex(p => p.AnimalId);
        modelBuilder.Entity<ProduccionLeche>().HasIndex(p => p.Fecha);

        modelBuilder.Entity<SalidaAnimal>().HasIndex(s => s.TipoSalidaAnimalId);

        modelBuilder.Entity<ProduccionLeche>()
            .Property(p => p.CantidadDeLitros)
            .HasPrecision(10, 2);

        modelBuilder.Entity<ProduccionCarne>()
            .Property(p => p.PesoVivoKg)
            .HasPrecision(10, 2);

        modelBuilder.Entity<ProduccionCarne>()
            .Property(p => p.KilosCarneObtenidos)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Email)
            .HasMaxLength(150);

        modelBuilder.Entity<Usuario>()
            .Property(u => u.PasswordHash)
            .HasMaxLength(255);

        modelBuilder.Entity<Animal>()
            .Property(a => a.Descripcion)
            .HasMaxLength(500);

        modelBuilder.Entity<MuestraSemen>()
            .Property(m => m.Codigo)
            .HasMaxLength(50);

        modelBuilder.Entity<MuestraSemen>()
            .Property(m => m.NombreDonanteExterno)
            .HasMaxLength(150);

        modelBuilder.Entity<MuestraSemen>()
            .Property(m => m.Proveedor)
            .HasMaxLength(150);
    }
}