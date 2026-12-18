using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FriendPeanut.Application.Common;
using FriendPeanut.Application.Features.Manufacturing.CreateSortingOrder;
using FriendPeanut.Application.Features.Manufacturing.ExecuteSortingOrder;
using FriendPeanut.Application.Features.Manufacturing.ReconcileSortingOrder;
using FriendPeanut.Application.Features.Manufacturing.PostSortingOrderAtomic;
using FriendPeanut.Application.Features.Manufacturing.RecordSortingLoss;

namespace FriendPeanut.Api.Controllers;

[ApiController]
[Route("api/v1/manufacturing/sorting")]
[Authorize]
public class ManufacturingController : ControllerBase
{
    private readonly CreateSortingOrderHandler _createHandler;
    private readonly ExecuteSortingOrderHandler _executeHandler;
    private readonly ReconcileSortingOrderHandler _reconcileHandler;
    private readonly PostSortingOrderAtomicHandler _postHandler;
    private readonly RecordSortingLossHandler _lossHandler;

    public ManufacturingController(
        CreateSortingOrderHandler createHandler,
        ExecuteSortingOrderHandler executeHandler,
        ReconcileSortingOrderHandler reconcileHandler,
        PostSortingOrderAtomicHandler postHandler,
        RecordSortingLossHandler lossHandler)
    {
        _createHandler = createHandler;
        _executeHandler = executeHandler;
        _reconcileHandler = reconcileHandler;
        _postHandler = postHandler;
        _lossHandler = lossHandler;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSortingOrder([FromBody] CreateSortingOrderCommand command, CancellationToken ct)
    {
        var result = await _createHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id, CancellationToken ct)
    {
        // TODO: Implement GetProductionOrderHandler
        return Ok(new { id, status = "NotImplemented" });
    }

    [HttpPost("{id:guid}/execute")]
    public async Task<IActionResult> ExecuteSortingOrder(Guid id, [FromBody] ExecuteSortingOrderCommand command, CancellationToken ct)
    {
        var result = await _executeHandler.HandleAsync(command with { SortingOrderId = id }, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("{id:guid}/reconcile")]
    public async Task<IActionResult> ReconcileSortingOrder(Guid id, [FromBody] ReconcileSortingOrderCommand command, CancellationToken ct)
    {
        var result = await _reconcileHandler.HandleAsync(command with { SortingOrderId = id }, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("{id:guid}/post")]
    public async Task<IActionResult> PostSortingOrderAtomic(Guid id, [FromBody] PostSortingOrderAtomicCommand command, CancellationToken ct)
    {
        var result = await _postHandler.HandleAsync(command with { SortingOrderId = id }, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("{id:guid}/loss")]
    public async Task<IActionResult> RecordSortingLoss(Guid id, [FromBody] RecordSortingLossCommand command, CancellationToken ct)
    {
        var result = await _lossHandler.HandleAsync(command with { SortingOrderId = id }, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }
}

