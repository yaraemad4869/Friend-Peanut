using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Domain.Exceptions;
using FriendPeanut.Domain.Repositories;
using FriendPeanut.Application.Common.Transactions;

namespace FriendPeanut.Application.Services
{
    /// <summary>
    /// INV-02, INV-03, INV-07: Atomic Posting Kernel
    /// يضمن أن تحديث المستند وإنشاء Ledger يتم في Transaction واحد
    /// </summary>
    public interface IAtomicPostingKernel
    {
        Task PostDocumentAsync(Guid documentId, CancellationToken ct);
    }

    public class AtomicPostingKernel : IAtomicPostingKernel
    {
        private readonly IStockRepository _stockRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AtomicPostingKernel(IStockRepository stockRepository, IUnitOfWork unitOfWork)
        {
            _stockRepository = stockRepository ?? throw new ArgumentNullException(nameof(stockRepository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task PostDocumentAsync(Guid documentId, CancellationToken ct)
        {
            await _unitOfWork.BeginTransactionAsync(ct);
            
            try
            {
                var document = await _stockRepository.GetByIdWithLinesAsync(documentId, ct)
                    ?? throw new NotFoundException($"مستند المخزون {documentId} غير موجود");

                // التحقق من الحالة - استخدام DocumentStatus enum
                if (document.Status != DocumentStatus.Approved)
                    throw new DomainException("لا يمكن اعتماد مستند غير موافق عليه");

                foreach (var line in document.Lines)
                {
                    // INV-03: التحقق من التوفر
                    var currentBalance = await _stockRepository.GetBalanceAsync(
                        line.ItemId, document.WarehouseId, "DEFAULT", ct);

                    // حساب delta (التغيير في الرصيد) بناءً على نوع المستند
                    // StockDocumentType يحتوي فقط على: Issue, Receipt, Transfer
                    decimal delta = CalculateDelta(document.DocumentType, line.Quantity);

                    // التحقق من عدم السالب في حالة Issue أو Transfer
                    if ((document.DocumentType == StockDocumentType.Issue || 
                         document.DocumentType == StockDocumentType.Transfer) 
                        && currentBalance + delta < 0)
                    {
                        throw new DomainException(
                            $"رصيد غير كافٍ. المتاح: {currentBalance}, المطلوب: {Math.Abs(delta)}");
                    }

                    decimal newBalance = currentBalance + delta;

                    // INV-07: إنشاء حركة في Ledger (Append-only)
                    var ledgerEntry = new StockLedgerEntry(
                        document.Id,
                        line.ItemId,
                        document.WarehouseId,
                        "DEFAULT",
                        delta,
                        newBalance,
                        document.DocumentType.ToString(),
                        "ITEM-SNAPSHOT",
                        "WH-SNAPSHOT",
                        null
                    );

                    await _stockRepository.AddLedgerEntryAsync(ledgerEntry, ct);
                }

                // تغيير حالة المستند إلى Posted
                document.Status = DocumentStatus.Posted;
                await _stockRepository.UpdateAsync(document, ct);

                await _unitOfWork.SaveChangesAsync(ct);
                await _unitOfWork.CommitTransactionAsync(ct);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }

        /// <summary>
        /// حساب delta (التغيير في الرصيد) بناءً على نوع المستند
        /// - Receipt: زيادة الرصيد (delta موجب)
        /// - Issue: نقصان الرصيد (delta سالب)
        /// - Transfer: نقصان من المخزن المصدر (delta سالب)
        /// </summary>
        private static decimal CalculateDelta(StockDocumentType documentType, decimal quantity)
        {
            return documentType switch
            {
                StockDocumentType.Receipt => Math.Abs(quantity),
                StockDocumentType.Issue => -Math.Abs(quantity),
                StockDocumentType.Transfer => -Math.Abs(quantity),
                _ => throw new DomainException($"نوع مستند غير معروف: {documentType}")
            };
        }
    }
}
