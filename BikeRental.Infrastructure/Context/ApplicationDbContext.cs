using BikeRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.Infrastructure.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Bicicleta> Bicicletas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Mapeo explícito de Llaves Primarias (Evita el error 'Invalid column name Id')
            modelBuilder.Entity<Bicicleta>()
                .HasKey(b => b.BicicletaID);

            modelBuilder.Entity<Cliente>()
                .HasKey(c => c.ClienteID);

            modelBuilder.Entity<Reserva>()
                .HasKey(r => r.ReservaID);

            modelBuilder.Entity<Pago>()
                .HasKey(p => p.PagoID);

            // 2. Configuraciones de Relaciones y Claves Foráneas
            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Cliente)
                .WithMany()
                .HasForeignKey(r => r.ClienteID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Bicicleta)
                .WithMany()
                .HasForeignKey(r => r.BicicletaID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Reserva)
                .WithMany()
                .HasForeignKey(p => p.ReservaID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}