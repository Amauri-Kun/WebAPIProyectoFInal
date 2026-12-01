
using Microsoft.EntityFrameworkCore;
using WebAPI.Models;

namespace WebAPI.Data;

public class WebAPIDbContext : DbContext
{
    public WebAPIDbContext(DbContextOptions<WebAPIDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<Movimiento> Movimientos => Set<Movimiento>();
    public DbSet<Presupuesto> Presupuestos => Set<Presupuesto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(e => e.FirebaseUid);

            entity.Property(e => e.FirebaseUid)
                .IsRequired()
                .HasMaxLength(128);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.FotoUrl)
                .HasMaxLength(500);

            entity.Property(e => e.FechaRegistro)
                .IsRequired();
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.ToTable("Categoria");
            entity.HasKey(e => e.IdCategoria);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Tipo)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(250);

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Categorias)
                .HasForeignKey(e => e.FirebaseUid)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.ToTable("Cuenta");
            entity.HasKey(e => e.IdCuenta);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.TipoCuenta)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.SaldoInicial)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Cuentas)
                .HasForeignKey(e => e.FirebaseUid)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.ToTable("Movimiento");
            entity.HasKey(e => e.IdMovimiento);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(250);

            entity.Property(e => e.Monto)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.Tipo)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(e => e.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Cuenta)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(e => e.IdCuenta)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Movimientos)
                .HasForeignKey(e => e.FirebaseUid)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Presupuesto>(entity =>
        {
            entity.ToTable("Presupuesto");
            entity.HasKey(e => e.IdPresupuesto);

            entity.Property(e => e.Limite)
                .HasColumnType("decimal(18,2)");

            entity.HasOne(e => e.Categoria)
                .WithMany(c => c.Presupuestos)
                .HasForeignKey(e => e.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Presupuestos)
                .HasForeignKey(e => e.FirebaseUid)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
