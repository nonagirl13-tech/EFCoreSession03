
using System;
using EFCoreSession03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCoreSession03.Configurations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            // Primary Key
            builder.HasKey(i => i.Id);

            // Full Name
            builder.Property(i => i.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            // Email
            builder.Property(i => i.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            // Bio
            builder.Property(i => i.Bio)
                   .HasMaxLength(500);

            // Joined Date
            builder.Property(i => i.JoinedDate)
                   .IsRequired();

            // One Instructor has many Courses
            builder.HasMany(i => i.Courses)
                   .WithOne(c => c.Instructor)
                   .HasForeignKey(c => c.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Seed Instructors
            builder.HasData(
                new Instructor
                {
                    Id = 1,
                    FullName = "Ahmed Mohamed",
                    Email = "ahmed@example.com",
                    Bio = "Backend Developer",
                    JoinedDate = new DateTime(2020, 1, 10)
                },
                new Instructor
                {
                    Id = 2,
                    FullName = "Mona Ali",
                    Email = "mona@example.com",
                    Bio = "Frontend Developer",
                    JoinedDate = new DateTime(2021, 5, 15)
                },
                new Instructor
                {
                    Id = 3,
                    FullName = "Omar Hassan",
                    Email = "omar@example.com",
                    Bio = "Software Engineering Instructor",
                    JoinedDate = new DateTime(2022, 3, 20)
                }
            );
        }
    }
}




