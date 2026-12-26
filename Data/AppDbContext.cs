using System;
using System.IO;
using GodzillaRater.Models;
using Microsoft.EntityFrameworkCore;

namespace GodzillaRater.Data;

public class AppDbContext : DbContext
{
    public DbSet<Film> Films => Set<Film>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dir = Path.Combine(folder, "GodzillaRater");
        Directory.CreateDirectory(dir);

        var dbPath = Path.Combine(dir, "godzilla.db");
        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Film>()
            .Property(f => f.Era)
            .HasConversion<string>();
    }
}