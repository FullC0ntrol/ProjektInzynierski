using Microsoft.EntityFrameworkCore;
using ProjektInzynierski.Models;
using System;
using System.IO;

namespace ProjektInzynierski.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Turniej> Turnieje { get; set; } = null!;
        public DbSet<Mecz> Mecze { get; set; } = null!;
        public DbSet<Drużyna> Drużyny { get; set; } = null!;
        public DbSet<Zawodnik> Zawodnicy { get; set; } = null!;
        public DbSet<Sędzia> Sędziowie { get; set; } = null!;
        public DbSet<Boisko> Boiska { get; set; } = null!;
        public DbSet<Wynik> Wyniki { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "turniej_system.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Turniej>()
                .HasMany(t => t.Drużyny)
                .WithMany(d => d.Turnieje);

            modelBuilder.Entity<Turniej>()
                .HasMany(t => t.Mecze)
                .WithOne(m => m.Turniej)
                .HasForeignKey(m => m.TurniejId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Drużyna>()
                .HasMany(d => d.Zawodnicy)
                .WithOne(z => z.Drużyna)
                .HasForeignKey(z => z.DruzynaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Mecz>()
                .HasOne(m => m.Wynik)
                .WithOne(w => w.Mecz)
                .HasForeignKey<Wynik>(w => w.MeczId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Mecz>()
                .HasOne(m => m.Gospodarz)
                .WithMany()
                .HasForeignKey(m => m.GospodarzId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mecz>()
                .HasOne(m => m.Gość)
                .WithMany()
                .HasForeignKey(m => m.GoscId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
