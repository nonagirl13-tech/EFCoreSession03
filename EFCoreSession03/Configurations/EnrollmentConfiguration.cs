using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFCoreSession03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace EFCoreSession03.Configurations
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            // Composite Primary Key
            builder.HasKey(e => new { e.StudentId, e.CourseId });

            // Enrollment Date
            builder.Property(e => e.EnrollmentDate)
                   .IsRequired();

            // Progress Percentage
            builder.Property(e => e.ProgressPercentage)
                   .HasPrecision(5, 2)
                   .IsRequired();

            // Enrollment Status
            builder.Property(e => e.Status)
                   .IsRequired();

            // Final Grade
            builder.Property(e => e.FinalGrade)
                   .HasPrecision(5, 2)
                   .IsRequired(false);

            // Student Relationship
            builder.HasOne(e => e.Student)
                   .WithMany(s => s.Enrollments)
                   .HasForeignKey(e => e.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Course Relationship
            builder.HasOne(e => e.Course)
                   .WithMany(c => c.Enrollments)
                   .HasForeignKey(e => e.CourseId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

