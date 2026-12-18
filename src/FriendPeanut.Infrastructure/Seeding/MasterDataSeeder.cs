using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FriendPeanut.Domain.Entities;

namespace FriendPeanut.Infrastructure.Seeding
{
    // =========================================================================
    // CAT-01, CAT-02, CAT-06: Official Master Data Seeder
    // =========================================================================
    public class MasterDataSeeder
    {
        private readonly IApplicationDbContext _db;

        public MasterDataSeeder(IApplicationDbContext db) { _db = db; }

        public async Task SeedAsync()
        {
            // Idempotent seeding check would go here in real implementation

            // CAT-01: Exactly 6 Warehouses
            var warehouses = new List<Warehouse>
            {
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111101"), "WH-MAIN", "المخزن الرئيسي"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111102"), "WH-AW-01", "مخزن زراعي 1"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111103"), "WH-AW-02", "مخزن زراعي 2"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111104"), "WH-F1-OUT", "مخزن مصنع 1"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111105"), "WH-F2-OUT", "مخزن مصنع 2"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111106"), "WH-F3-OUT", "مخزن مصنع 3")
            };

            // CAT-01: Exactly 3 Factories
            var factories = new List<Factory>
            {
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222201"), "F1", "مصنع الفرز"),
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222202"), "F2", "مصنع التقشير"),
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222203"), "F3", "مصنع التكسير")
            };

            // CAT-02: 54 Fixed Items (Retired codes protected by 'IsRetired' flag in Entity)
            var items = new List<Item>();
            for (int i = 1; i <= 54; i++)
            {
                items.Add(new Item(Guid.NewGuid(), \$"ITEM-{i:D3}", \$"صنف {i}", "KG", isActive: true, isRetired: false));
            }

            // CAT-06, MFG-02, MFG-04, MFG-05: Exactly 21 Run Definitions
            var runs = new List<RunDefinition>
            {
                // F1: 10 Sorting Runs
                new RunDefinition("F1-SORT-01", "F1", "RAW-PN", "SORTED-PN", "MZ-012"),
                new RunDefinition("F1-SORT-02", "F1", "RAW-PN", "GRADE-A", "MZ-012"),
                new RunDefinition("F1-SORT-03", "F1", "RAW-PN", "GRADE-B", "MZ-012"),
                new RunDefinition("F1-SORT-04", "F1", "RAW-PN", "GRADE-C", "MZ-012"),
                new RunDefinition("F1-SORT-05", "F1", "RAW-PN", "SMALL", "MZ-012"),
                new RunDefinition("F1-SORT-06", "F1", "RAW-PN", "MEDIUM", "MZ-012"),
                new RunDefinition("F1-SORT-07", "F1", "RAW-PN", "LARGE", "MZ-012"),
                new RunDefinition("F1-SORT-08", "F1", "RAW-PN", "EXTRA-LARGE", "MZ-012"),
                new RunDefinition("F1-SORT-09", "F1", "RAW-PN", "PREMIUM", "MZ-012"),
                new RunDefinition("F1-SORT-10", "F1", "RAW-PN", "STANDARD", "MZ-012"),
                
                // F2: 5 Peeling Runs (MFG-04)
                new RunDefinition("F2-PEEL-01", "F2", "SORTED-PN", "PEELED-MK", "DS-WASTE"),
                new RunDefinition("F2-PEEL-02", "F2", "SORTED-PN", "PEELED-GRADE-A", "DS-WASTE"),
                new RunDefinition("F2-PEEL-03", "F2", "SORTED-PN", "PEELED-GRADE-B", "DS-WASTE"),
                new RunDefinition("F2-PEEL-04", "F2", "SORTED-PN", "PEELED-GRADE-C", "DS-WASTE"),
                new RunDefinition("F2-PEEL-05", "F2", "SORTED-PN", "PEELED-STANDARD", "DS-WASTE"),

                // F3: 6 Cracking Runs (MFG-05)
                new RunDefinition("F3-CRACK-01", "F3", "PEELED-MK", "CRACKED-RED-SHELL", "SHELL"),
                new RunDefinition("F3-CRACK-02", "F3", "PEELED-MK", "CRACKED-SHELL-A", "SHELL"),
                new RunDefinition("F3-CRACK-03", "F3", "PEELED-MK", "CRACKED-SHELL-B", "SHELL"),
                new RunDefinition("F3-CRACK-04", "F3", "PEELED-MK", "CRACKED-KERNEL", "SHELL"),
                new RunDefinition("F3-CRACK-05", "F3", "PEELED-MK", "CRACKED-PREMIUM", "SHELL"),
                new RunDefinition("F3-CRACK-06", "F3", "PEELED-MK", "CRACKED-STANDARD", "SHELL")
            };

            await Task.CompletedTask; // Placeholder for actual DB operations
        }
    }
    
    // Minimal stubs for compilation context
    public class Warehouse { public Warehouse(Guid i, string c, string n) { Id=i; Code=c; Name=n; } public Guid Id {get;set;} public string Code{get;set;} public string Name{get;set;} }
    public class Factory { public Factory(Guid i, string c, string n) { Id=i; Code=c; Name=n; } public Guid Id {get;set;} public string Code{get;set;} public string Name{get;set;} }
    public class Item { public Item(Guid i, string c, string n, string u, bool a, bool r) { Id=i; Code=c; Name=n; Unit=u; IsActive=a; IsRetired=r; } public Guid Id{get;set;} public string Code{get;set;} public string Name{get;set;} public string Unit{get;set;} public bool IsActive{get;set;} public bool IsRetired{get;set;} }
}
