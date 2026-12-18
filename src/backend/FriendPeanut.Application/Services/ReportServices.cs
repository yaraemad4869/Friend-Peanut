using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.Repositories;
using FriendPeanut.Domain.Reports;

namespace FriendPeanut.Application.Services
{
    // =========================================================================
    // REP-03: Receipts and Issues Report
    // =========================================================================
    public record StockMovementReportRequest(DateTime FromDate, DateTime ToDate, Guid? WarehouseId, Guid? ItemId, string? MovementType);

    public interface IStockMovementReportService
    {
        Task<StockMovementReport> GenerateAsync(StockMovementReportRequest request, CancellationToken ct);
    }

    public class StockMovementReportService : IStockMovementReportService
    {
        private readonly IReportRepository _reportRepo;

        public StockMovementReportService(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        public async Task<StockMovementReport> GenerateAsync(StockMovementReportRequest request, CancellationToken ct)
        {
            var lines = await _reportRepo.GetStockMovementsAsync(
                request.FromDate, request.ToDate, request.WarehouseId, request.ItemId, request.MovementType, ct);

            var totalReceipts = lines.Where(l => l.Type == "Receipt").Sum(l => l.Quantity);
            var totalIssues = lines.Where(l => l.Type == "Issue").Sum(l => l.Quantity);

            return new StockMovementReport(lines, totalReceipts, totalIssues);
        }
    }

    // =========================================================================
    // REP-06: Factory 1 Production Report
    // =========================================================================
    public record FactoryProductionReportRequest(DateTime FromDate, DateTime ToDate, Guid? ProductionOrderId);

    public interface IFactoryProductionReportService
    {
        Task<FactoryProductionReport> GenerateAsync(FactoryProductionReportRequest request, CancellationToken ct);
    }

    public class FactoryProductionReportService : IFactoryProductionReportService
    {
        private readonly IReportRepository _reportRepo;

        public FactoryProductionReportService(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        public async Task<FactoryProductionReport> GenerateAsync(FactoryProductionReportRequest request, CancellationToken ct)
        {
            var lines = await _reportRepo.GetFactoryProductionAsync(request.FromDate, request.ToDate, request.ProductionOrderId, ct);
            return new FactoryProductionReport(
                lines,
                lines.Sum(l => l.InputQty),
                lines.Sum(l => l.OutputQty),
                lines.Sum(l => l.Waste));
        }
    }

    // =========================================================================
    // REP-09: Nesba Report
    // =========================================================================
    public record NesbaReportRequest(DateTime FromDate, DateTime ToDate, Guid? ItemId);

    public interface INesbaReportService
    {
        Task<NesbaReport> GenerateAsync(NesbaReportRequest request, CancellationToken ct);
    }

    public class NesbaReportService : INesbaReportService
    {
        private readonly IReportRepository _reportRepo;

        public NesbaReportService(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        public async Task<NesbaReport> GenerateAsync(NesbaReportRequest request, CancellationToken ct)
        {
            var lines = await _reportRepo.GetNesbaDataAsync(request.FromDate, request.ToDate, request.ItemId, ct);
            var calculatedLines = lines.Select(l => new NesbaReportLine(
                l.ItemCode,
                l.InputQty,
                l.OutputQty,
                l.RecoveredQty,
                l.InputQty > 0 ? Math.Round((l.OutputQty / l.InputQty) * 100, 2) : 0
            ));
            return new NesbaReport(calculatedLines);
        }
    }

    // =========================================================================
    // REP-12: Bayft Report
    // =========================================================================
    public record BayftReportRequest(Guid SeasonId, Guid? BayftId);

    public interface IBayftReportService
    {
        Task<BayftReport> GenerateAsync(BayftReportRequest request, CancellationToken ct);
    }

    public class BayftReportService : IBayftReportService
    {
        private readonly IReportRepository _reportRepo;

        public BayftReportService(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        public async Task<BayftReport> GenerateAsync(BayftReportRequest request, CancellationToken ct)
        {
            var lines = await _reportRepo.GetBayftReportAsync(request.SeasonId, request.BayftId, ct);
            return new BayftReport(lines);
        }
    }

    // =========================================================================
    // REP-15: Party Activity Report
    // =========================================================================
    public record PartyActivityReportRequest(Guid? PartyId, DateTime? FromDate, DateTime? ToDate);

    public interface IPartyActivityReportService
    {
        Task<PartyActivityReport> GenerateAsync(PartyActivityReportRequest request, CancellationToken ct);
    }

    public class PartyActivityReportService : IPartyActivityReportService
    {
        private readonly IReportRepository _reportRepo;

        public PartyActivityReportService(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        public async Task<PartyActivityReport> GenerateAsync(PartyActivityReportRequest request, CancellationToken ct)
        {
            var lines = await _reportRepo.GetPartyActivityAsync(request.PartyId, request.FromDate, request.ToDate, ct);
            return new PartyActivityReport(lines, lines.Sum(l => l.Amount));
        }
    }

    // =========================================================================
    // REP-18: Executive KPIs
    // =========================================================================
    public record ExecutiveReportRequest(DateTime FromDate, DateTime ToDate);

    public interface IExecutiveReportService
    {
        Task<ExecutiveKPIs> GenerateAsync(ExecutiveReportRequest request, CancellationToken ct);
    }

    public class ExecutiveReportService : IExecutiveReportService
    {
        private readonly IReportRepository _reportRepo;

        public ExecutiveReportService(IReportRepository reportRepo)
        {
            _reportRepo = reportRepo;
        }

        public async Task<ExecutiveKPIs> GenerateAsync(ExecutiveReportRequest request, CancellationToken ct)
        {
            return await _reportRepo.GetExecutiveKPIsAsync(request.FromDate, request.ToDate, ct);
        }
    }
}
