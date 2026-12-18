using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.MasterData;
using FriendPeanut.Domain.Production;

namespace FriendPeanut.Domain.Repositories
{
    public interface IMasterDataRepository
    {
        // Items
        Task<Item?> GetItemByIdAsync(Guid id, CancellationToken ct);
        Task<Item?> GetItemByCodeAsync(string code, CancellationToken ct);
        Task<IEnumerable<Item>> SearchItemsAsync(string? query, int page, int pageSize, CancellationToken ct);
        Task<IEnumerable<Item>> SearchItemsByAliasAsync(string aliasName, CancellationToken ct);
        Task<bool> ItemHasMovementHistoryAsync(Guid itemId, CancellationToken ct);
        Task AddItemAsync(Item item, CancellationToken ct);
        Task UpdateItemAsync(Item item, CancellationToken ct);

        // Categories
        Task<ItemCategory?> GetCategoryByIdAsync(Guid id, CancellationToken ct);
        Task<IEnumerable<ItemCategory>> GetAllCategoriesAsync(CancellationToken ct);
        Task<bool> CategoryHasChildrenAsync(Guid categoryId, CancellationToken ct);
        Task<bool> CategoryHasItemsAsync(Guid categoryId, CancellationToken ct);
        Task AddCategoryAsync(ItemCategory category, CancellationToken ct);
        Task DeleteCategoryAsync(Guid id, CancellationToken ct);

        // Warehouses & Factories & Runs
        Task<RunDefinition?> GetRunDefinitionAsync(Guid id, CancellationToken ct);
        Task<Warehouse?> GetWarehouseByIdAsync(Guid id, CancellationToken ct);
        Task<Factory?> GetFactoryByIdAsync(Guid id, CancellationToken ct);

        // Units Conversion (MD-09)
        Task<UnitConversionRule?> GetConversionRuleAsync(string fromUnit, string toUnit, CancellationToken ct);
    }
}
