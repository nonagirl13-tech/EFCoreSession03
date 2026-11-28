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
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            // Primary Key
            builder.HasKey(s => s.Id);

            // Full Name
            builder.Property(s => s.FullName)
                   .IsRequired()
                   .HasMaxLength(100);

            // Email
            builder.Property(s => s.Email)
                   .IsRequired()
                   .HasMaxLength(150);

            // Date Of Birth
            builder.Property(s => s.DateOfBirth)
                   .IsRequired();
        }
    }
}

