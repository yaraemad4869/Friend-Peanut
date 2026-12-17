using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FriendPeanut.Application.Common;
using FriendPeanut.Application.Features.Reports.ReceiptsIssuesReport;
using FriendPeanut.Application.Features.Reports.Factory1ProductionReport;
using FriendPeanut.Application.Features.Reports.WorkUnitReport;
using FriendPeanut.Application.Features.Reports.NesbaRecoveredProduct;
using FriendPeanut.Application.Features.Reports.PartyActivity;
using FriendPeanut.Application.Features.Reports.ExecutiveOperational;

namespace FriendPeanut.Api.Controllers;

[ApiController]
[Route("api/v1/reports")]
public class ReportsController : ControllerBase
{
    private readonly ReceiptsIssuesReportHandler _receiptsIssuesHandler;
    private readonly Factory1ProductionReportHandler _factory1Handler;
    private readonly WorkUnitReportHandler _workUnitHandler;
    private readonly NesbaRecoveredProductHandler _nesbaHandler;
    private readonly PartyActivityHandler _partyActivityHandler;
    private readonly ExecutiveOperationalHandler _executiveHandler;

    public ReportsController(
        ReceiptsIssuesReportHandler receiptsIssuesHandler,
        Factory1ProductionReportHandler factory1Handler,
        WorkUnitReportHandler workUnitHandler,
        NesbaRecoveredProductHandler nesbaHandler,
        PartyActivityHandler partyActivityHandler,
        ExecutiveOperationalHandler executiveHandler)
    {
        _receiptsIssuesHandler = receiptsIssuesHandler;
        _factory1Handler = factory1Handler;
        _workUnitHandler = workUnitHandler;
        _nesbaHandler = nesbaHandler;
        _partyActivityHandler = partyActivityHandler;
        _executiveHandler = executiveHandler;
    }

    [HttpGet("receipts-issues")]
    public async Task<IActionResult> GetReceiptsIssuesReport(
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        [FromQuery] Guid? warehouseId = null,
        [FromQuery] Guid? itemId = null,
        CancellationToken ct = default)
    {
        var query = new ReceiptsIssuesReportQuery(fromDate, toDate, warehouseId, itemId);
        var result = await _receiptsIssuesHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("factory1-production")]
    public async Task<IActionResult> GetFactory1ProductionReport(
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        [FromQuery] Guid? factoryId = null,
        CancellationToken ct = default)
    {
        var query = new Factory1ProductionReportQuery(fromDate, toDate, factoryId);
        var result = await _factory1Handler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("work-units")]
    public async Task<IActionResult> GetWorkUnitReport(
        [FromQuery] Guid? seasonId = null,
        CancellationToken ct = default)
    {
        var query = new WorkUnitReportQuery(seasonId);
        var result = await _workUnitHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("nesba-recovered")]
    public async Task<IActionResult> GetNesbaRecoveredReport(
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken ct = default)
    {
        var query = new NesbaRecoveredProductQuery(fromDate, toDate);
        var result = await _nesbaHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("party-activity")]
    public async Task<IActionResult> GetPartyActivityReport(
        [FromQuery] Guid partyId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken ct = default)
    {
        var query = new PartyActivityQuery(partyId, fromDate, toDate);
        var result = await _partyActivityHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("executive")]
    public async Task<IActionResult> GetExecutiveOperationalReport(
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken ct = default)
    {
        var query = new ExecutiveOperationalQuery(fromDate, toDate);
        var result = await _executiveHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }
}

