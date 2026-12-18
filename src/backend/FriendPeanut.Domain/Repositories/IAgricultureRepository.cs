using System;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Domain.Agriculture;

namespace FriendPeanut.Domain.Repositories
{
    /// <summary>
    /// واجهة مستودع الزراعة - Domain Layer Contract
    /// </summary>
    public interface IAgricultureRepository
    {
        Task<AgriStage?> GetActiveStageAsync(Guid seasonId, CancellationToken ct);
        Task<AgriculturalSeason?> GetSeasonByIdAsync(Guid seasonId, CancellationToken ct);
    }
}
