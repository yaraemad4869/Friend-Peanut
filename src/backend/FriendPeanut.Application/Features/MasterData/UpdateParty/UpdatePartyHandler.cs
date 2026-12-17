using System;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Application.Common;
using FriendPeanut.Domain.Abstractions;
using FriendPeanut.Domain.MasterData;

namespace FriendPeanut.Application.Features.MasterData.UpdateParty;

public class UpdatePartyHandler
{
    private readonly IRepository<Party> _repo;
    public UpdatePartyHandler(IRepository<Party> repo) => _repo = repo;

    public async Task<Result<bool>> HandleAsync(UpdatePartyCommand command, CancellationToken ct)
    {
        var entity = await _repo.GetByIdAsync(command.Id, ct);
        if (entity == null) return Result<bool>.Failure("Party not found");
        
        // Use domain method to update phone
        entity.UpdateContact(command.Phone);
        
        await _repo.UpdateAsync(entity, ct);
        return Result<bool>.Success(true);
    }
}
