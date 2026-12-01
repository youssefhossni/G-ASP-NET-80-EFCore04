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
    public class CustomerAccountConfiguration : IEntityTypeConfiguration<CustomerAccount>
    {
        public void Configure(EntityTypeBuilder<CustomerAccount> builder)
        {
            builder.HasKey(ca => new {ca.AccountNumber,ca.CustomerId});

            builder.HasOne(ca=>ca.Customer)
                   .WithMany(c=>c.CustomerAccounts)
                   .HasForeignKey(ca=>ca.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ca=>ca.Account)
                .WithMany(a=>a.CustomerAccounts)
                .HasForeignKey(ca=>ca.AccountNumber)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
