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
       
        
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
