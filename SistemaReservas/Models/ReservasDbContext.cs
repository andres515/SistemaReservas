using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaReservas.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace SistemaReservas.Models;

public partial class ReservasDbContext : IdentityDbContext<User>
{
    public ReservasDbContext()
    {
    }

    public ReservasDbContext(DbContextOptions<ReservasDbContext> options)
        : base(options)
    {
    }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    public DbSet<TipoSede> TiposSede { get; set; }
    public DbSet<TipoAlojamiento> TiposAlojamiento { get; set; }
    public DbSet<Temporada> Temporadas { get; set; }
    public DbSet<FechaEspecial> FechasEspeciales { get; set; }
    public DbSet<Sede> Sedes { get; set; }
    public DbSet<Alojamiento> Alojamientos { get; set; }
    public DbSet<HabitacionesAlojamiento> HabitacionesAlojamiento { get; set; }
    public DbSet<Tarifa> Tarifas { get; set; }
    public DbSet<BloqueoAlojamiento> BloqueosAlojamiento { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<ReservaDetalle> ReservaDetalles { get; set; }
    public DbSet<Pago> Pagos { get; set; }
    public DbSet<HabitacionDisponibleViewModel> HabitacionesDisponibles { get; set; }
    public DbSet<ReservaDetalle> ReservaDetalle { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {

        base.OnModelCreating(builder);

        builder.Entity<TipoSede>().ToTable("TiposSede");
        builder.Entity<TipoAlojamiento>().ToTable("TiposAlojamiento");
        builder.Entity<Temporada>().ToTable("Temporadas");
        builder.Entity<FechaEspecial>().ToTable("FechasEspeciales");
        builder.Entity<Sede>().ToTable("Sedes");
        builder.Entity<Alojamiento>().ToTable("Alojamientos");
        builder.Entity<HabitacionesAlojamiento>().ToTable("HabitacionesAlojamiento");
        builder.Entity<Tarifa>().ToTable("Tarifas");
        builder.Entity<BloqueoAlojamiento>().ToTable("BloqueosAlojamiento");
        builder.Entity<Reserva>().ToTable("Reservas");
        builder.Entity<ReservaDetalle>().ToTable("ReservaDetalle");
        builder.Entity<Pago>().ToTable("Pagos");

    
        // TIPOSEDE
      
        builder.Entity<TipoSede>(entity =>
        {
            entity.HasKey(e => e.IdTipoSede);

            entity.Property(e => e.NombreTipoSede)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.HasIndex(e => e.NombreTipoSede)
                  .IsUnique();
        });

       
        // TIPOALOJAMIENTO
  
        builder.Entity<TipoAlojamiento>(entity =>
        {
            entity.HasKey(e => e.IdTipoAlojamiento);

            entity.Property(e => e.NombreTipoAlojamiento)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.HasIndex(e => e.NombreTipoAlojamiento)
                  .IsUnique();
        });

      
        // TEMPORADA
   
        builder.Entity<Temporada>(entity =>
        {
            entity.HasKey(e => e.IdTemporada);

            entity.Property(e => e.Nombre)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.FechaInicio)
                  .HasColumnType("date");

            entity.Property(e => e.FechaFin)
                  .HasColumnType("date");

            entity.Property(e => e.Activa)
                  .HasDefaultValue(true);

            entity.HasIndex(e => new { e.FechaInicio, e.FechaFin });
        });

        // FECHAESPECIAL
       
        builder.Entity<FechaEspecial>(entity =>
        {
            entity.HasKey(e => e.IdFechaEspecial);

            entity.Property(e => e.Fecha)
                  .HasColumnType("date");

            entity.Property(e => e.TipoFechaEspecial)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.Descripcion)
                  .HasMaxLength(200);

            entity.HasIndex(e => new { e.Fecha, e.TipoFechaEspecial })
                  .IsUnique();
        });

      
        // SEDE
     
        builder.Entity<Sede>(entity =>
        {
            entity.HasKey(e => e.IdSede);

            entity.Property(e => e.Nombre)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Ciudad)
                  .HasMaxLength(100);

            entity.Property(e => e.Descripcion)
                  .HasMaxLength(500);

            entity.Property(e => e.Activa)
                  .HasDefaultValue(true);

            entity.HasOne(e => e.TipoSede)
                  .WithMany(ts => ts.Sedes)
                  .HasForeignKey(e => e.IdTipoSede)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Nombre)
                  .IsUnique();
        });

      
        // ALOJAMIENTO
       
        builder.Entity<Alojamiento>(entity =>
        {
            entity.HasKey(e => e.IdAlojamiento);

            entity.Property(e => e.Nombre)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.Descripcion)
                  .HasMaxLength(1000);

            entity.Property(e => e.CapacidadMinima)
                  .HasDefaultValue(1);

            entity.Property(e => e.CantidadHabitaciones)
                  .HasDefaultValue(1);

            entity.Property(e => e.TieneBano).HasDefaultValue(false);
            entity.Property(e => e.TieneCocina).HasDefaultValue(false);
            entity.Property(e => e.TieneTV).HasDefaultValue(false);
            entity.Property(e => e.TieneNevera).HasDefaultValue(false);
            entity.Property(e => e.TieneTerraza).HasDefaultValue(false);
            entity.Property(e => e.TieneParqueadero).HasDefaultValue(false);
            entity.Property(e => e.EsNuevo).HasDefaultValue(false);
            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasOne(e => e.Sede)
                  .WithMany(s => s.Alojamientos)
                  .HasForeignKey(e => e.IdSede)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TipoAlojamiento)
                  .WithMany(ta => ta.Alojamientos)
                  .HasForeignKey(e => e.IdTipoAlojamiento)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.IdSede, e.Nombre })
                  .IsUnique();

            entity.HasIndex(e => new { e.IdSede, e.Activo });

            entity.HasCheckConstraint("CK_Alojamientos_CapacidadMinima", "[CapacidadMinima] >= 1");
            entity.HasCheckConstraint("CK_Alojamientos_CapacidadMaxima", "[CapacidadMaxima] >= [CapacidadMinima]");
            entity.HasCheckConstraint("CK_Alojamientos_CantidadHabitaciones", "[CantidadHabitaciones] >= 1");
        });

       
        // HABITACIONALOJAMIENTO
     
        builder.Entity<HabitacionesAlojamiento>(entity =>
        {
            entity.HasKey(e => e.IdHabitacionAlojamiento);

            entity.Property(e => e.Nombre)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(e => e.CantidadCamasSencillas).HasDefaultValue(0);
            entity.Property(e => e.CantidadCamasDobles).HasDefaultValue(0);
            entity.Property(e => e.CantidadCamarotes).HasDefaultValue(0);
            entity.Property(e => e.CantidadSofaCama).HasDefaultValue(0);
            entity.Property(e => e.CantidadCamasAuxiliares).HasDefaultValue(0);
            entity.Property(e => e.TieneBanoPrivado).HasDefaultValue(false);

            entity.HasOne(e => e.Alojamiento)
                  .WithMany(a => a.HabitacionesAlojamiento)
                  .HasForeignKey(e => e.IdAlojamiento)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.IdAlojamiento, e.Nombre })
                  .IsUnique();

            entity.HasCheckConstraint("CK_HabitacionesAlojamiento_CamasSencillas", "[CantidadCamasSencillas] >= 0");
            entity.HasCheckConstraint("CK_HabitacionesAlojamiento_CamasDobles", "[CantidadCamasDobles] >= 0");
            entity.HasCheckConstraint("CK_HabitacionesAlojamiento_Camarotes", "[CantidadCamarotes] >= 0");
            entity.HasCheckConstraint("CK_HabitacionesAlojamiento_SofaCama", "[CantidadSofaCama] >= 0");
            entity.HasCheckConstraint("CK_HabitacionesAlojamiento_CamasAuxiliares", "[CantidadCamasAuxiliares] >= 0");
        });

   
        // TARIFA
     
        builder.Entity<Tarifa>(entity =>
        {
            entity.HasKey(e => e.IdTarifa);

            entity.Property(e => e.TipoCobro)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.Valor)
                  .HasPrecision(18, 2);

            entity.Property(e => e.Concepto)
                  .HasMaxLength(200);

            entity.Property(e => e.AplicaLunes).HasDefaultValue(true);
            entity.Property(e => e.AplicaMartes).HasDefaultValue(true);
            entity.Property(e => e.AplicaMiercoles).HasDefaultValue(true);
            entity.Property(e => e.AplicaJueves).HasDefaultValue(true);
            entity.Property(e => e.AplicaViernes).HasDefaultValue(true);
            entity.Property(e => e.AplicaSabado).HasDefaultValue(true);
            entity.Property(e => e.AplicaDomingo).HasDefaultValue(true);
            entity.Property(e => e.ExcluyeFestivos).HasDefaultValue(false);
            entity.Property(e => e.ExcluyeSemanaEscolar).HasDefaultValue(false);
            entity.Property(e => e.Prioridad).HasDefaultValue(1);
            entity.Property(e => e.Activa).HasDefaultValue(true);

            entity.HasOne(e => e.Temporada)
                  .WithMany(t => t.Tarifas)
                  .HasForeignKey(e => e.IdTemporada)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Sede)
                  .WithMany(s => s.Tarifas)
                  .HasForeignKey(e => e.IdSede)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Alojamiento)
                  .WithMany(a => a.Tarifas)
                  .HasForeignKey(e => e.IdAlojamiento)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TipoAlojamiento)
                  .WithMany(ta => ta.Tarifas)
                  .HasForeignKey(e => e.IdTipoAlojamiento)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new
            {
                e.Activa,
                e.TipoCobro,
                e.IdTemporada,
                e.IdSede,
                e.IdAlojamiento,
                e.IdTipoAlojamiento,
                e.Prioridad
            });

            entity.HasCheckConstraint("CK_Tarifas_Valor", "[Valor] >= 0");
        });

     
        // BLOQUEOALOJAMIENTO
   
        builder.Entity<BloqueoAlojamiento>(entity =>
        {
            entity.HasKey(e => e.IdBloqueo);

            entity.Property(e => e.FechaInicio)
                  .HasColumnType("date");

            entity.Property(e => e.FechaFin)
                  .HasColumnType("date");

            entity.Property(e => e.Motivo)
                  .HasMaxLength(200);

            entity.Property(e => e.Activo)
                  .HasDefaultValue(true);

            entity.HasOne(e => e.Alojamiento)
                  .WithMany(a => a.BloqueosAlojamiento)
                  .HasForeignKey(e => e.IdAlojamiento)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.IdAlojamiento, e.FechaInicio, e.FechaFin });

            entity.HasCheckConstraint("CK_BloqueosAlojamiento_Fechas", "[FechaFin] > [FechaInicio]");
        });

    
        // RESERVA
   
        builder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.IdReserva);

            entity.Property(e => e.UsuarioId)
                  .HasMaxLength(450)
                  .IsRequired();

            entity.Property(e => e.FechaReserva)
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.FechaInicio)
                  .HasColumnType("date");

            entity.Property(e => e.FechaFin)
                  .HasColumnType("date");

            entity.Property(e => e.EstadoReserva)
                  .HasMaxLength(30)
                  .IsRequired();

            entity.Property(e => e.ValorCalculado)
                  .HasPrecision(18, 2);

            entity.Property(e => e.ValorPagado)
                  .HasPrecision(18, 2);

            entity.Property(e => e.Observaciones)
                  .HasMaxLength(500);

            entity.HasOne(e => e.Usuario)
                  .WithMany(u => u.Reservas)
                  .HasForeignKey(e => e.UsuarioId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.EstadoReserva, e.FechaInicio, e.FechaFin });

            entity.HasCheckConstraint("CK_Reservas_Fechas", "[FechaFin] > [FechaInicio]");
            entity.HasCheckConstraint("CK_Reservas_CantidadPersonas", "[CantidadPersonas] > 0");
            entity.HasCheckConstraint("CK_Reservas_ValorCalculado", "[ValorCalculado] >= 0");
            entity.HasCheckConstraint("CK_Reservas_ValorPagado", "[ValorPagado] >= 0");
        });

    
        // RESERVADETALLE
    
        builder.Entity<ReservaDetalle>(entity =>
        {
            entity.HasKey(e => e.IdReservaDetalle);

            entity.Property(e => e.ValorNoche)
                  .HasPrecision(18, 2);

            entity.Property(e => e.ValorSubtotal)
                  .HasPrecision(18, 2);

            entity.HasOne(e => e.Reserva)
                  .WithMany(r => r.ReservaDetalles)
                  .HasForeignKey(e => e.IdReserva)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Alojamiento)
                  .WithMany(a => a.ReservaDetalles)
                  .HasForeignKey(e => e.IdAlojamiento)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.IdAlojamiento, e.IdReserva });

            entity.HasCheckConstraint("CK_ReservaDetalle_CantidadNoches", "[CantidadNoches] > 0");
            entity.HasCheckConstraint("CK_ReservaDetalle_ValorNoche", "[ValorNoche] >= 0");
            entity.HasCheckConstraint("CK_ReservaDetalle_ValorSubtotal", "[ValorSubtotal] >= 0");
        });

    
        // PAGO
      
        builder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago);

            entity.Property(e => e.FechaPago)
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("GETDATE()");

            entity.Property(e => e.ValorPagado)
                  .HasPrecision(18, 2);

            entity.Property(e => e.MetodoPago)
                  .HasMaxLength(50)
                  .IsRequired();

            entity.Property(e => e.EstadoPago)
                  .HasMaxLength(30)
                  .IsRequired();

            entity.Property(e => e.ReferenciaPago)
                  .HasMaxLength(100);

            entity.HasOne(e => e.Reserva)
                  .WithMany(r => r.Pagos)
                  .HasForeignKey(e => e.IdReserva)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.IdReserva);

            entity.HasCheckConstraint("CK_Pagos_ValorPagado", "[ValorPagado] >= 0");
        });

        // VIEWMODEL DEL STORED PROCEDURE
        builder.Entity<HabitacionDisponibleViewModel>()
               .HasNoKey();


    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
