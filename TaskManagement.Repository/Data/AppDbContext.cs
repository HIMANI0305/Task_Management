using Microsoft.EntityFrameworkCore;
using TaskManagement.Models.Entities;

namespace TaskManagement.Repository.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Employee configuration
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpID);
            entity.Property(e => e.Email).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Password).IsRequired();
            entity.Property(e => e.Role).HasDefaultValue("Employee");
        });

        // Project configuration
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.ProjectID);
            entity.Property(p => p.ProjectName).IsRequired();
        });

        // Task configuration
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(t => t.TaskID);
            entity.Property(t => t.Status).HasDefaultValue("Pending");
            entity.Property(t => t.EstimatedDays).IsRequired();
            
            entity.HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectID)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(t => t.Employee)
                .WithMany(e => e.Tasks)
                .HasForeignKey(t => t.EmpID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed admin user
        modelBuilder.Entity<Employee>().HasData(
            new Employee
            {
                EmpID = 1,
                Name = "Admin",
                Email = "admin@example.com",
                Password = "admin123",
                Role = "Admin",
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
