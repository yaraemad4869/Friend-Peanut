using System;
using System.Collections.Generic;

namespace FriendPeanut.Domain.Entities
{
    // =========================================================================
    // CAT-01, CAT-05, INV-03: StockDocument with Canonical Lifecycle & Concurrency
    // =========================================================================
    public class StockDocument
    {
        public Guid Id { get; private set; }
        public string DocumentType { get; private set; } // "Receipt", "Issue", "Transfer", "Count", "Reversal"
        public string Status { get; private set; } // "Draft", "Submitted", "Approved", "Posted", "Cancelled"
        public Guid WarehouseId { get; private set; }
        public Guid? SourceDocumentId { get; private set; } // INV-05: Link to source
        
        // INV-03: Optimistic Concurrency
        public byte[] RowVersion { get; private set; } 
        
        public List<StockDocumentLine> Lines { get; private set; } = new();
        public DateTime CreatedAtUtc { get; private set; }

        private StockDocument() { }

        public StockDocument(string type, Guid warehouseId, Guid? sourceId = null)
        {
            if (string.IsNullOrWhiteSpace(type)) throw new DomainException("نوع المستند مطلوب.");
            Id = Guid.NewGuid();
            DocumentType = type;
            WarehouseId = warehouseId;
            SourceDocumentId = sourceId;
            Status = "Draft"; // INV-01: Canonical Lifecycle start
            CreatedAtUtc = DateTime.UtcNow;
        }

        public void Submit() 
        { 
            if (Status != "Draft") throw new DomainException("لا يمكن إرسال مستند ليس في حالة مسودة.");
            if (Lines.Count == 0) throw new DomainException("لا يمكن إرسال مستند فارغ.");
            Status = "Submitted"; 
        }

        public void Post() 
        { 
            if (Status != "Approved") throw new DomainException("لا يمكن اعتماد مستند لم تتم الموافقة عليه.");
            Status = "Posted"; 
        }

        // INV-06: Immutable History & Reversals (No direct cancellation of Posted docs)
        public StockDocument CreateReversalDocument()
        {
            if (Status != "Posted") throw new DomainException("لا يمكن عكس مستند لم يتم اعتماده (Posted) بعد.");
            var reversal = new StockDocument("Reversal", this.WarehouseId, this.Id);
            foreach (var line in this.Lines)
            {
                // عكس الكمية تماماً مع الاحتفاظ ببيانات الـ Snapshot
                reversal.Lines.Add(new StockDocumentLine(line.ItemId, -line.Quantity, line.UnitSnapshot, line.LotNumber));
            }
            return reversal;
        }
    }

    public class StockDocumentLine
    {
        public Guid Id { get; private set; }
        public Guid ItemId { get; private set; }
        public decimal Quantity { get; private set; }
        
        // CAT-07: Master Data Lifecycle Snapshots
        public string UnitSnapshot { get; private set; } 
        public string LotNumber { get; private set; }

        public StockDocumentLine(Guid itemId, decimal quantity, string unitSnapshot, string lotNumber)
        {
            if (quantity == 0) throw new DomainException("الكمية لا يمكن أن تكون صفراً.");
            Id = Guid.NewGuid();
            ItemId = itemId;
            Quantity = quantity;
            UnitSnapshot = unitSnapshot ?? throw new ArgumentNullException(nameof(unitSnapshot));
            LotNumber = lotNumber ?? "DEFAULT";
        }
    }

    // =========================================================================
    // INV-02, INV-07: Append-only Stock Ledger Entry
    // =========================================================================
    public class StockLedgerEntry
    {
        public Guid Id { get; private set; }
        public Guid StockDocumentId { get; private set; }
        public Guid ItemId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public string LotNumber { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal BalanceAfter { get; private set; }
        public DateTime OccurredAtUtc { get; private set; }
        public Guid? ReversesEntryId { get; private set; }

        public StockLedgerEntry(Guid docId, Guid itemId, Guid whId, string lot, decimal qty, decimal balance, Guid? revId = null)
        {
            Id = Guid.NewGuid();
            StockDocumentId = docId; ItemId = itemId; WarehouseId = whId; LotNumber = lot;
            Quantity = qty; BalanceAfter = balance; OccurredAtUtc = DateTime.UtcNow; ReversesEntryId = revId;
        }
    }

    // =========================================================================
    // CAT-06, MFG-02, MFG-04, MFG-05: Versioned Run Catalog (21 Definitions)
    // =========================================================================
    public class RunDefinition
    {
        public Guid Id { get; private set; }
        public string RunCode { get; private set; } // e.g., "F1-SORT-01", "F2-PEEL-03", "F3-CRACK-06"
        public string FactoryType { get; private set; } // "F1", "F2", "F3"
        public string InputItemCode { get; private set; }
        public string OutputItemCode { get; private set; }
        public string WasteItemCode { get; private set; } // MFG-03: MZ-012
        public bool IsActive { get; private set; }

        public RunDefinition(string code, string factory, string input, string output, string waste)
        {
            Id = Guid.NewGuid(); RunCode = code; FactoryType = factory;
            InputItemCode = input; OutputItemCode = output; WasteItemCode = waste; IsActive = true;
        }
    }

    // =========================================================================
    // AGR-02, AGR-06: AgriStage with Versioning & Closure
    // =========================================================================
    public class AgriStage
    {
        public Guid Id { get; private set; }
        public string StageType { get; private set; } // One of 8 defined types
        public Guid SeasonId { get; private set; }
        public decimal DailyRateVersion { get; private set; } // AGR-06: Versioned rates
        public bool IsClosed { get; private set; }

        public void CloseSeason() 
        { 
            if (IsClosed) throw new DomainException("الموسم مغلق بالفعل.");
            IsClosed = true; 
        }
    }

    // =========================================================================
    // Domain Exception
    // =========================================================================
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }
}
