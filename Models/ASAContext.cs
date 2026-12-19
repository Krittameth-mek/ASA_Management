using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ASA_Management.Models;

public partial class ASAContext : DbContext
{
    public ASAContext()
    {
    }

    public ASAContext(DbContextOptions<ASAContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Albums { get; set; }

    public virtual DbSet<AlbumCover> AlbumCovers { get; set; }

    public virtual DbSet<Artist> Artists { get; set; }

    public virtual DbSet<Crew> Crews { get; set; }

    public virtual DbSet<FileInformation> FileInformations { get; set; }

    public virtual DbSet<Song> Songs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB; Initial Catalog = ASA; Integrated Security = True; Pooling = False; Encrypt = False; TrustServerCertificate = True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Thai_CI_AS");

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasMany(d => d.Songs).WithMany(p => p.Albums)
                .UsingEntity<Dictionary<string, object>>(
                    "AlbumContaining",
                    r => r.HasOne<Song>().WithMany()
                        .HasForeignKey("Song")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_AlbumContaining_Song"),
                    l => l.HasOne<Album>().WithMany()
                        .HasForeignKey("Album")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_AlbumContaining_Album"),
                    j =>
                    {
                        j.HasKey("Album", "Song");
                        j.ToTable("AlbumContaining");
                    });
        });

        modelBuilder.Entity<AlbumCover>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.File).WithMany(p => p.AlbumCovers).HasConstraintName("FK_AlbumCover_FileInformation");

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.AlbumCover)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AlbumCover_Album");
        });

        modelBuilder.Entity<Artist>(entity =>
        {
            entity.HasMany(d => d.Bands).WithMany(p => p.Members)
                .UsingEntity<Dictionary<string, object>>(
                    "BandFormation",
                    r => r.HasOne<Artist>().WithMany()
                        .HasForeignKey("Band")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BandFormation_Artist"),
                    l => l.HasOne<Artist>().WithMany()
                        .HasForeignKey("Member")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BandFormation_Artist1"),
                    j =>
                    {
                        j.HasKey("Band", "Member");
                        j.ToTable("BandFormation");
                    });

            entity.HasMany(d => d.Members).WithMany(p => p.Bands)
                .UsingEntity<Dictionary<string, object>>(
                    "BandFormation",
                    r => r.HasOne<Artist>().WithMany()
                        .HasForeignKey("Member")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BandFormation_Artist1"),
                    l => l.HasOne<Artist>().WithMany()
                        .HasForeignKey("Band")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BandFormation_Artist"),
                    j =>
                    {
                        j.HasKey("Band", "Member");
                        j.ToTable("BandFormation");
                    });
        });

        modelBuilder.Entity<Crew>(entity =>
        {
            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.IdNavigation).WithOne(p => p.Crew)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Crew_Artist");

            entity.HasMany(d => d.Artists).WithMany(p => p.Crews)
                .UsingEntity<Dictionary<string, object>>(
                    "Collaboration",
                    r => r.HasOne<Artist>().WithMany()
                        .HasForeignKey("Artist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Collaboration_Artist"),
                    l => l.HasOne<Crew>().WithMany()
                        .HasForeignKey("Crew")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Collaboration_Crew"),
                    j =>
                    {
                        j.HasKey("Crew", "Artist");
                        j.ToTable("Collaboration");
                    });
        });

        modelBuilder.Entity<Song>(entity =>
        {
            entity.HasOne(d => d.PerformerNavigation).WithMany(p => p.Songs)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Song_Artist");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
