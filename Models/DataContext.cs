using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace NetCoreAPI.Models;

public partial class DataContext : DbContext
{
    public DataContext()
    {
    }

    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<TicketBccEmail> TicketBccEmails { get; set; }

    public virtual DbSet<TicketCcEmail> TicketCcEmails { get; set; }

    public virtual DbSet<TicketCustomField> TicketCustomFields { get; set; }

    public virtual DbSet<TicketReplyCcEmail> TicketReplyCcEmails { get; set; }

    public virtual DbSet<TicketTag> TicketTags { get; set; }

    public virtual DbSet<TicketToEmail> TicketToEmails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
        var configuration = builder.Build();
        optionsBuilder.UseSqlServer(configuration["ConnectionStrings:DefaultConnection"]);

    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("PK__tickets__3333C670E8104EF9");
        });

        modelBuilder.Entity<TicketBccEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_b__3213E83F77471B1A");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketBccEmails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ticket_bc__ticke__3C69FB99");
        });

        modelBuilder.Entity<TicketCcEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_c__3213E83F4C3A0BF5");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketCcEmails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ticket_cc__ticke__398D8EEE");
        });

        modelBuilder.Entity<TicketCustomField>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_c__3213E83F44A19814");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketCustomFields)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ticket_cu__ticke__47DBAE45");
        });

        modelBuilder.Entity<TicketReplyCcEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_r__3213E83FB9F357FF");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketReplyCcEmails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ticket_re__ticke__4222D4EF");
        });

        modelBuilder.Entity<TicketTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_t__3213E83FDD70B85B");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketTags)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ticket_ta__ticke__44FF419A");
        });

        modelBuilder.Entity<TicketToEmail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_t__3213E83FBA0E9931");

            entity.HasOne(d => d.Ticket).WithMany(p => p.TicketToEmails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ticket_to__ticke__3F466844");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
