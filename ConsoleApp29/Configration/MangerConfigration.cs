using ConsoleApp29.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp29.Configration
{
    public class MangerConfigration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Manager> builder)
        {

            builder.HasKey(m => m.Id);
            builder.Property(m => m.FullName)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(m => m.Email)
                .HasMaxLength(100)
                .IsRequired();
            builder.Property(m => m.PhoneNumber)
                .HasMaxLength(20)
                .IsRequired();


            builder.HasOne(m => m.Branch)
                .WithOne(b => b.Manager)
                .HasForeignKey<Manager>(m => m.BranchCode)
                .OnDelete(DeleteBehavior.Restrict);



            builder.HasData(
    new Manager
    {
        Id = 1,
        FullName = "Khaled Mahmoud",
        Email = "khaled.mahmoud@nationalbank.com",
        PhoneNumber = "01012345678",
        HireDate = new DateTime(2018, 3, 1),
        BranchCode = "CAI-01"
    },
    new Manager
    {
        Id = 2,
        FullName = "Sara Hassan",
        Email = "sara.hassan@nationalbank.com",
        PhoneNumber = "01123456789",
        HireDate = new DateTime(2020, 7, 15),
        BranchCode = "ALX-01"
    },
    new Manager
    {
        Id = 3,
        FullName = "Omar Fathy",
        Email = "omar.fathy@nationalbank.com",
        PhoneNumber = "01234567890",
        HireDate = new DateTime(2022, 1, 10),
        BranchCode = "GIZ-01"
    }
);

        }
    }
}
