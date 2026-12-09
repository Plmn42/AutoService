using AutoService.Helpers;
using AutoService.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Data
{
    public class AppDbContext : DbContext
    {
        public const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=AutoServiceDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Repair> Repairs => Set<Repair>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Client>(e =>
            {
                e.Property(x => x.FullName).IsRequired().HasMaxLength(100);
                e.Property(x => x.Phone).IsRequired().HasMaxLength(30);
                e.Property(x => x.Email).HasMaxLength(100);
            });

            b.Entity<Car>(e =>
            {
                e.Property(x => x.PlateNumber).IsRequired().HasMaxLength(15);
                e.HasIndex(x => x.PlateNumber).IsUnique();
                e.Property(x => x.Make).IsRequired().HasMaxLength(50);
                e.Property(x => x.Model).IsRequired().HasMaxLength(50);

                e.HasOne(x => x.Client)
                    .WithMany(c => c.Cars)
                    .HasForeignKey(x => x.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<Repair>(e =>
            {
                e.Property(x => x.Description).IsRequired().HasMaxLength(500);
                e.Property(x => x.Price).HasPrecision(10, 2);

                e.HasOne(x => x.Car)
                    .WithMany(c => c.Repairs)
                    .HasForeignKey(x => x.CarId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        public void SaveChangesSafe()
        {
            try
            {
                SaveChanges();
            }
            catch (DbUpdateException)
            {
                throw new AppException(
                    "Данните не могат да бъдат запазени. Възможно е регистрационният номер вече да съществува " +
                    "или записът да е свързан с други записи.");
            }
        }
    }
}
