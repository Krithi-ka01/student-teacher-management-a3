using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using StudentTeacher.Api.Models;

namespace StudentTeacher.Api.Data;

public partial class StudentTeacherA3Context : DbContext
{
    public StudentTeacherA3Context(DbContextOptions<StudentTeacherA3Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasIndex(e => e.CreatedByTeacherId, "IX_Students_CreatedByTeacherId");

            entity.HasIndex(e => e.Email, "UQ_Students_Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.Name).HasMaxLength(120);

            entity.HasOne(d => d.CreatedByTeacher).WithMany(p => p.Students)
                .HasForeignKey(d => d.CreatedByTeacherId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Students_Users_CreatedByTeacher");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Users_Email").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.Name).HasMaxLength(120);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.Role).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
