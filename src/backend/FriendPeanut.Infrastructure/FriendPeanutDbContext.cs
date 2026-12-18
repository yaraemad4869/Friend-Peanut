using FriendPeanut.Domain.Reports;
using FriendPeanut.Application.Interfaces;
using FriendPeanut.Domain.Support;
using FriendPeanut.Domain.Common.ValueObjects;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FriendPeanut.Application.Common;
using FriendPeanut.Domain.Common;
using FriendPeanut.Domain.Identity;
using FriendPeanut.Domain.MasterData;
using FriendPeanut.Domain.Shared;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Domain.Agriculture;
using FriendPeanut.Domain.Production;
using FriendPeanut.Domain.PurchasesAndSales;
using FriendPeanut.Domain.Finance;


using FriendPeanut.Application.Common.Transactions;
namespace FriendPeanut.Infrastructure;

public class FriendPeanutDbContext : DbContext, IApplicationDbContext
{
    public FriendPeanutDbContext(DbContextOptions<FriendPeanutDbContext> options) : base(options) { }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<AuthSession> Sessions => Set<AuthSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<ResourceGrant> ResourceGrants => Set<ResourceGrant>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceCertificate> DeviceCertificates => Set<DeviceCertificate>();
    public DbSet<DeviceEnrollment> DeviceEnrollments => Set<DeviceEnrollment>();
    public DbSet<DeviceHeartbeat> DeviceHeartbeats => Set<DeviceHeartbeat>();
    public DbSet<TelemetryStream> TelemetryStreams => Set<TelemetryStream>();
    public DbSet<ClientLogEvent> ClientLogEvents => Set<ClientLogEvent>();
    public DbSet<TelemetryIngestReceipt> TelemetryIngestReceipts => Set<TelemetryIngestReceipt>();
    public DbSet<OperationsJob> OperationsJobs => Set<OperationsJob>();
    public DbSet<OperationsJobStep> OperationsJobSteps => Set<OperationsJobStep>();
    public DbSet<ManagedAsset> ManagedAssets => Set<ManagedAsset>();
    public DbSet<AssetCapability> AssetCapabilities => Set<AssetCapability>();
    public DbSet<BackupRun> BackupRuns => Set<BackupRun>();
    public DbSet<RestoreDrill> RestoreDrills => Set<RestoreDrill>();
    public DbSet<NetworkChangePlan> NetworkChangePlans => Set<NetworkChangePlan>();
    public DbSet<ReleaseManifest> ReleaseManifests => Set<ReleaseManifest>();
    public DbSet<ReleaseJob> ReleaseJobs => Set<ReleaseJob>();
    public DbSet<DiagnosticBundleJob> DiagnosticBundleJobs => Set<DiagnosticBundleJob>();
    public DbSet<UsedOperationNonce> UsedOperationNonces => Set<UsedOperationNonce>();
    public DbSet<ImportBatch> ImportBatches => Set<ImportBatch>();
    public DbSet<ImportMappingRow> ImportMappingRows => Set<ImportMappingRow>();
    public DbSet<ImportError> ImportErrors => Set<ImportError>();
    public DbSet<ReconciliationReport> ReconciliationReports => Set<ReconciliationReport>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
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
        modelBuilder.Ignore<Money>();
        base.OnModelCreating(modelBuilder);
            // IdempotencyRecord Configuration (INV-08)
            modelBuilder.Entity<IdempotencyRecord>(entity =>
            {
                entity.ToTable("idempotency_records");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.IdempotencyKey).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Endpoint).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ResponsePayload).IsRequired();
                entity.HasIndex(e => e.IdempotencyKey).IsUnique();
                entity.HasIndex(e => e.ExpiresAtUtc);
            });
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
        public DbSet<Factory> Factories { get; set; } = null!;
        public DbSet<RunDefinition> RunDefinitions { get; set; } = null!;
        public DbSet<StockDocumentLine> StockDocumentLines { get; set; } = null!;
        public DbSet<Bayft> Bayfts { get; set; } = null!;
        public DbSet<Vehicle> Vehicles { get; set; } = null!;
        public DbSet<Trip> Trips { get; set; } = null!;
        public DbSet<EquipmentUsage> EquipmentUsages { get; set; } = null!;
        public DbSet<ItemAlias> ItemAliases { get; set; } = null!;
        public DbSet<Party> Parties { get; set; } = null!;
        public DbSet<UnitConversionRule> UnitConversionRules { get; set; } = null!;
        public DbSet<AttachmentMetadata> AttachmentMetadata { get; set; } = null!;
        public DbSet<StockLedgerEntry> StockLedgerEntries { get; set; } = null!;
        public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; } = null!;
}













