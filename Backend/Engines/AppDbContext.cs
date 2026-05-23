using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace BimasaktiRepository.Backend.Engines
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Document> Documents { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Enum conversions to strings for cleaner SQLite storage
            modelBuilder.Entity<User>()
                .Property(u => u.role)
                .HasConversion<string>();

            modelBuilder.Entity<Document>()
                .Property(d => d.Status)
                .HasConversion<string>();

            // Configure relationships and restrict cascade deletes
            modelBuilder.Entity<Document>()
                .HasOne(d => d.SubmittedBy)
                .WithMany()
                .HasForeignKey(d => d.SubmittedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Document>()
                .HasOne(d => d.ApprovedBy)
                .WithMany()
                .HasForeignKey(d => d.ApprovedById)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed default SAKTI corporate users for testing
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    user_id = "customer",
                    user_nm = "Client Customer Manager",
                    user_pass = BCrypt.Net.BCrypt.HashPassword("password"),
                    co_id = "CO_CUST",
                    co_nm = "Customer Corporation Ltd",
                    email1 = "customer@sakti.com",
                    email2 = "backup-customer@sakti.com",
                    phone1 = "+62-811-1111-111",
                    phone2 = "+62-811-1111-222",
                    job_id = "JB_BUYER",
                    job_nm = "Procurement Specialist",
                    dept_id = "DP_PROC",
                    dept_nm = "Global Procurement",
                    role = UserRole.Customer,
                    status = "Active"
                },
                new User
                {
                    user_id = "staff",
                    user_nm = "Operations Clerk Staff",
                    user_pass = BCrypt.Net.BCrypt.HashPassword("password"),
                    co_id = "CO_HQ",
                    co_nm = "Bimasakti Headquarters",
                    email1 = "staff@sakti.com",
                    email2 = "backup-staff@sakti.com",
                    phone1 = "+62-822-2222-222",
                    phone2 = null,
                    job_id = "JB_CLERK",
                    job_nm = "Data Administration Officer",
                    dept_id = "DP_ADMIN",
                    dept_nm = "Administration & Operations",
                    role = UserRole.Staff,
                    status = "Active"
                },
                new User
                {
                    user_id = "superior",
                    user_nm = "Executive Approver Director",
                    user_pass = BCrypt.Net.BCrypt.HashPassword("password"),
                    co_id = "CO_HQ",
                    co_nm = "Bimasakti Headquarters",
                    email1 = "superior@sakti.com",
                    email2 = null,
                    phone1 = "+62-833-3333-333",
                    phone2 = null,
                    job_id = "JB_EXEC",
                    job_nm = "VP of Executive Approvals",
                    dept_id = "DP_BOARD",
                    dept_nm = "Executive Oversight Board",
                    role = UserRole.Superior,
                    status = "Active"
                }
            );
        }
    }
}
