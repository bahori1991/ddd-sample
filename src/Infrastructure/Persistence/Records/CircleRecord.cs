namespace Api.Infrastructure.Persistence.Records;

public sealed class CircleRecord
{
    public long Id { get; set; }
    public string Name { get; set; } = null!;
    public long OwnerId { get; set; }
    public List<CircleMemberRecord> Members { get; set; } = [];
}

public sealed class CircleMemberRecord
{
    public long CircleId { get; set; }
    public long UserId { get; set; }
    public CircleRecord Circle { get; set; } = null!;
}
