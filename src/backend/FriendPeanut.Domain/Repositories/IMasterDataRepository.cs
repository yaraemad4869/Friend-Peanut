using System;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.MasterData;
using FriendPeanut.Domain.Production;

namespace FriendPeanut.Domain.Repositories
{
    public interface IMasterDataRepository
    {
        Task<RunDefinition?> GetRunDefinitionAsync(Guid runDefinitionId, CancellationToken ct);
        Task<Warehouse?> GetWarehouseByIdAsync(Guid warehouseId, CancellationToken ct);
        Task<Factory?> GetFactoryByIdAsync(Guid factoryId, CancellationToken ct);
        Task<Item?> GetItemByIdAsync(Guid itemId, CancellationToken ct);
    }
}
