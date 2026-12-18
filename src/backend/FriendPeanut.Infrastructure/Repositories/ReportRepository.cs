using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FriendPeanut.Domain.Abstractions;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Domain.Agriculture;
using FriendPeanut.Domain.Reports;
using FriendPeanut.Infrastructure.Persistence;

namespace FriendPeanut.Infrastructure.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly FriendPeanutDbContext _context;

        public ReportRepository(FriendPeanutDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // REP-03: Receipts and Issues Report
        public async Task<IReadOnlyList<ReceiptsIssuesRecord>> GetReceiptsIssuesReportAsync(
            DateOnly fromDate, DateOnly toDate, Guid? itemId, Guid? warehouseId, CancellationToken ct = default)
        {
            var query = _context.Set<StockLedgerEntry>()
                .Where(e => e.OccurredAtUtc >= fromDate.ToDateTime(TimeOnly.MinValue) && 
                           e.OccurredAtUtc <= toDate.ToDateTime(TimeOnly.MaxValue));

            if (itemId.HasValue)
                query = query.Where(e => e.ItemId == itemId.Value);
            if (warehouseId.HasValue)
                query = query.Where(e => e.WarehouseId == warehouseId.Value);

            var entries = await query.ToListAsync(ct);
            
            // ReceiptsIssuesRecord(DateTime, string, string, string, string, string, decimal, decimal, decimal, string)
            return entries.Select(e => new ReceiptsIssuesRecord(
                e.OccurredAtUtc,
                e.StockDocumentId.ToString(),
                e.TransactionType,
                e.ItemCodeSnapshot,
                "LOT",
                e.WarehouseCodeSnapshot,
                e.Quantity,
                e.BalanceAfter,
                e.UnitCost,
                "DEFAULT"
            )).ToList();
        }

        // REP-06: Factory 1 Production Report
        public async Task<IReadOnlyList<Factory1ProductionRecord>> GetFactory1ProductionReportAsync(
            DateOnly fromDate, DateOnly toDate, Guid? factoryId, CancellationToken ct = default)
        {
            var docs = await _context.Set<StockDocument>()
                .Include(d => d.Lines)
                .Where(d => d.DocumentDate >= fromDate && 
                           d.DocumentDate <= toDate &&
                           (d.ReferenceType == "SORTING-INPUT" || d.ReferenceType == "SORTING-OUTPUT"))
                .ToListAsync(ct);

            var result = new List<Factory1ProductionRecord>();
            
            var inputs = docs.Where(d => d.ReferenceType == "SORTING-INPUT").ToList();
            var outputs = docs.Where(d => d.ReferenceType == "SORTING-OUTPUT").ToList();
            
            foreach (var input in inputs)
            {
                var relatedOutput = outputs.FirstOrDefault(o => o.ReferenceId == input.Id);
                var inputQty = input.Lines.Sum(l => l.Quantity);
                var outputQty = relatedOutput?.Lines.Sum(l => l.Quantity) ?? 0;
                var waste = inputQty - outputQty;
                
                result.Add(new Factory1ProductionRecord(
                    input.DocumentDate,
                    input.DocumentNo,
                    "RAW",
                    inputQty,
                    "SORTED",
                    outputQty,
                    waste,
                    inputQty > 0 ? Math.Round((waste / inputQty) * 100, 2) : 0
                ));
            }
            
            return result;
        }

        // REP-12: Work Unit Report
        public async Task<IReadOnlyList<WorkUnitRecord>> GetWorkUnitReportAsync(
            Guid? seasonId, CancellationToken ct = default)
        {
            var query = _context.Set<AgriWorkUnit>().AsQueryable();
            
            if (seasonId.HasValue)
                query = query.Where(w => w.SeasonId == seasonId.Value);

            var workUnits = await query.ToListAsync(ct);
            
            // WorkUnitRecord(string, string, string, int, int, decimal, decimal, decimal, decimal, decimal)
            return workUnits.Select(w => new WorkUnitRecord(
                w.Code,
                w.Code, // استخدام Code بدلاً من Name (غير موجود)
                "Season",
                0,
                0,
                0m,
                0m,
                0m,
                0m,
                0m
            )).ToList();
        }
    }
}
