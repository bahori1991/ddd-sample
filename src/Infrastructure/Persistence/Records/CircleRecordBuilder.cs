using Api.Domain.Circles;
using Api.Domain.Users;

namespace Api.Infrastructure.Persistence.Records;

internal sealed class CircleRecordBuilder : ICircleNotification
{
    private long _id;
    private string _name = null!;
    private long _ownerId;
    private List<CircleMemberRecord> _members = [];

    public void Id(CircleId id) => _id = id.Value;

    public void Name(CircleName name) => _name = name.Value;

    public void Owner(UserId owner) => _ownerId = owner.Value;

    public void Members(IReadOnlyList<UserId> members) =>
        _members = [.. members.Select(m => new CircleMemberRecord { UserId = m.Value })];

    public CircleRecord Build() =>
        new()
        {
            Id = _id,
            Name = _name,
            OwnerId = _ownerId,
            Members = _members,
        };
}
