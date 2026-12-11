using KallpaGymOS.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KallpaGymOS.Infrastructure.Persistence;

public class KallpaGymDbContext : IdentityDbContext<IdentityUser>
{
    public KallpaGymDbContext(DbContextOptions<KallpaGymDbContext> options)
        : base(options)
    {
    }

    public DbSet<Socio> Socios => Set<Socio>();
    public DbSet<Plan> Planes => Set<Plan>();
    public DbSet<Membresia> Membresias => Set<Membresia>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<AuditoriaLog> AuditoriaLogs => Set<AuditoriaLog>();
    public DbSet<ConfiguracionGimnasio> ConfiguracionesGimnasio => Set<ConfiguracionGimnasio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Socio>(entity =>
        {
            entity.ToTable("Socios");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Dni).IsRequired().HasMaxLength(15);
            entity.HasIndex(s => s.Dni).IsUnique();
            entity.Property(s => s.Nombres).IsRequired().HasMaxLength(100);
            entity.Property(s => s.Apellidos).IsRequired().HasMaxLength(100);
            entity.Property(s => s.Telefono).HasMaxLength(20);
            entity.Property(s => s.Email).HasMaxLength(150);
            entity.Property(s => s.FotoUrl).HasMaxLength(300);
            entity.Property(s => s.CodigoQr).IsRequired().HasMaxLength(30);
            entity.HasIndex(s => s.CodigoQr).IsUnique();
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.ToTable("Planes");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nombre).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Descripcion).HasMaxLength(300);
            entity.Property(p => p.Precio).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Membresia>(entity =>
        {
            entity.ToTable("Membresias");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Observaciones).HasMaxLength(300);
            entity.Property(m => m.RegistradoPor).HasMaxLength(150);

            entity.HasOne(m => m.Socio)
                .WithMany(s => s.Membresias)
                .HasForeignKey(m => m.SocioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(m => m.Plan)
                .WithMany(p => p.Membresias)
                .HasForeignKey(m => m.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.ToTable("Pagos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Monto).HasPrecision(10, 2);
            entity.Property(p => p.ReferenciaOperacion).HasMaxLength(100);
            entity.Property(p => p.RegistradoPor).HasMaxLength(150);

            entity.HasOne(p => p.Membresia)
                .WithMany(m => m.Pagos)
                .HasForeignKey(p => p.MembresiaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.ToTable("Asistencias");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.MotivoRechazo).HasMaxLength(200);
            entity.Property(a => a.RegistradoPor).HasMaxLength(150);

            entity.HasOne(a => a.Socio)
                .WithMany(s => s.Asistencias)
                .HasForeignKey(a => a.SocioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Membresia)
                .WithMany(m => m.Asistencias)
                .HasForeignKey(a => a.MembresiaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AuditoriaLog>(entity =>
        {
            entity.ToTable("AuditoriaLogs");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.UsuarioEmail).IsRequired().HasMaxLength(150);
            entity.Property(l => l.Accion).IsRequired().HasMaxLength(60);
            entity.Property(l => l.Entidad).IsRequired().HasMaxLength(60);
            entity.Property(l => l.Detalle).IsRequired().HasMaxLength(500);
            entity.HasIndex(l => l.Fecha);
        });

        modelBuilder.Entity<ConfiguracionGimnasio>(entity =>
        {
            entity.ToTable("ConfiguracionesGimnasio");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.NombreGimnasio).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Ruc).HasMaxLength(20);
            entity.Property(c => c.Direccion).HasMaxLength(200);
            entity.Property(c => c.Telefono).HasMaxLength(30);
            entity.Property(c => c.LogoUrl).HasMaxLength(300);
            entity.Property(c => c.PlantillaWhatsApp).IsRequired().HasMaxLength(500);
            entity.Property(c => c.MensajePieRecibo).IsRequired().HasMaxLength(250);
        });
    }
}
