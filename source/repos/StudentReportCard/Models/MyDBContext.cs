using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace StudentReportCard.Models
{
    public partial class MyDBContext : DbContext
    {
        public MyDBContext()
        {
        }

        public MyDBContext(DbContextOptions<MyDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Employee> Employees { get; set; } = null!;
        public virtual DbSet<GradesList> GradesLists { get; set; } = null!;
        public virtual DbSet<StudentsList> StudentsLists { get; set; } = null!;
        public virtual DbSet<SubjectsList> SubjectsLists { get; set; } = null!;
        public virtual DbSet<TaskItem> TaskItems { get; set; } = null!;
        public virtual DbSet<User> Users { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.ToTable("Employee");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Address)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("phone");

                entity.Property(e => e.Salary)
                    .HasColumnType("decimal(10, 2)")
                    .HasColumnName("salary");
            });

            modelBuilder.Entity<GradesList>(entity =>
            {
                entity.ToTable("GradesList");

                entity.HasOne(d => d.Student)
                    .WithMany(p => p.GradesLists)
                    .HasForeignKey(d => d.StudentId)
                    .HasConstraintName("FK__GradesLis__Stude__5EBF139D");

                entity.HasOne(d => d.Subject)
                    .WithMany(p => p.GradesLists)
                    .HasForeignKey(d => d.SubjectId)
                    .HasConstraintName("FK__GradesLis__Subje__5FB337D6");
            });

            modelBuilder.Entity<StudentsList>(entity =>
            {
                entity.ToTable("StudentsList");

                entity.Property(e => e.GradeLevel).HasMaxLength(20);

                entity.Property(e => e.Name).HasMaxLength(100);
            });

            modelBuilder.Entity<SubjectsList>(entity =>
            {
                entity.ToTable("SubjectsList");

                entity.Property(e => e.Name).HasMaxLength(100);
            });

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.ToTable("TaskItem");

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.DueDate).HasColumnType("datetime");

                entity.Property(e => e.Priority)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('Medium')");

                entity.Property(e => e.Status)
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('Pending')");

                entity.Property(e => e.Title).HasMaxLength(200);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TaskItems)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Tasks_Users");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Email, "UQ__Users__A9D105344A502F9B")
                    .IsUnique();

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Email).HasMaxLength(150);

                entity.Property(e => e.Name).HasMaxLength(100);

                entity.Property(e => e.PasswordHash).HasMaxLength(255);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
