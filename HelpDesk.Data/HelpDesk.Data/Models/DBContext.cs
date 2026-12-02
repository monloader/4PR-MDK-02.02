using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Data.Models;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<TicketPriority> TicketPriorities { get; set; }

    public virtual DbSet<TicketStatus> TicketStatuses { get; set; }

    public virtual DbSet<TicketStatusHistory> TicketStatusHistories { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=final0202MDK;Username=postgres;Password=postgres;SSL Mode=Disable");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("comments_pkey");

            entity.ToTable("comments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Author).HasColumnName("author");
            entity.Property(e => e.Comment1)
                .HasColumnType("character varying")
                .HasColumnName("comment");
            entity.Property(e => e.DateCreate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("date_create");
            entity.Property(e => e.Ticket).HasColumnName("ticket");

            entity.HasOne(d => d.AuthorNavigation).WithMany(p => p.Comments)
                .HasForeignKey(d => d.Author)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("comments_author_fkey");

            entity.HasOne(d => d.TicketNavigation).WithMany(p => p.Comments)
                .HasForeignKey(d => d.Ticket)
                .HasConstraintName("comments_ticket_fkey");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("departments_pkey");

            entity.ToTable("departments");

            entity.HasIndex(e => e.Name, "departments_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("employees_pkey");

            entity.ToTable("employees");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.Fio)
                .HasMaxLength(150)
                .HasColumnName("fio");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Role).HasColumnName("role");

            entity.HasOne(d => d.DepartmentNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.Department)
                .HasConstraintName("employees_department_fkey");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.Role)
                .HasConstraintName("employees_role_fkey");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("equipment_pkey");

            entity.ToTable("equipment");

            entity.HasIndex(e => e.InventoryNumber, "equipment_inventory_number_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Department).HasColumnName("department");
            entity.Property(e => e.InventoryNumber)
                .HasMaxLength(50)
                .HasColumnName("inventory_number");
            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false)
                .HasColumnName("is_deleted");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");

            entity.HasOne(d => d.DepartmentNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.Department)
                .HasConstraintName("equipment_department_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Name, "roles_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tickets_pkey");

            entity.ToTable("tickets");

            entity.HasIndex(e => e.CreatedAt, "idx_tickets_created_at");

            entity.HasIndex(e => e.Performer, "idx_tickets_performer");

            entity.HasIndex(e => e.Priority, "idx_tickets_priority");

            entity.HasIndex(e => e.Status, "idx_tickets_status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Author).HasColumnName("author");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasColumnType("character varying")
                .HasColumnName("description");
            entity.Property(e => e.Equipment).HasColumnName("equipment");
            entity.Property(e => e.Performer).HasColumnName("performer");
            entity.Property(e => e.Priority).HasColumnName("priority");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");

            entity.HasOne(d => d.AuthorNavigation).WithMany(p => p.TicketAuthorNavigations)
                .HasForeignKey(d => d.Author)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tickets_author_fkey");

            entity.HasOne(d => d.EquipmentNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.Equipment)
                .HasConstraintName("tickets_equipment_fkey");

            entity.HasOne(d => d.PerformerNavigation).WithMany(p => p.TicketPerformerNavigations)
                .HasForeignKey(d => d.Performer)
                .HasConstraintName("tickets_performer_fkey");

            entity.HasOne(d => d.PriorityNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.Priority)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tickets_priority_fkey");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.Status)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tickets_status_fkey");
        });

        modelBuilder.Entity<TicketPriority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ticket_priorities_pkey");

            entity.ToTable("ticket_priorities");

            entity.HasIndex(e => e.Name, "ticket_priorities_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
        });

        modelBuilder.Entity<TicketStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ticket_statuses_pkey");

            entity.ToTable("ticket_statuses");

            entity.HasIndex(e => e.Name, "ticket_statuses_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasColumnType("character varying")
                .HasColumnName("name");
        });

        modelBuilder.Entity<TicketStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("ticket_status_history_pkey");

            entity.ToTable("ticket_status_history");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AuthorChange).HasColumnName("author_change");
            entity.Property(e => e.DateChanged)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("date_changed");
            entity.Property(e => e.FirstStatus).HasColumnName("first_status");
            entity.Property(e => e.LastStatus).HasColumnName("last_status");
            entity.Property(e => e.Ticket).HasColumnName("ticket");

            entity.HasOne(d => d.AuthorChangeNavigation).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.AuthorChange)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ticket_status_history_author_change_fkey");

            entity.HasOne(d => d.FirstStatusNavigation).WithMany(p => p.TicketStatusHistoryFirstStatusNavigations)
                .HasForeignKey(d => d.FirstStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ticket_status_history_first_status_fkey");

            entity.HasOne(d => d.LastStatusNavigation).WithMany(p => p.TicketStatusHistoryLastStatusNavigations)
                .HasForeignKey(d => d.LastStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ticket_status_history_last_status_fkey");

            entity.HasOne(d => d.TicketNavigation).WithMany(p => p.TicketStatusHistories)
                .HasForeignKey(d => d.Ticket)
                .HasConstraintName("ticket_status_history_ticket_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
