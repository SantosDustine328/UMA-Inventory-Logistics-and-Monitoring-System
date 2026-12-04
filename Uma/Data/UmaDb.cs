using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace Uma;

public class UmaDb : DbContext
{
    public UmaDb(DbContextOptions<UmaDb> options) : base(options) { }

    public DbSet<Vegetable> Vegetables => Set<Vegetable>();
    public DbSet<Farmer> Farmers => Set<Farmer>();
    public DbSet<Buyer> Buyers => Set<Buyer>();
    public DbSet<Staff> StaffMembers => Set<Staff>();
    public DbSet<StockIn> StockIns => Set<StockIn>();
    public DbSet<StockOut> StockOuts => Set<StockOut>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<Reject> Rejects => Set<Reject>();
    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
    public DbSet<StockOutBatch> StockOutBatches => Set<StockOutBatch>();
   

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>().HasKey(a => a.UserId);
        modelBuilder.Entity<Staff>().HasOne(s => s.Account).WithOne(a => a.Staff).HasForeignKey<UserAccount>(a => a.StaffId);
        modelBuilder.Entity<StockOutBatch>().Property(a => a.QuantityKg).HasPrecision(10, 2);
        modelBuilder.Entity<Delivery>().Property(d => d.EstimatedDistanceKm).HasPrecision(7, 2);

        static string Snake(string s) => Regex.Replace(s, "(?<!^)([A-Z])", "_$1").ToLowerInvariant();

        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(Snake(entity.ClrType.Name));
            foreach (var property in entity.GetProperties())
                property.SetColumnName(Snake(property.Name));
        }
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        // Staff.Role is the job title (Owner, Manager, Cashier...). The access level lives in UserAccount.Role.
        modelBuilder.Entity<Staff>().Property(s => s.Role).HasColumnName("job_title");
    }
}
