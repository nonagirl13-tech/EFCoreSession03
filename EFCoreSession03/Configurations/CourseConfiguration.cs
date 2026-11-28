using System;
using EFCoreSession03.Models;
using EFCoreSession03.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCoreSession03.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            // Primary Key
            builder.HasKey(c => c.Id);

            // Title
            builder.Property(c => c.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            // Description
            builder.Property(c => c.Description)
                   .HasMaxLength(1000);

            // Price
            builder.Property(c => c.Price)
                   .HasPrecision(10, 2)
                   .IsRequired();

            // Course Level
            builder.Property(c => c.Level)
                   .IsRequired();

            // Published Status
            builder.Property(c => c.IsPublished)
                   .IsRequired();

            // Published Date
            builder.Property(c => c.PublishedDate)
                   .IsRequired(false);

            // Instructor Relationship
            builder.HasOne(c => c.Instructor)
                   .WithMany(i => i.Courses)
                   .HasForeignKey(c => c.InstructorId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Category Relationship
            builder.HasOne(c => c.Category)
                   .WithMany(cat => cat.Courses)
                   .HasForeignKey(c => c.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Seed Courses
            builder.HasData(
                new Course
                {
                    Id = 1,
                    Title = "C# Fundamentals",
                    Description = "Learn C# programming basics",
                    Price = 500,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = new DateTime(2024, 1, 10),
                    InstructorId = 1,
                    CategoryId = 2
                },
                new Course
                {
                    Id = 2,
                    Title = "ASP.NET Core Web API",
                    Description = "Build Web APIs using ASP.NET Core",
                    Price = 900,
                    Level = CourseLevel.Advanced,
                    IsPublished = true,
                    PublishedDate = new DateTime(2024, 3, 15),
                    InstructorId = 1,
                    CategoryId = 4
                },
                new Course
                {
                    Id = 3,
                    Title = "HTML and CSS",
                    Description = "Learn web page structure and styling",
                    Price = 400,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = new DateTime(2024, 2, 1),
                    InstructorId = 2,
                    CategoryId = 3
                },
                new Course
                {
                    Id = 4,
                    Title = "JavaScript Advanced",
                    Description = "Advanced JavaScript concepts",
                    Price = 750,
                    Level = CourseLevel.Advanced,
                    IsPublished = true,
                    PublishedDate = new DateTime(2024, 4, 20),
                    InstructorId = 2,
                    CategoryId = 5
                },
                new Course
                {
                    Id = 5,
                    Title = "Database Fundamentals",
                    Description = "Introduction to databases and SQL",
                    Price = 600,
                    Level = CourseLevel.Intermediate,
                    IsPublished = false,
                    PublishedDate = null,
                    InstructorId = 3,
                    CategoryId = 2
                },
                new Course
                {
                    Id = 6,
                    Title = "Software Engineering Basics",
                    Description = "Introduction to software engineering",
                    Price = 550,
                    Level = CourseLevel.Intermediate,
                    IsPublished = false,
                    PublishedDate = null,
                    InstructorId = 3,
                    CategoryId = 1
                }
            );
        }
    }
}


