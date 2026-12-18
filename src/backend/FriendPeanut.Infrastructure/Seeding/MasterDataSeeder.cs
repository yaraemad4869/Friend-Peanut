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
    /// CAT-01, CAT-02, CAT-06: Seeder رسمي للبيانات المرجعية
    /// 6 مخازن، 3 مصانع بالضبط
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
            // منع التكرار
            if (await _dbContext.Set<Warehouse>().AnyAsync())
            {
                Console.WriteLine("⚠️ البيانات المرجعية موجودة مسبقاً، تم تخطي الـ Seeder");
                return;
            }

            Console.WriteLine("🌱 بدء إضافة البيانات المرجعية...");

            // CAT-01: 6 Warehouses بالضبط
            // Warehouse(Guid id, string code, string nameAr)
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

            // CAT-01: 3 Factories بالضبط
            // Factory(Guid id, string code, string nameAr)
            var factories = new List<Factory>
            {
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222201"), "F1", "مصنع الفرز والتعبئة"),
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222202"), "F2", "مصنع التقشير"),
                new Factory(Guid.Parse("22222222-2222-2222-2222-222222222203"), "F3", "مصنع التكسير")
            };
            await _dbContext.Set<Factory>().AddRangeAsync(factories);
            Console.WriteLine($"✅ تم إضافة {factories.Count} مصنع");

            await _dbContext.SaveChangesAsync();
            Console.WriteLine("🎉 اكتمل إضافة البيانات المرجعية الأساسية (6 مخازن، 3 مصانع).");
        }
    }
}
