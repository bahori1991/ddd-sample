namespace Api.Domain.Circles;

public class CircleMemberIsFullException(CircleId id)
    : Exception($"サークル: '{id.Value}' のメンバーが満員です")
{
    public CircleId Id { get; } = id;
}
