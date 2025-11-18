using Microsoft.EntityFrameworkCore;
using SmartBook.Domain.Entities;

namespace SmartBook.Persistence.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Ingreso> Ingresos { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }

        /*protected override void OnModelCreating(ModelBuilder modelBuilder)  
        {
            base.OnModelCreating(modelBuilder);

         
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("Clientes");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Identificacion).IsRequired().HasMaxLength(50);
                entity.Property(c => c.Nombres).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Celular).IsRequired().HasMaxLength(10);
                entity.HasIndex(c => c.Identificacion).IsUnique();
                entity.HasIndex(c => c.Email).IsUnique();
                entity.HasIndex(c => c.Celular).IsUnique();
            });

           
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Identificacion).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Nombres).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Password).IsRequired().HasMaxLength(255);
                entity.HasIndex(u => u.Identificacion).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

           
            modelBuilder.Entity<Libro>(entity =>
            {
                entity.ToTable("Libros");
                entity.HasKey(l => l.Id);
                entity.Property(l => l.Nombre).IsRequired().HasMaxLength(200);
                entity.Property(l => l.Nivel).IsRequired().HasMaxLength(50);
                entity.Property(l => l.Editorial).IsRequired().HasMaxLength(100);
                entity.Property(l => l.Stock).HasDefaultValue(0);
            });

       
            modelBuilder.Entity<Ingreso>(entity =>
            {
                entity.ToTable("Ingresos");
                entity.HasKey(i => i.Id);
                entity.Property(i => i.Lote).IsRequired().HasMaxLength(20);
                entity.Property(i => i.ValorCompra).HasColumnType("decimal(10,2)");
                entity.Property(i => i.ValorVentaPublico).HasColumnType("decimal(10,2)");

                entity.HasOne(i => i.Libro)
                    .WithMany(l => l.Ingresos)
                    .HasForeignKey(i => i.LibroId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

          
            modelBuilder.Entity<Venta>(entity =>
            {
                entity.ToTable("Ventas");
                entity.HasKey(v => v.Id);

                entity.Property(v => v.NumeroReciboPago).IsRequired().HasMaxLength(50);
                entity.Property(v => v.Total).HasColumnType("decimal(10,2)");

                entity.HasOne(v => v.Cliente)
                    .WithMany()
                    .HasForeignKey(v => v.ClienteId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(v => v.Usuario)
                    .WithMany()
                    .HasForeignKey(v => v.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

         
            modelBuilder.Entity<DetalleVenta>(entity =>
            {
                entity.ToTable("DetalleVentas");
                entity.HasKey(d => d.Id);

                entity.Property(d => d.Lote).IsRequired().HasMaxLength(20);
                entity.Property(d => d.ValorUnitario).HasColumnType("decimal(10,2)");
                entity.Property(d => d.Subtotal).HasColumnType("decimal(10,2)");

                entity.HasOne(d => d.Venta)
                    .WithMany(v => v.DetalleVentas)
                    .HasForeignKey(d => d.VentaId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Libro)
                    .WithMany()
                    .HasForeignKey(d => d.LibroId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }*/
    }
}