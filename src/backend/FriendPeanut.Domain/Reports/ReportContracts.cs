using System;
using System.Collections.Generic;

namespace FriendPeanut.Domain.Reports
{
    // =========================================================================
    // REP-03: Stock Movement Report
    // =========================================================================
    public record StockMovementReportLine(
        DateTime Date,
        string DocumentNo,
        string Type,
        string ItemCode,
        decimal Quantity,
        string WarehouseCode);

    public record StockMovementReport(
        IEnumerable<StockMovementReportLine> Lines,
        decimal TotalReceipts,
        decimal TotalIssues);

    // =========================================================================
    // REP-06: Factory Production Report
    // =========================================================================
    public record FactoryProductionReportLine(
        string OrderNo,
        string InputItem,
        decimal InputQty,
        string OutputItem,
        decimal OutputQty,
        decimal Waste,
        decimal WastePercentage);

    public record FactoryProductionReport(
        IEnumerable<FactoryProductionReportLine> Lines,
        decimal TotalInput,
        decimal TotalOutput,
        decimal TotalWaste);

    // =========================================================================
    // REP-09: Nesba Report
    // =========================================================================
    public record NesbaReportLine(
        string ItemCode,
        decimal InputQty,
        decimal OutputQty,
        decimal RecoveredQty,
        decimal NesbaPercentage);

    public record NesbaReport(IEnumerable<NesbaReportLine> Lines);

    // =========================================================================
    // REP-12: Bayft Report
    // =========================================================================
    public record BayftReportLine(
        string BayftCode,
        string BayftName,
        decimal TotalInputs,
        decimal TotalOutputs,
        decimal TotalCosts);

    public record BayftReport(IEnumerable<BayftReportLine> Lines);

    // =========================================================================
    // REP-15: Party Activity Report
    // =========================================================================
    public record PartyActivityReportLine(
        string PartyCode,
        string PartyName,
        string DocumentType,
        decimal Amount,
        DateTime Date);

    public record PartyActivityReport(
        IEnumerable<PartyActivityReportLine> Lines,
        decimal TotalAmount);

    // =========================================================================
    // REP-18: Executive KPIs
    // =========================================================================
    public record ExecutiveKPIs(
        decimal TotalStockValue,
        decimal TotalReceipts,
        decimal TotalIssues,
        decimal ProductionEfficiency,
        decimal WastePercentage,
        int ActiveSeasons,
        int ActiveBayfts);
}
