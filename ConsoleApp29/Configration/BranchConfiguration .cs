using ConsoleApp29.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp29.Configration
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasKey(b => b.Code);
            builder.Property(b => b.Code).HasMaxLength(20);
            builder.Property(b => b.Name).HasMaxLength(100).IsRequired();
            builder.Property(b => b.Address).HasMaxLength(250).IsRequired();
            builder.Property(b => b.PhoneNumber).HasMaxLength(20).IsRequired();


            builder.HasData(new Branch[]

            {
                new Branch(){   Code = "CAI-01", Name = "Cairo Main Branch",Address = "10 Tahrir Square, Cairo", PhoneNumber = "0225780001" },
                 new Branch(){   Code = "ALX-01", Name = "Alexandria Branch",Address = "25 Corniche Road, Alexandria", PhoneNumber = "0345780002" },
                  new Branch(){   Code = "GIZ-01", Name = "Giza Branch",Address = "5 Pyramids Street, Giza", PhoneNumber = "0235780003" }  });
        }
        
    }
}
