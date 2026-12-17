using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FriendPeanut.Application.Common;
using FriendPeanut.Domain.Common;
using FriendPeanut.Domain.Identity;
using FriendPeanut.Domain.MasterData;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Domain.Agriculture;
using FriendPeanut.Domain.Production;
using FriendPeanut.Domain.PurchasesAndSales;
using FriendPeanut.Domain.Finance;

namespace FriendPeanut.Infrastructure;

public class FriendPeanutDbContext : DbContext, IApplicationDbContext
{
    public FriendPeanutDbContext(DbContextOptions<FriendPeanutDbContext> options) : base(options) { }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<AuthSession> AuthSessions => Set<AuthSession>();

    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<ItemCategory> ItemCategories => Set<ItemCategory>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<Lot> Lots => Set<Lot>();

    public DbSet<StockDocument> StockDocuments => Set<StockDocument>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockCount> StockCounts => Set<StockCount>();

    public DbSet<AgriSeason> AgriSeasons => Set<AgriSeason>();
    public DbSet<AgriWorkUnit> AgriWorkUnits => Set<AgriWorkUnit>();
    public DbSet<AgriStage> AgriStages => Set<AgriStage>();
    public DbSet<HarvestReceipt> HarvestReceipts => Set<HarvestReceipt>();
    public DbSet<AgriculturalCost> AgriculturalCosts => Set<AgriculturalCost>();
    public DbSet<AgriculturalSeason> AgriculturalSeasons => Set<AgriculturalSeason>();

    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<PurchaseDocument> PurchaseDocuments => Set<PurchaseDocument>();
    public DbSet<SalesDocument> SalesDocuments => Set<SalesDocument>();
    public DbSet<CashBankAccount> CashBankAccounts => Set<CashBankAccount>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("friend_peanut");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FriendPeanutDbContext).Assembly);
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Modified)
            {
                var currentVersion = entry.Property(nameof(Entity.Version)).CurrentValue;
                long versionValue = currentVersion != null ? Convert.ToInt64(currentVersion) : 0;
                entry.Property(nameof(Entity.Version)).CurrentValue = versionValue + 1;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }
}


