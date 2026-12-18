using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using FriendPeanut.Application.Services;

namespace FriendPeanut.Api.Controllers
{
    [ApiController]
    [Route("api/v1/reports")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReceiptsIssuesReportService _receiptsIssuesService;
        private readonly IFactory1ProductionReportService _productionService;
        private readonly IWorkUnitReportService _workUnitService;
        private readonly INesbaReportService _nesbaService;
        private readonly IPartyActivityReportService _partyActivityService;
        private readonly IExecutiveKPIsService _executiveKPIsService;

        public ReportsController(
            IReceiptsIssuesReportService receiptsIssuesService,
            IFactory1ProductionReportService productionService,
            IWorkUnitReportService workUnitService,
            INesbaReportService nesbaService,
            IPartyActivityReportService partyActivityService,
            IExecutiveKPIsService executiveKPIsService)
        {
            _receiptsIssuesService = receiptsIssuesService;
            _productionService = productionService;
            _workUnitService = workUnitService;
            _nesbaService = nesbaService;
            _partyActivityService = partyActivityService;
            _executiveKPIsService = executiveKPIsService;
        }

        // REP-03
        [HttpGet("receipts-issues")]
        public async Task<IActionResult> GetReceiptsIssues(
            [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate,
            [FromQuery] Guid? itemId, [FromQuery] Guid? warehouseId, CancellationToken ct)
        {
            var request = new ReceiptsIssuesReportRequest(fromDate, toDate, itemId, warehouseId);
            return Ok(await _receiptsIssuesService.GenerateAsync(request, ct));
        }

        // REP-06
        [HttpGet("factory1-production")]
        public async Task<IActionResult> GetFactory1Production(
            [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate,
            [FromQuery] Guid? factoryId, CancellationToken ct)
        {
            var request = new Factory1ProductionReportRequest(fromDate, toDate, factoryId);
            return Ok(await _productionService.GenerateAsync(request, ct));
        }

        // REP-12
        [HttpGet("work-units")]
        public async Task<IActionResult> GetWorkUnits([FromQuery] Guid? seasonId, CancellationToken ct)
        {
            var request = new WorkUnitReportRequest(seasonId);
            return Ok(await _workUnitService.GenerateAsync(request, ct));
        }

        // REP-09: Nesba Report
        [HttpGet("nesba")]
        public async Task<IActionResult> GetNesba(
            [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate,
            [FromQuery] Guid? itemId, CancellationToken ct)
        {
            var request = new NesbaReportRequest(fromDate, toDate, itemId);
            return Ok(await _nesbaService.GenerateAsync(request, ct));
        }

        // REP-15: Party Activity Report
        [HttpGet("party-activity")]
        public async Task<IActionResult> GetPartyActivity(
            [FromQuery] Guid? partyId, [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate, CancellationToken ct)
        {
            var request = new PartyActivityReportRequest(partyId, fromDate, toDate);
            return Ok(await _partyActivityService.GenerateAsync(request, ct));
        }

        // REP-18: Executive KPIs
        [HttpGet("executive-kpis")]
        public async Task<IActionResult> GetExecutiveKPIs(
            [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken ct)
        {
            var request = new ExecutiveKPIsRequest(fromDate, toDate);
            return Ok(await _executiveKPIsService.GenerateAsync(request, ct));
        }
    }
}
