using System;
using System.Collections.Generic;
using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public partial class TiendaDbContext : DbContext
    {
        public TiendaDbContext()
        {
        }

        public TiendaDbContext(DbContextOptions<TiendaDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Categoria> Categorias { get; set; }
        public virtual DbSet<Producto> Productos { get; set; }
        public virtual DbSet<Compra> Compras { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code.
            => optionsBuilder.UseNpgsql("Host=localhost;Database=tienda_db;Username=postgres;Password=Diosesbueno-1");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("categorias_pkey");

                entity.ToTable("categorias");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .HasColumnName("nombre");
            });

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("productos_pkey");

                entity.ToTable("productos");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.CategoriaId).HasColumnName("categoria_id");
                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .HasColumnName("nombre");
                entity.Property(e => e.Precio)
                    .HasPrecision(10, 2)
                    .HasColumnName("precio");

                entity.HasOne(d => d.Categoria).WithMany(p => p.Productos)
                    .HasForeignKey(d => d.CategoriaId)
                    .HasConstraintName("fk_categoria");
            });

            modelBuilder.Entity<Compra>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("compras_pkey");

                entity.ToTable("compras");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.ProductoId).HasColumnName("producto_id");
                entity.Property(e => e.Cantidad).HasColumnName("cantidad");
                entity.Property(e => e.Fecha).HasColumnName("fecha");

                entity.HasOne(d => d.Producto)
                    .WithMany(p => p.Compras)
                    .HasForeignKey(d => d.ProductoId)
                    .HasConstraintName("fk_producto");
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                
                entity.HasKey(e => e.Id).HasName("usuarios_pkey");

                entity.ToTable("usuarios");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Nombre).HasColumnName("nombre")
                .HasMaxLength(100);
                entity.Property(e => e.Email).HasColumnName("email")
                .HasMaxLength(100);
                entity.Property(e => e.Password).HasColumnName("password")
                .HasMaxLength(255);
                entity.Property(e => e.Rol).HasColumnName("rol")
                .HasMaxLength(50);

            });

            OnModelCreatingPartial(modelBuilder);
        }

        

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
