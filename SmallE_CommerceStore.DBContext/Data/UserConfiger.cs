using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmallE_CommerceStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmallE_CommerceStore.DBContext.Data
{
    public class ConfiguringUser : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).HasMaxLength(70).IsRequired();
            builder.Property(e => e.password).HasMaxLength(30).IsRequired();
            builder.Property(e => e.Email).HasMaxLength(30).IsRequired();
            builder.HasIndex(e => e.Email).IsUnique();

            builder.HasMany(e => e.Orders).WithOne(e => e.User).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
