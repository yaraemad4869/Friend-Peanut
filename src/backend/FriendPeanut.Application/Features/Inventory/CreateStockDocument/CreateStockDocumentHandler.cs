using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Application.Interfaces;

namespace FriendPeanut.Application.Features.Inventory.CreateStockDocument
{
    public class CreateStockDocumentHandler : IRequestHandler<CreateStockDocumentCommand, Guid>
    {
        private readonly IApplicationDbContext _context;

        public CreateStockDocumentHandler(IApplicationDbContext context) { _context = context; }

        public async Task<Guid> Handle(CreateStockDocumentCommand request, CancellationToken cancellationToken)
        {
            var newDoc = new StockDocument(
    Guid.NewGuid(), // 1. Guid id
    (StockDocumentType)Enum.Parse(typeof(StockDocumentType), request.DocumentType), // 2. StockDocumentType
    request.WarehouseId, // 3. Guid (WarehouseId)
    "DOC-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(), // 4. string (DocumentNo)
    Guid.Empty, // 5. Guid (⚠️ NOTE: Replace Guid.Empty with request.CostCenterId or request.PartyId if your request has another Guid property)
    DateOnly.FromDateTime(request.DocumentDate) // 6. DateOnly (DocumentDate)
);
            _context.StockDocuments.Add(newDoc);
            await _context.SaveChangesAsync(cancellationToken);
            return newDoc.Id;
        }
    }
}

