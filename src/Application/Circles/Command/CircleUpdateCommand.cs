namespace Api.Application.Circles.Command;

public class CircleUpdateCommand(long circleId, string circleName)
{
    public long CircleId { get; } = circleId;
    public string CircleName { get; } = circleName;
}
