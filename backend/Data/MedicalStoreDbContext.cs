using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data
{
    public class MedicalStoreDbContext : DbContext
    {
        public MedicalStoreDbContext(DbContextOptions<MedicalStoreDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillItem> BillItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Additional configurations if needed.
            // Setup CASCADE delete for BillItems when a Bill is deleted.
            modelBuilder.Entity<BillItem>()
                .HasOne<Bill>()
                .WithMany(b => b.BillItems)
                .HasForeignKey(bi => bi.BillId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BillItem>()
                .HasOne(bi => bi.Medicine)
                .WithMany()
                .HasForeignKey(bi => bi.MedicineId);

            // Seed default admin user: admin / 1234
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = "1234",
                    Role = "Admin",
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 2,
                    Username = "employee",
                    Password = "1234",
                    Role = "Employee",
                    CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}
