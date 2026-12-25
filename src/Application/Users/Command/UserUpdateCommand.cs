namespace Api.Application.Users.Command;

public class UserUpdateCommand(long id, string? name = null)
{
    public long Id { get; } = id;
    public string? Name { get; } = name;
}
