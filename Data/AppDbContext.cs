using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PetMatch.Models;

namespace PetMatch.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Animal> Animal { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Animal>(entity =>
        {
            entity.HasKey(e => e.IdAnimal).HasName("PK__animal__1967CD2F1E59C726");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Animal)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_animal_usuario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuario__4E3E04AD2C376E28");

            entity.Property(e => e.TipoUsuario).HasDefaultValue("usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
