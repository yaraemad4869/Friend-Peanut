using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.Reports;

namespace FriendPeanut.Domain.Repositories
{
    /// <summary>
    /// Domain Repository Contract للتقارير
    /// Clean Architecture: Domain Layer لا يعتمد على Application Layer
    /// </summary>
    public interface IReportRepository
    {
        Task<IEnumerable<StockMovementReportLine>> GetStockMovementsAsync(
            DateTime fromDate, DateTime toDate, Guid? warehouseId, Guid? itemId, string? movementType, CancellationToken ct);

        Task<IEnumerable<FactoryProductionReportLine>> GetFactoryProductionAsync(
            DateTime fromDate, DateTime toDate, Guid? productionOrderId, CancellationToken ct);

        Task<IEnumerable<NesbaReportLine>> GetNesbaDataAsync(
            DateTime fromDate, DateTime toDate, Guid? itemId, CancellationToken ct);

        Task<IEnumerable<BayftReportLine>> GetBayftReportAsync(
            Guid seasonId, Guid? bayftId, CancellationToken ct);

        Task<IEnumerable<PartyActivityReportLine>> GetPartyActivityAsync(
            Guid? partyId, DateTime? fromDate, DateTime? toDate, CancellationToken ct);

        Task<ExecutiveKPIs> GetExecutiveKPIsAsync(
            DateTime fromDate, DateTime toDate, CancellationToken ct);
    }
}
