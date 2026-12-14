using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Domain_Models;

public partial class RealEstateContext : DbContext
{
    public RealEstateContext()
    {
    }

    public RealEstateContext(DbContextOptions<RealEstateContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Choise> Choises { get; set; }

    public virtual DbSet<Owner> Owners { get; set; }

    public virtual DbSet<Property> Properties { get; set; }

    public virtual DbSet<ShowingRequest> ShowingRequests { get; set; }

    public virtual DbSet<MaintenanceTicket> MaintenanceTickets { get; set; }

    public virtual DbSet<LeaseAgreement> LeaseAgreements { get; set; }

    public virtual DbSet<PaymentRecord> PaymentRecords { get; set; }

    public virtual DbSet<Type> Types { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=royalyork.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Choise>(entity =>
        {
            entity.ToTable("Choise");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Choise1)
                .HasMaxLength(50)
                .HasColumnName("choise");
        });

        modelBuilder.Entity<Owner>(entity =>
        {
            entity.ToTable("Owner");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Contact)
                .HasMaxLength(50)
                .HasColumnName("contact");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("firstName");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("lastName");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
        });

        modelBuilder.Entity<Property>(entity =>
        {
            entity.ToTable("Property");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Baths).HasColumnName("baths");
            entity.Property(e => e.ChoiseId).HasColumnName("choise-Id");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.OwnerId).HasColumnName("owner-Id");
            entity.Property(e => e.Price)
                .HasColumnType("money")
                .HasColumnName("price");
            entity.Property(e => e.Rooms).HasColumnName("rooms");
            entity.Property(e => e.Size).HasColumnName("size");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.TypeId).HasColumnName("type-Id");

            entity.HasOne(d => d.Choise).WithMany(p => p.Properties)
                .HasForeignKey(d => d.ChoiseId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Property_Choise");

            entity.HasOne(d => d.Owner).WithMany(p => p.Properties)
                .HasForeignKey(d => d.OwnerId)
                .HasConstraintName("FK_Property_Owner");

            entity.HasOne(d => d.Type).WithMany(p => p.Properties)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Property_Type");
        });

        modelBuilder.Entity<ShowingRequest>(entity =>
        {
            entity.ToTable("ShowingRequest");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PropertyId).HasColumnName("propertyId");
            entity.Property(e => e.VisitorName).HasMaxLength(120).HasColumnName("visitorName");
            entity.Property(e => e.VisitorEmail).HasMaxLength(120).HasColumnName("visitorEmail");
            entity.Property(e => e.VisitorPhone).HasMaxLength(50).HasColumnName("visitorPhone");
            entity.Property(e => e.PreferredDate).HasColumnName("preferredDate");
            entity.Property(e => e.PreferredTime).HasMaxLength(50).HasColumnName("preferredTime");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.Status).HasMaxLength(30).HasColumnName("status");
            entity.Property(e => e.RequestedOn).HasColumnName("requestedOn");

            entity.HasOne(d => d.Property).WithMany(p => p.ShowingRequests)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ShowingRequest_Property");
        });

        modelBuilder.Entity<MaintenanceTicket>(entity =>
        {
            entity.ToTable("MaintenanceTicket");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.TicketCode).HasMaxLength(30).HasColumnName("ticketCode");
            entity.Property(e => e.PropertyId).HasColumnName("propertyId");
            entity.Property(e => e.RequesterName).HasMaxLength(120).HasColumnName("requesterName");
            entity.Property(e => e.RequesterEmail).HasMaxLength(120).HasColumnName("requesterEmail");
            entity.Property(e => e.IssueType).HasMaxLength(80).HasColumnName("issueType");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Priority).HasMaxLength(30).HasColumnName("priority");
            entity.Property(e => e.Status).HasMaxLength(30).HasColumnName("status");
            entity.Property(e => e.AssignedTo).HasMaxLength(120).HasColumnName("assignedTo");
            entity.Property(e => e.CreatedOn).HasColumnName("createdOn");
            entity.Property(e => e.UpdatedOn).HasColumnName("updatedOn");

            entity.HasOne(d => d.Property).WithMany(p => p.MaintenanceTickets)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_MaintenanceTicket_Property");
        });

        modelBuilder.Entity<LeaseAgreement>(entity =>
        {
            entity.ToTable("LeaseAgreement");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AgreementCode).HasMaxLength(30).HasColumnName("agreementCode");
            entity.Property(e => e.PropertyId).HasColumnName("propertyId");
            entity.Property(e => e.TenantName).HasMaxLength(120).HasColumnName("tenantName");
            entity.Property(e => e.StartDate).HasColumnName("startDate");
            entity.Property(e => e.EndDate).HasColumnName("endDate");
            entity.Property(e => e.MonthlyRent).HasColumnType("money").HasColumnName("monthlyRent");
            entity.Property(e => e.Status).HasMaxLength(30).HasColumnName("status");
            entity.Property(e => e.CreatedOn).HasColumnName("createdOn");

            entity.HasOne(d => d.Property).WithMany(p => p.LeaseAgreements)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_LeaseAgreement_Property");
        });

        modelBuilder.Entity<PaymentRecord>(entity =>
        {
            entity.ToTable("PaymentRecord");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PropertyId).HasColumnName("propertyId");
            entity.Property(e => e.TenantName).HasMaxLength(120).HasColumnName("tenantName");
            entity.Property(e => e.Amount).HasColumnType("money").HasColumnName("amount");
            entity.Property(e => e.Method).HasMaxLength(60).HasColumnName("method");
            entity.Property(e => e.Status).HasMaxLength(30).HasColumnName("status");
            entity.Property(e => e.DueDate).HasColumnName("dueDate");
            entity.Property(e => e.PaidOn).HasColumnName("paidOn");

            entity.HasOne(d => d.Property).WithMany(p => p.PaymentRecords)
                .HasForeignKey(d => d.PropertyId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_PaymentRecord_Property");
        });

        modelBuilder.Entity<Type>(entity =>
        {
            entity.ToTable("Type");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Type1)
                .HasMaxLength(100)
                .HasColumnName("type");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
