namespace Api.Application.Circles.Command;

public class CircleCreateCommand(long userId, string name)
{
    public long UserId { get; } = userId;
    public string Name { get; } = name;
}
