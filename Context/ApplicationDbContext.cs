using fiado_sys_back.Entities;
using Microsoft.EntityFrameworkCore;

namespace fiado_sys_back.Context
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Debt> Debts { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Debt>().HasOne(d => d.Client).WithMany(c => c.Debts).HasForeignKey(d => d.clientId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>().HasOne(p => p.Client).WithMany(c => c.Payments).HasForeignKey(p => p.clientId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
