using System;
using System.Threading;
using System.Threading.Tasks;
using FriendPeanut.Application.Common;
using FriendPeanut.Domain.Abstractions;
using FriendPeanut.Domain.MasterData;

namespace FriendPeanut.Application.Features.MasterData.CreateParty;

public class CreatePartyHandler
{
    private readonly IRepository<Party> _repo;
    public CreatePartyHandler(IRepository<Party> repo) => _repo = repo;

    public async Task<Result<Guid>> HandleAsync(CreatePartyCommand command, CancellationToken ct)
    {
        // Party constructor: Party(Guid id, string code, string nameAr)
        var party = new Party(Guid.NewGuid(), command.Code, command.NameAr);
        
        // Use domain method to set phone
        if (!string.IsNullOrWhiteSpace(command.Phone))
        {
            party.UpdateContact(command.Phone);
        }
        
        await _repo.AddAsync(party, ct);
        return Result<Guid>.Success(party.Id);
    }
}
