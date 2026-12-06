using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using SalonFrumusete.Models;

namespace SalonFrumusete.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Specialist> Specialisti => Set<Specialist>();
        public DbSet<ProgramareSalon> Programari => Set<ProgramareSalon>();

        // Baza de date se află în LocalApplicationData, deci nu ajunge niciodată în depozitul Git
        public static string CaleBazaDeDate
        {
            get
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SalonFrumusete");
                Directory.CreateDirectory(folder);
                return Path.Combine(folder, "salon.db");
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={CaleBazaDeDate}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Specialist>(e =>
            {
                e.Property(s => s.Nume).IsRequired().HasMaxLength(100);
                e.Property(s => s.Specializare).HasMaxLength(100);
            });

            modelBuilder.Entity<ProgramareSalon>(e =>
            {
                e.Property(p => p.NumeClient).IsRequired().HasMaxLength(100);
                e.Property(p => p.Serviciu).IsRequired().HasMaxLength(100);

                // Relația 1:N: un specialist are mai multe programări
                e.HasOne(p => p.SpecialistAlocat)
                 .WithMany(s => s.Programari)
                 .HasForeignKey(p => p.SpecialistId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
