using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FriendPeanut.Application.Common;
using FriendPeanut.Application.Features.Inventory.CreateStockDocument;
using FriendPeanut.Application.Features.Inventory.AdjustStock;
using FriendPeanut.Application.Features.Inventory.ReverseStockDocument;
using FriendPeanut.Application.Features.Inventory.ReturnStock;
using FriendPeanut.Application.Features.Inventory.PrintStockDocument;
using FriendPeanut.Application.Features.Inventory.AttachDocument;

namespace FriendPeanut.Api.Controllers;

[ApiController]
[Route("api/v1/inventory")]
public class InventoryController : ControllerBase
{
    private readonly CreateStockDocumentHandler _createHandler;
    private readonly AdjustStockHandler _adjustHandler;
    private readonly ReverseStockDocumentHandler _reverseHandler;
    private readonly ReturnStockHandler _returnHandler;
    private readonly PrintStockDocumentHandler _printHandler;
    private readonly AttachDocumentHandler _attachHandler;

    public InventoryController(
        CreateStockDocumentHandler createHandler,
        AdjustStockHandler adjustHandler,
        ReverseStockDocumentHandler reverseHandler,
        ReturnStockHandler returnHandler,
        PrintStockDocumentHandler printHandler,
        AttachDocumentHandler attachHandler)
    {
        _createHandler = createHandler;
        _adjustHandler = adjustHandler;
        _reverseHandler = reverseHandler;
        _returnHandler = returnHandler;
        _printHandler = printHandler;
        _attachHandler = attachHandler;
    }

    [HttpPost("stock-documents")]
    public async Task<IActionResult> CreateStockDocument([FromBody] CreateStockDocumentCommand command, CancellationToken ct)
    {
        // CreateStockDocumentHandler.Handle returns Guid directly, not Result<Guid>
        var resultId = await _createHandler.HandleAsync(command, ct);
        return resultId != Guid.Empty ? Ok(resultId) : BadRequest("Failed to create document");
    }

    [HttpPost("stock-documents/{id:guid}/adjust")]
    public async Task<IActionResult> AdjustStock(Guid id, [FromBody] AdjustStockCommand command, CancellationToken ct)
    {
        var result = await _adjustHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("stock-documents/{id:guid}/reverse")]
    public async Task<IActionResult> ReverseStockDocument(Guid id, [FromQuery] string reversedBy = "system", CancellationToken ct = default)
    {
        var command = new ReverseStockDocumentCommand(id, reversedBy, "Manual reversal");
        var result = await _reverseHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("stock-documents/{id:guid}/return")]
    public async Task<IActionResult> ReturnStock(Guid id, [FromBody] ReturnStockCommand command, CancellationToken ct)
    {
        var result = await _returnHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }

    [HttpPost("stock-documents/{id:guid}/print")]
    public async Task<IActionResult> PrintStockDocument(Guid id, [FromQuery] string format = "PDF", CancellationToken ct = default)
    {
        var command = new PrintStockDocumentCommand(id, format);
        var result = await _printHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
    }

    [HttpPost("stock-documents/{id:guid}/attachments")]
    public async Task<IActionResult> AttachDocument(Guid id, [FromBody] AttachDocumentCommand command, CancellationToken ct)
    {
        var result = await _attachHandler.HandleAsync(command, ct);
        return result.IsSuccess ? Ok() : BadRequest(result.Error);
    }
}

