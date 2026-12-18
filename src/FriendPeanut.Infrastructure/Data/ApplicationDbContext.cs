using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FriendPeanut.Domain.Entities;

namespace FriendPeanut.Infrastructure.Data
{
    public interface IApplicationDbContext {
        IQueryable<StockDocument> StockDocuments { get; }
        IQueryable<StockLedgerEntry> StockLedgerEntries { get; }
        IQueryable<RunDefinition> RunDefinitions { get; }
        IQueryable<AgriStage> AgriStages { get; }
        void Add<T>(T entity) where T : class;
        Task<int> SaveChangesAsync(CancellationToken ct);
        DatabaseFacade Database { get; }
    }

    public class DatabaseFacade
    {
        public Task<Transaction> BeginTransactionAsync(CancellationToken ct) => Task.FromResult(new Transaction());
    }

    public class Transaction
    {
        public Task CommitAsync(CancellationToken ct) => Task.CompletedTask;
        public Task RollbackAsync(CancellationToken ct) => Task.CompletedTask;
    }

    public class ApplicationDbContext : DbContext, IApplicationDbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
        
        public DbSet<StockDocument> StockDocuments { get; set; }
        public DbSet<StockLedgerEntry> StockLedgerEntries { get; set; }
        public DbSet<RunDefinition> RunDefinitions { get; set; }
        public DbSet<AgriStage> AgriStages { get; set; }
        public DbSet<Factory> Factories { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Item> Items { get; set; }

        IQueryable<StockDocument> IApplicationDbContext.StockDocuments => StockDocuments;
        IQueryable<StockLedgerEntry> IApplicationDbContext.StockLedgerEntries => StockLedgerEntries;
        IQueryable<RunDefinition> IApplicationDbContext.RunDefinitions => RunDefinitions;
        IQueryable<AgriStage> IApplicationDbContext.AgriStages => AgriStages;

        public new void Add<T>(T entity) where T : class => base.Add(entity);
    }
}
