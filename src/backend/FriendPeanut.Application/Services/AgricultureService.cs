using System;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Domain.Agriculture;
using FriendPeanut.Domain.Exceptions;
using FriendPeanut.Domain.Repositories;
using FriendPeanut.Application.Common.Transactions;

namespace FriendPeanut.Application.Services
{
    public interface IAgricultureService
    {
        Task<Guid> RecordHarvestAsync(Guid seasonId, Guid warehouseId, decimal quantity, string lotNumber, CancellationToken ct);
    }

    public class AgricultureService : IAgricultureService
    {
        private readonly IStockRepository _stockRepository;
        private readonly IAgricultureRepository _agricultureRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AgricultureService(
            IStockRepository stockRepository,
            IAgricultureRepository agricultureRepository,
            IUnitOfWork unitOfWork)
        {
            _stockRepository = stockRepository;
            _agricultureRepository = agricultureRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> RecordHarvestAsync(
            Guid seasonId, 
            Guid warehouseId, 
            decimal quantity, 
            string lotNumber, 
            CancellationToken ct)
        {
            // AGR-03: Zero-Trust - منع Guid.Empty
            if (warehouseId == Guid.Empty)
            {
                throw new DomainException(
                    "معرف المخزن غير صالح. ممنوع استخدام Guid.Empty.");
            }

            if (quantity <= 0)
                throw new DomainException("كمية المحصول يجب أن تكون أكبر من صفر");

            var stage = await _agricultureRepository.GetActiveStageAsync(seasonId, ct);
            if (stage == null)
                throw new DomainException("لا توجد مرحلة زراعية نشطة لهذا الموسم");

            await _unitOfWork.BeginTransactionAsync(ct);
            
            try
            {
                var businessDate = DateOnly.FromDateTime(DateTime.UtcNow);
                var harvestDocId = Guid.NewGuid();
                var awItemId = Guid.NewGuid(); // AW Item ID placeholder
                
                // StockDocument(Guid id, StockDocumentType documentType, Guid referenceId, string referenceType, Guid warehouseId, DateOnly documentDate)
                var harvestDoc = new StockDocument(
                    harvestDocId,
                    StockDocumentType.Receipt,
                    seasonId,
                    "AgriculturalHarvest",
                    warehouseId,
                    businessDate
                );
                
                // StockDocumentLine(Guid stockDocumentId, Guid itemId, decimal quantity)
                harvestDoc.Lines.Add(new StockDocumentLine(harvestDocId, awItemId, quantity));

                await _stockRepository.AddAsync(harvestDoc, ct);
                await _unitOfWork.SaveChangesAsync(ct);
                await _unitOfWork.CommitTransactionAsync(ct);

                return harvestDocId;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }
    }
}
