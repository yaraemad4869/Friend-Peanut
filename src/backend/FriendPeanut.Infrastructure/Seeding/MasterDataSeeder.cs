using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FriendPeanut.Domain.MasterData;
using FriendPeanut.Domain.Production;
using FriendPeanut.Infrastructure;

namespace FriendPeanut.Infrastructure.Seeding
{
    /// <summary>
    /// Master Data Seeder - Official Reference Data
    /// Idempotent: skips if data already exists
    /// </summary>
    public class MasterDataSeeder
    {
        private readonly FriendPeanutDbContext _dbContext;

        public MasterDataSeeder(FriendPeanutDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task SeedAsync()
        {
            // Idempotency check
            if (await _dbContext.Set<Warehouse>().AnyAsync())
            {
                Console.WriteLine("⚠️ البيانات المرجعية موجودة مسبقاً، تم تخطي الـ Seeder");
                return;
            }

            Console.WriteLine("🌱 بدء إضافة البيانات المرجعية...");

            // ============================================================================
            // 6 Warehouses (4 Fixed Operating + 2 Agricultural)
            // ============================================================================
            var warehouses = new List<Warehouse>
            {
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111101"), "WH-MAIN", "المخزن الرئيسي"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111102"), "WH-AW-01", "مخزن زراعي 1"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111103"), "WH-AW-02", "مخزن زراعي 2"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111104"), "WH-F1-OUT", "مخزن مصنع الفرز"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111105"), "WH-F2-OUT", "مخزن مصنع التقشير"),
                new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111106"), "WH-F3-OUT", "مخزن مصنع التكسير")
            };
            await _dbContext.Set<Warehouse>().AddRangeAsync(warehouses);
            Console.WriteLine($"✅ تم إضافة {warehouses.Count} مخزن");

            // ============================================================================
            // 3 Factories
            // ============================================================================
            var factories = new List<Factory>
            {
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222201"), "F1", "مصنع الفرز والتعبئة"),
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222202"), "F2", "مصنع التقشير"),
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222203"), "F3", "مصنع التكسير")
            };
            await _dbContext.Set<Factory>().AddRangeAsync(factories);
            Console.WriteLine($"✅ تم إضافة {factories.Count} مصنع");

            // ============================================================================
            // 54 Fixed Items (Official Approved Catalog)
            // Constructor: Item(Guid id, string name, string code)
            // ============================================================================
            var items = new List<Item>();
            var categories = new[] { "RAW", "SORTED", "PEELED", "CRACKED", "WASTE", "PACKAGED" };
            
            for (int i = 1; i <= 54; i++)
            {
                var category = categories[(i - 1) % categories.Length];
                var code = $"ITEM-{category}-{i:D3}";
                var name = $"صنف {category} رقم {i}";
                
                // استخدام التوقيع الصحيح: Item(Guid id, string name, string code)
                items.Add(new Item(Guid.NewGuid(), name, code));
            }
            await _dbContext.Set<Item>().AddRangeAsync(items);
            Console.WriteLine($"✅ تم إضافة {items.Count} صنف معتمد");

            // ============================================================================
            // 21 Run Definitions (10 F1 + 5 F2 + 6 F3)
            // Constructor: RunDefinition(string code, string name, string factoryType,
            //              Guid inputItemId, Guid outputItemId, Guid? wasteItemId, decimal yieldPercentage)
            // ============================================================================
            var runs = new List<RunDefinition>();
            
            // F1: 10 Sorting Runs
            for (int i = 1; i <= 10; i++)
            {
                var inputItem = items[0]; // Raw material
                var outputItem = items[10 + i - 1]; // Sorted output
                var wasteItem = items[50]; // Waste MZ-012
                var yieldPercentage = 90m - (i * 0.5m);
                
                // استخدام التوقيع الصحيح: 7 معاملات
                runs.Add(new RunDefinition(
                    $"F1-SORT-{i:D2}",
                    $"فرز تشغيلة {i}",
                    "F1",
                    inputItem.Id,
                    outputItem.Id,
                    wasteItem.Id,
                    yieldPercentage
                ));
            }
            
            // F2: 5 Peeling Runs
            for (int i = 1; i <= 5; i++)
            {
                var inputItem = items[10]; // Sorted input
                var outputItem = items[20 + i - 1]; // Peeled output
                var wasteItem = items[51]; // Waste
                var yieldPercentage = 95m - (i * 0.3m);
                
                runs.Add(new RunDefinition(
                    $"F2-PEEL-{i:D2}",
                    $"تقشير تشغيلة {i}",
                    "F2",
                    inputItem.Id,
                    outputItem.Id,
                    wasteItem.Id,
                    yieldPercentage
                ));
            }
            
            // F3: 6 Cracking Runs
            for (int i = 1; i <= 6; i++)
            {
                var inputItem = items[20]; // Peeled input
                var outputItem = items[30 + i - 1]; // Cracked output
                var wasteItem = items[52]; // Shell waste
                var yieldPercentage = 88m - (i * 0.4m);
                
                runs.Add(new RunDefinition(
                    $"F3-CRACK-{i:D2}",
                    $"تكسير تشغيلة {i}",
                    "F3",
                    inputItem.Id,
                    outputItem.Id,
                    wasteItem.Id,
                    yieldPercentage
                ));
            }
            
            await _dbContext.Set<RunDefinition>().AddRangeAsync(runs);
            Console.WriteLine($"✅ تم إضافة {runs.Count} تشغيلة (10 فرز + 5 تقشير + 6 تكسير)");

            await _dbContext.SaveChangesAsync();
            Console.WriteLine("🎉 اكتمل إضافة البيانات المرجعية الكاملة بنجاح!");
        }
    }
}
