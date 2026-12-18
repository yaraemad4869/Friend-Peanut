using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FriendPeanut.Application.Common;
using FriendPeanut.Application.Features.Agriculture.ReceiveHarvest;
using FriendPeanut.Application.Features.Agriculture.ManageSeasons;
using FriendPeanut.Application.Features.Agriculture.ManageWorkUnits;
using FriendPeanut.Application.Features.Agriculture.ManageAgriculturalStages;
using FriendPeanut.Application.Features.Agriculture.ManageEquipment;
using FriendPeanut.Application.Features.Agriculture.RecordEquipmentUsage;
using FriendPeanut.Application.Features.Agriculture.ManageTransport;
using FriendPeanut.Application.Features.Agriculture.IssueStageInputs;
using FriendPeanut.Application.Features.Agriculture.GetAgriculturalStock;
using FriendPeanut.Application.Features.Agriculture.GetAgriculturalCosts;
using FriendPeanut.Application.Features.Agriculture.ManageAgriculturalCash;

namespace FriendPeanut.Api.Controllers;

[ApiController]
[Route("api/v1/agriculture")]
[Authorize]
public class AgricultureController : ControllerBase
{
    private readonly ReceiveHarvestHandler _receiveHarvestHandler;
    private readonly ManageSeasonsHandler _seasonsHandler;
    private readonly ManageWorkUnitsHandler _workUnitsHandler;
    private readonly ManageAgriculturalStagesHandler _stagesHandler;
    private readonly ManageEquipmentHandler _equipmentHandler;
    private readonly RecordEquipmentUsageHandler _equipmentUsageHandler;
    private readonly ManageTransportHandler _transportHandler;
    private readonly IssueStageInputsHandler _issueInputsHandler;
    private readonly GetAgriculturalStockHandler _stockHandler;
    private readonly GetAgriculturalCostsHandler _costsHandler;
    private readonly ManageAgriculturalCashHandler _cashHandler;

    public AgricultureController(
        ReceiveHarvestHandler receiveHarvestHandler,
        ManageSeasonsHandler seasonsHandler,
        ManageWorkUnitsHandler workUnitsHandler,
        ManageAgriculturalStagesHandler stagesHandler,
        ManageEquipmentHandler equipmentHandler,
        RecordEquipmentUsageHandler equipmentUsageHandler,
        ManageTransportHandler transportHandler,
        IssueStageInputsHandler issueInputsHandler,
        GetAgriculturalStockHandler stockHandler,
        GetAgriculturalCostsHandler costsHandler,
        ManageAgriculturalCashHandler cashHandler)
    {
        _receiveHarvestHandler = receiveHarvestHandler;
        _seasonsHandler = seasonsHandler;
        _workUnitsHandler = workUnitsHandler;
        _stagesHandler = stagesHandler;
        _equipmentHandler = equipmentHandler;
        _equipmentUsageHandler = equipmentUsageHandler;
        _transportHandler = transportHandler;
        _issueInputsHandler = issueInputsHandler;
        _stockHandler = stockHandler;
        _costsHandler = costsHandler;
        _cashHandler = cashHandler;
    }

    [HttpPost("harvest/receive")]
    public async Task<IActionResult> ReceiveHarvest([FromBody] ReceiveHarvestCommand command, CancellationToken ct)
    {
        var result = await _receiveHarvestHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("seasons")]
    public async Task<IActionResult> ManageSeasons([FromBody] ManageSeasonsCommand command, CancellationToken ct)
    {
        var result = await _seasonsHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("work-units")]
    public async Task<IActionResult> ManageWorkUnits([FromBody] ManageWorkUnitsCommand command, CancellationToken ct)
    {
        var result = await _workUnitsHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("stages")]
    public async Task<IActionResult> ManageStages([FromBody] ManageAgriculturalStagesCommand command, CancellationToken ct)
    {
        var result = await _stagesHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("equipment")]
    public async Task<IActionResult> ManageEquipment([FromBody] ManageEquipmentCommand command, CancellationToken ct)
    {
        var result = await _equipmentHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("equipment/usage")]
    public async Task<IActionResult> RecordEquipmentUsage([FromBody] RecordEquipmentUsageCommand command, CancellationToken ct)
    {
        var result = await _equipmentUsageHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("transport")]
    public async Task<IActionResult> ManageTransport([FromBody] ManageTransportCommand command, CancellationToken ct)
    {
        var result = await _transportHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("stage-inputs/issue")]
    public async Task<IActionResult> IssueStageInputs([FromBody] IssueStageInputsCommand command, CancellationToken ct)
    {
        var result = await _issueInputsHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpGet("stock")]
    public async Task<IActionResult> GetAgriculturalStock(
        [FromQuery] Guid? seasonId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = new GetAgriculturalStockQuery(seasonId, page, pageSize);
        var result = await _stockHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpGet("costs")]
    public async Task<IActionResult> GetAgriculturalCosts(CancellationToken ct)
    {
        var query = new GetAgriculturalCostsQuery();
        var result = await _costsHandler.HandleAsync(query, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("cash")]
    public async Task<IActionResult> ManageAgriculturalCash([FromBody] ManageAgriculturalCashCommand command, CancellationToken ct)
    {
        var result = await _cashHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }
}

