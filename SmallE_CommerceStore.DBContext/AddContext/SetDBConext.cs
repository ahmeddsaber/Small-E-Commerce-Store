using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace SmallE_CommerceStore.DBContext.AddContext
{
    public class SetDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=itiSmallEcommerceStore;Integrated Security=True;TrustServerCertificate=True;MultipleActiveResultSets=True");
            base.OnConfiguring(optionsBuilder);
        }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);


        }

    }
}
