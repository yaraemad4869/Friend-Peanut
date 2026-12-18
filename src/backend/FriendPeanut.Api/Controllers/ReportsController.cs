using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FriendPeanut.Application.Services;

namespace FriendPeanut.Api.Controllers
{
    [ApiController]
    [Route("api/v1/reports")]
    public class ReportsController : ControllerBase
    {
        private readonly IStockMovementReportService _movementService;
        private readonly IFactoryProductionReportService _productionService;
        private readonly INesbaReportService _nesbaService;
        private readonly IBayftReportService _bayftService;
        private readonly IPartyActivityReportService _partyService;
        private readonly IExecutiveReportService _executiveService;

        public ReportsController(
            IStockMovementReportService movementService,
            IFactoryProductionReportService productionService,
            INesbaReportService nesbaService,
            IBayftReportService bayftService,
            IPartyActivityReportService partyService,
            IExecutiveReportService executiveService)
        {
            _movementService = movementService;
            _productionService = productionService;
            _nesbaService = nesbaService;
            _bayftService = bayftService;
            _partyService = partyService;
            _executiveService = executiveService;
        }

        // REP-03
        [HttpGet("stock-movements")]
        public async Task<IActionResult> GetStockMovements(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            [FromQuery] Guid? warehouseId,
            [FromQuery] Guid? itemId,
            [FromQuery] string? movementType,
            CancellationToken ct)
        {
            var request = new StockMovementReportRequest(fromDate, toDate, warehouseId, itemId, movementType);
            var result = await _movementService.GenerateAsync(request, ct);
            return Ok(result);
        }

        // REP-06
        [HttpGet("factory-production")]
        public async Task<IActionResult> GetFactoryProduction(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            [FromQuery] Guid? productionOrderId,
            CancellationToken ct)
        {
            var request = new FactoryProductionReportRequest(fromDate, toDate, productionOrderId);
            var result = await _productionService.GenerateAsync(request, ct);
            return Ok(result);
        }

        // REP-09
        [HttpGet("nesba")]
        public async Task<IActionResult> GetNesba(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            [FromQuery] Guid? itemId,
            CancellationToken ct)
        {
            var request = new NesbaReportRequest(fromDate, toDate, itemId);
            var result = await _nesbaService.GenerateAsync(request, ct);
            return Ok(result);
        }

        // REP-12
        [HttpGet("bayfts")]
        public async Task<IActionResult> GetBayftReport(
            [FromQuery] Guid seasonId,
            [FromQuery] Guid? bayftId,
            CancellationToken ct)
        {
            var request = new BayftReportRequest(seasonId, bayftId);
            var result = await _bayftService.GenerateAsync(request, ct);
            return Ok(result);
        }

        // REP-15
        [HttpGet("party-activity")]
        public async Task<IActionResult> GetPartyActivity(
            [FromQuery] Guid? partyId,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            CancellationToken ct)
        {
            var request = new PartyActivityReportRequest(partyId, fromDate, toDate);
            var result = await _partyService.GenerateAsync(request, ct);
            return Ok(result);
        }

        // REP-18
        [HttpGet("executive")]
        public async Task<IActionResult> GetExecutiveKPIs(
            [FromQuery] DateTime fromDate,
            [FromQuery] DateTime toDate,
            CancellationToken ct)
        {
            var request = new ExecutiveReportRequest(fromDate, toDate);
            var result = await _executiveService.GenerateAsync(request, ct);
            return Ok(result);
        }
    }
}
