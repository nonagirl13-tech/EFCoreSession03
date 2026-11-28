
using EFCoreSession03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCoreSession03.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // Primary Key
            builder.HasKey(c => c.Id);

            // Name
            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            // Description
            builder.Property(c => c.Description)
                   .HasMaxLength(500);

            // Self-Referencing Relationship
            builder.HasOne(c => c.ParentCategory)
                   .WithMany(c => c.SubCategories)
                   .HasForeignKey(c => c.ParentCategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // One Category has many Courses
            builder.HasMany(c => c.Courses)
                   .WithOne(c => c.Category)
                   .HasForeignKey(c => c.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Seed Categories
            builder.HasData(
                new Category
                {
                    Id = 1,
                    Name = "Programming",
                    Description = "Programming courses",
                    ParentCategoryId = null
                },
                new Category
                {
                    Id = 2,
                    Name = "Backend",
                    Description = "Backend development",
                    ParentCategoryId = 1
                },
                new Category
                {
                    Id = 3,
                    Name = "Frontend",
                    Description = "Frontend development",
                    ParentCategoryId = 1
                },
                new Category
                {
                    Id = 4,
                    Name = "ASP.NET Core",
                    Description = "ASP.NET Core courses",
                    ParentCategoryId = 2
                },
                new Category
                {
                    Id = 5,
                    Name = "JavaScript",
                    Description = "JavaScript courses",
                    ParentCategoryId = 3
                }
            );
        }
    }
}


