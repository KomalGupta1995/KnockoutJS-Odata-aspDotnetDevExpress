using Microsoft.EntityFrameworkCore;
using Odata_Implementation.Model;

namespace Odata_Implementation.Context
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {
        }

      public DbSet<Customer> Customer { get; set; }
      public DbSet<Department> Department { get; set; }
      public DbSet<CustomerDepartmentView> CustomerDepartmentViews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CustomerDepartmentView>()
                .HasNoKey()
                .ToView("vwCustomerDepartment");
        }
    }
}
