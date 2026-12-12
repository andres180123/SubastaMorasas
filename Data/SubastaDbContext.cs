using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SubastaMorasas.Models;

namespace SubastaMorasas.Data;

public partial class SubastaDbContext : DbContext
{
    public SubastaDbContext(DbContextOptions<SubastaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Oferta> Ofertas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Subasta> Subastas { get; set; }

    public virtual DbSet<DetalleSubasta> DetalleSubastas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PRIMARY");

            entity.ToTable("clientes");

            entity.HasIndex(e => e.Correo, "correo").IsUnique();

            entity.HasIndex(e => e.Documento, "documento").IsUnique();

            entity.Property(e => e.IdCliente)
                .HasColumnType("int(11)")
                .HasColumnName("id_cliente");
            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .HasColumnName("apellido");
            entity.Property(e => e.Correo)
                .HasMaxLength(80)
                .HasColumnName("correo");
            entity.Property(e => e.Documento)
                .HasMaxLength(15)
                .HasColumnName("documento");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PRIMARY");

            entity.ToTable("empleados");

            entity.Property(e => e.IdEmpleado)
                .HasColumnType("int(11)")
                .HasColumnName("id_empleado");
            entity.Property(e => e.Cargo)
                .HasMaxLength(40)
                .HasColumnName("cargo");
            entity.Property(e => e.Correo)
                .HasMaxLength(80)
                .HasColumnName("correo");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Oferta>(entity =>
        {
            entity.HasKey(e => e.IdOferta).HasName("PRIMARY");

            entity.ToTable("ofertas");

            entity.HasIndex(e => e.IdCliente, "fk_ofertas_clientes");

            entity.HasIndex(e => e.IdSubasta, "fk_ofertas_subastas");

            entity.Property(e => e.IdOferta)
                .HasColumnType("int(11)")
                .HasColumnName("id_oferta");
            entity.Property(e => e.FechaOferta)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("fecha_oferta");
            entity.Property(e => e.IdCliente)
                .HasColumnType("int(11)")
                .HasColumnName("id_cliente");
            entity.Property(e => e.IdSubasta)
                .HasColumnType("int(11)")
                .HasColumnName("id_subasta");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Oferta)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ofertas_clientes");

            entity.HasOne(d => d.IdSubastaNavigation).WithMany(p => p.Oferta)
                .HasForeignKey(d => d.IdSubasta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ofertas_subastas");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PRIMARY");

            entity.ToTable("productos");

            entity.Property(e => e.IdProducto)
                .HasColumnType("int(11)")
                .HasColumnName("id_producto");
            entity.Property(e => e.Categoria)
                .HasMaxLength(40)
                .HasColumnName("categoria");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .HasColumnName("marca");
            entity.Property(e => e.Nombre)
                .HasMaxLength(80)
                .HasColumnName("nombre");
            entity.Property(e => e.PrecioBase)
                .HasPrecision(10, 2)
                .HasColumnName("precio_base");
            entity.Property(e => e.Stock)
                .HasDefaultValueSql("'0'")
                .HasColumnType("int(11)")
                .HasColumnName("stock");
        });

        modelBuilder.Entity<Subasta>(entity =>
        {
            
            entity.HasKey(e => e.IdSubasta).HasName("PRIMARY");

            entity.ToTable("subastas");

            entity.HasIndex(e => e.IdCliente, "id_cliente");

            entity.HasIndex(e => e.IdEmpleado, "id_empleado");

            entity.Property(e => e.IdSubasta)
                .HasColumnType("int(11)")
                .HasColumnName("id_subasta");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.IdCliente)
                .HasColumnType("int(11)")
                .HasColumnName("id_cliente");
            entity.Property(e => e.IdEmpleado)
                .HasColumnType("int(11)")
                .HasColumnName("id_empleado");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasColumnName("total");
entity.Property(e => e.IdClienteGanador)
    .HasColumnType("int(11)")
    .HasColumnName("id_cliente_ganador");
                entity.Property(e => e.FechaFin)
    .HasColumnName("fecha_fin");

    

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Subasta)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("subastas_ibfk_1");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Subasta)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("subastas_ibfk_2");
        });
        modelBuilder.Entity<DetalleSubasta>(entity =>
{
    entity.HasKey(e => e.IdDetalle).HasName("PRIMARY");

    entity.ToTable("detalle_subasta");

    entity.HasIndex(e => e.IdSubasta, "id_subasta");

    entity.HasIndex(e => e.IdProducto, "id_producto");

    entity.Property(e => e.IdDetalle)
        .HasColumnType("int(11)")
        .HasColumnName("id_detalle");

    entity.Property(e => e.IdSubasta)
        .HasColumnType("int(11)")
        .HasColumnName("id_subasta");

    entity.Property(e => e.IdProducto)
        .HasColumnType("int(11)")
        .HasColumnName("id_producto");

    entity.Property(e => e.Cantidad)
        .HasColumnType("int(11)")
        .HasColumnName("cantidad");

    entity.Property(e => e.PrecioFinal)
        .HasPrecision(10, 2)
        .HasColumnName("precio_final");

    entity.HasOne(d => d.IdSubastaNavigation)
        .WithMany()
        .HasForeignKey(d => d.IdSubasta)
        .OnDelete(DeleteBehavior.ClientSetNull);

    entity.HasOne(d => d.IdProductoNavigation)
        .WithMany()
        .HasForeignKey(d => d.IdProducto)
        .OnDelete(DeleteBehavior.ClientSetNull);
});

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
