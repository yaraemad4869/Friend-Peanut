using Microsoft.AspNetCore.Authorization;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FriendPeanut.Application.Services;

namespace FriendPeanut.Api.Controllers
{
    [ApiController]
    [Route("api/v1/manufacturing/sorting")][Authorize]
    public class ManufacturingController : ControllerBase
    {
        private readonly ISortingOrderService _sortingService;

        public ManufacturingController(ISortingOrderService sortingService)
        {
            _sortingService = sortingService;
        }

        // F1-01: Create Sorting Order
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] SortingOrderRequest request, CancellationToken ct)
        {
            var result = await _sortingService.CreateOrderAsync(request, ct);
            return CreatedAtAction(nameof(PostOrder), new { id = result }, new { id = result });
        }

        // F1-07: Atomic Posting
        [HttpPost("{id}/post")]
        public async Task<IActionResult> PostOrder(Guid id, CancellationToken ct)
        {
            await _sortingService.PostOrderAsync(id, ct);
            return Ok(new { id, status = "Posted" });
        }
    }
}

