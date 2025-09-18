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

    public class ConfiguringCatogery : IEntityTypeConfiguration<Catogery>
    {
        public void Configure(EntityTypeBuilder<Catogery> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(70);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(300);

            builder.HasMany(e => e.Products).WithOne(e => e.catogery).HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);


            
            }

       
    } }

