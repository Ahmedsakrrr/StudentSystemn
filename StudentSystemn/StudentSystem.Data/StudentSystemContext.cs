using Microsoft.EntityFrameworkCore;
using StudentSystem1.StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystemn.StudentSystem.Data
{
    internal class StudentSystemnContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Integrated Security=True;initial Catalog = StudentSystem;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }
        #region modelBuilder
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>(entity =>
            {
                entity.HasKey(e => new { e.StudentId, e.CourseId });
                entity.HasOne(e => e.Student)
                    .WithMany(s => s.StudentCourses)
                    .HasForeignKey(e => e.StudentId);
                entity.HasOne(e => e.Course)
                    .WithMany(c => c.StudentCourses)
                    .HasForeignKey(e => e.CourseId);
            });
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(e=>e.StudentId);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(true);
                entity.Property(e => e.PhoneNumber)
                .HasMaxLength(10)
                .IsUnicode(false);
            });
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(80)
                    .IsUnicode(true);
                entity.Property(e => e.Description)
                      .IsUnicode(true);
             });
            modelBuilder.Entity<Resource>(entity =>
                {
                    entity.HasKey(e => e.ResourceId);
                    entity.Property(e => e.Name)
                        .IsRequired()
                        .HasMaxLength(50)
                        .IsUnicode(true);
                    entity.Property(e => e.Url)
                        .IsRequired()
                        .IsUnicode(false);
                    entity.HasOne(e => e.Course)
                    .WithMany(c => c.Resources)
                    .HasForeignKey(c=>c.courseId);


                });

                modelBuilder.Entity<Homework>(entity =>
                    {
                        entity.HasKey(e => e.HomeworkId);
                        entity.Property(e => e.Content)
                            .IsRequired()
                            .IsUnicode(false);
                        entity.HasOne(e => e.Student)
                              .WithMany(s => s.Homeworks)
                              .HasForeignKey(e => e.StudentId);
                        entity.HasOne(e => e.Course)
                              .WithMany(c => c.Homeworks)
                              .HasForeignKey(e => e.CourseId);

                    });

        }
        #endregion
    }
}