using ByteforceWebApiTask.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }


        public DbSet<Employee> Employees { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(b =>
            {
                b.HasKey(e => e.EmployeeId);

                b.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);

                b.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(50);

                b.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(100);

                b.HasIndex(e => e.Email)
    .               IsUnique();

                b.HasIndex(e => e.Email).IsUnique();

                b.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                b.Property(e => e.CreatedDate)
                    .HasDefaultValueSql("GETDATE()");
            });

            base.OnModelCreating(modelBuilder);
        }

    }
}