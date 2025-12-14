using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Matthias_Pruefungsuebung_5.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Handtaschen> Handtaschens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Handtaschen;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Handtaschen>(entity =>
        {
            entity.HasKey(e => e.HandtaschenId).HasName("PK__Handtasc__7F8A428FD5E7BEF4");

            entity.ToTable("Handtaschen");

            entity.Property(e => e.HandtaschenId).HasColumnName("HandtaschenID");
            entity.Property(e => e.Farbe).HasMaxLength(30);
            entity.Property(e => e.Marke).HasMaxLength(50);
            entity.Property(e => e.Material).HasMaxLength(30);
            entity.Property(e => e.Modell).HasMaxLength(50);
            entity.Property(e => e.Preis).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
